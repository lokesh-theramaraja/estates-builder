use std::collections::{HashMap, HashSet, VecDeque};
use std::sync::Mutex;
use std::time::{Duration, SystemTime};

#[derive(Debug, Clone, Copy, PartialEq, Eq)]
pub enum SignalKind {
    PaymentApproved,
    PaymentDeclined,
    AuthenticationFailed,
    LoanSubmitted,
}

#[derive(Debug, Clone, PartialEq, Eq)]
pub struct VelocityEvent {
    pub subject_ref: String,
    pub occurred_at: SystemTime,
    pub kind: SignalKind,
    pub amount_minor: i64,
    pub currency: String,
    pub country_code: String,
    pub device_ref: String,
    pub counterparty_ref: String,
}

#[derive(Debug, Clone, PartialEq, Eq, Default)]
pub struct VelocitySnapshot {
    pub currency: String,
    pub events_last_minute: usize,
    pub events_last_hour: usize,
    pub approved_payments_last_day: usize,
    pub declined_payments_last_day: usize,
    pub failed_authentications_last_hour: usize,
    pub amount_last_hour_minor: i64,
    pub amount_last_day_minor: i64,
    pub distinct_countries_last_day: usize,
    pub distinct_devices_last_day: usize,
    pub distinct_counterparties_last_day: usize,
}

#[derive(Debug)]
pub struct VelocityTracker {
    retention: Duration,
    events: Mutex<HashMap<String, VecDeque<VelocityEvent>>>,
    maximum_events_per_subject: usize,
}

impl VelocityTracker {
    pub fn new(retention: Duration, maximum_events_per_subject: usize) -> Result<Self, String> {
        if retention < Duration::from_secs(60) || retention > Duration::from_secs(90 * 86_400) {
            return Err("VELOCITY_RETENTION_OUT_OF_RANGE".into());
        }
        if maximum_events_per_subject == 0 || maximum_events_per_subject > 100_000 {
            return Err("VELOCITY_CAPACITY_OUT_OF_RANGE".into());
        }
        Ok(Self {
            retention,
            events: Mutex::new(HashMap::new()),
            maximum_events_per_subject,
        })
    }

    pub fn record(&self, event: VelocityEvent, now: SystemTime) -> Result<(), String> {
        validate_event(&event, now)?;
        let mut subjects = self
            .events
            .lock()
            .map_err(|_| "VELOCITY_STORE_UNAVAILABLE".to_string())?;
        let subject_events = subjects.entry(event.subject_ref.clone()).or_default();
        let minimum = now
            .checked_sub(self.retention)
            .ok_or_else(|| "VELOCITY_CLOCK_OUT_OF_RANGE".to_string())?;
        while subject_events
            .front()
            .map(|saved| saved.occurred_at < minimum)
            .unwrap_or(false)
        {
            subject_events.pop_front();
        }
        if subject_events.len() >= self.maximum_events_per_subject {
            subject_events.pop_front();
        }
        subject_events.push_back(event);
        Ok(())
    }

    pub fn snapshot(
        &self,
        subject_ref: &str,
        currency: &str,
        now: SystemTime,
    ) -> Result<VelocitySnapshot, String> {
        if subject_ref.trim().is_empty() {
            return Err("SUBJECT_REQUIRED".into());
        }
        if currency.len() != 3 || !currency.bytes().all(|byte| byte.is_ascii_uppercase()) {
            return Err("CURRENCY_INVALID".into());
        }
        let subjects = self
            .events
            .lock()
            .map_err(|_| "VELOCITY_STORE_UNAVAILABLE".to_string())?;
        let Some(events) = subjects.get(subject_ref) else {
            return Ok(VelocitySnapshot {
                currency: currency.to_string(),
                ..VelocitySnapshot::default()
            });
        };
        Ok(snapshot_events(events, currency, now))
    }

    pub fn remove_subject(&self, subject_ref: &str) -> Result<bool, String> {
        let mut subjects = self
            .events
            .lock()
            .map_err(|_| "VELOCITY_STORE_UNAVAILABLE".to_string())?;
        Ok(subjects.remove(subject_ref).is_some())
    }

    pub fn prune(&self, now: SystemTime) -> Result<usize, String> {
        let minimum = now
            .checked_sub(self.retention)
            .ok_or_else(|| "VELOCITY_CLOCK_OUT_OF_RANGE".to_string())?;
        let mut subjects = self
            .events
            .lock()
            .map_err(|_| "VELOCITY_STORE_UNAVAILABLE".to_string())?;
        let before = subjects.len();
        subjects.retain(|_, events| {
            while events
                .front()
                .map(|saved| saved.occurred_at < minimum)
                .unwrap_or(false)
            {
                events.pop_front();
            }
            !events.is_empty()
        });
        Ok(before - subjects.len())
    }

    pub fn subject_count(&self) -> Result<usize, String> {
        self.events
            .lock()
            .map(|subjects| subjects.len())
            .map_err(|_| "VELOCITY_STORE_UNAVAILABLE".to_string())
    }
}

fn snapshot_events(events: &VecDeque<VelocityEvent>, currency: &str, now: SystemTime) -> VelocitySnapshot {
    let one_minute = now.checked_sub(Duration::from_secs(60)).unwrap_or(SystemTime::UNIX_EPOCH);
    let one_hour = now.checked_sub(Duration::from_secs(3_600)).unwrap_or(SystemTime::UNIX_EPOCH);
    let one_day = now.checked_sub(Duration::from_secs(86_400)).unwrap_or(SystemTime::UNIX_EPOCH);
    let mut snapshot = VelocitySnapshot {
        currency: currency.to_string(),
        ..VelocitySnapshot::default()
    };
    let mut countries = HashSet::new();
    let mut devices = HashSet::new();
    let mut counterparties = HashSet::new();
    for event in events {
        if event.occurred_at > now {
            continue;
        }
        if event.occurred_at >= one_minute {
            snapshot.events_last_minute += 1;
        }
        if event.occurred_at >= one_hour {
            snapshot.events_last_hour += 1;
            if event.currency == currency
                && matches!(event.kind, SignalKind::PaymentApproved | SignalKind::PaymentDeclined)
            {
                snapshot.amount_last_hour_minor =
                    snapshot.amount_last_hour_minor.saturating_add(event.amount_minor);
            }
            if event.kind == SignalKind::AuthenticationFailed {
                snapshot.failed_authentications_last_hour += 1;
            }
        }
        if event.occurred_at >= one_day {
            if event.currency == currency && event.kind == SignalKind::PaymentApproved {
                snapshot.approved_payments_last_day += 1;
                snapshot.amount_last_day_minor =
                    snapshot.amount_last_day_minor.saturating_add(event.amount_minor);
            }
            if event.kind == SignalKind::PaymentDeclined {
                snapshot.declined_payments_last_day += 1;
            }
            if !event.country_code.is_empty() {
                countries.insert(event.country_code.as_str());
            }
            if !event.device_ref.is_empty() {
                devices.insert(event.device_ref.as_str());
            }
            if !event.counterparty_ref.is_empty() {
                counterparties.insert(event.counterparty_ref.as_str());
            }
        }
    }
    snapshot.distinct_countries_last_day = countries.len();
    snapshot.distinct_devices_last_day = devices.len();
    snapshot.distinct_counterparties_last_day = counterparties.len();
    snapshot
}

fn validate_event(event: &VelocityEvent, now: SystemTime) -> Result<(), String> {
    if event.subject_ref.trim().is_empty() || event.subject_ref.len() > 128 {
        return Err("SUBJECT_REFERENCE_INVALID".into());
    }
    if event.amount_minor < 0 {
        return Err("AMOUNT_CANNOT_BE_NEGATIVE".into());
    }
    if event.currency.len() != 3 || !event.currency.bytes().all(|byte| byte.is_ascii_uppercase()) {
        return Err("CURRENCY_INVALID".into());
    }
    if event.country_code.len() > 2
        || (!event.country_code.is_empty()
            && !event.country_code.bytes().all(|byte| byte.is_ascii_uppercase()))
    {
        return Err("COUNTRY_CODE_INVALID".into());
    }
    if event.device_ref.len() > 128 || event.counterparty_ref.len() > 128 {
        return Err("SIGNAL_REFERENCE_TOO_LONG".into());
    }
    let retention_boundary = now
        .checked_sub(Duration::from_secs(90 * 86_400))
        .unwrap_or(SystemTime::UNIX_EPOCH);
    if event.occurred_at < retention_boundary || event.occurred_at > now + Duration::from_secs(60) {
        return Err("SIGNAL_TIMESTAMP_OUT_OF_RANGE".into());
    }
    Ok(())
}
