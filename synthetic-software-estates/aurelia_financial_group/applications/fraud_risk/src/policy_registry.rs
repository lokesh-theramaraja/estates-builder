use crate::policy::{PolicyThresholds, RiskPolicy};
use std::collections::BTreeMap;
use std::sync::RwLock;
use std::time::SystemTime;

#[derive(Debug, Clone, PartialEq, Eq)]
pub struct PolicyMetadata {
    pub version: String,
    pub name: String,
    pub description: String,
    pub created_at: SystemTime,
    pub activated_at: Option<SystemTime>,
    pub retired_at: Option<SystemTime>,
    pub active: bool,
}

#[derive(Debug, Clone, PartialEq, Eq)]
pub struct PolicyEntry {
    pub metadata: PolicyMetadata,
    pub policy: RiskPolicy,
}

#[derive(Debug)]
pub struct PolicyRegistry {
    policies: RwLock<BTreeMap<String, PolicyEntry>>,
    active_version: RwLock<Option<String>>,
}

impl PolicyRegistry {
    pub fn new() -> Self {
        Self {
            policies: RwLock::new(BTreeMap::new()),
            active_version: RwLock::new(None),
        }
    }

    pub fn register(
        &self,
        version: String,
        name: String,
        description: String,
        thresholds: PolicyThresholds,
        created_at: SystemTime,
    ) -> Result<PolicyMetadata, String> {
        validate_metadata(&version, &name, &description)?;
        let policy = RiskPolicy::new(version.clone(), thresholds)?;
        let mut policies = self
            .policies
            .write()
            .map_err(|_| "POLICY_REGISTRY_UNAVAILABLE".to_string())?;
        if policies.contains_key(&version) {
            return Err("POLICY_VERSION_ALREADY_REGISTERED".into());
        }
        let metadata = PolicyMetadata {
            version: version.clone(),
            name,
            description,
            created_at,
            activated_at: None,
            retired_at: None,
            active: false,
        };
        policies.insert(
            version,
            PolicyEntry {
                metadata: metadata.clone(),
                policy,
            },
        );
        Ok(metadata)
    }

    pub fn activate(&self, version: &str, now: SystemTime) -> Result<PolicyMetadata, String> {
        let mut policies = self
            .policies
            .write()
            .map_err(|_| "POLICY_REGISTRY_UNAVAILABLE".to_string())?;
        let candidate = policies
            .get(version)
            .cloned()
            .ok_or_else(|| "POLICY_VERSION_NOT_FOUND".to_string())?;
        if candidate.metadata.retired_at.is_some() {
            return Err("RETIRED_POLICY_CANNOT_BE_ACTIVATED".into());
        }
        let mut active_version = self
            .active_version
            .write()
            .map_err(|_| "POLICY_REGISTRY_UNAVAILABLE".to_string())?;
        if let Some(previous_version) = active_version.as_ref() {
            if previous_version != version {
                if let Some(previous) = policies.get_mut(previous_version) {
                    previous.metadata.active = false;
                }
            }
        }
        let entry = policies
            .get_mut(version)
            .ok_or_else(|| "POLICY_VERSION_NOT_FOUND".to_string())?;
        entry.metadata.active = true;
        entry.metadata.activated_at = Some(now);
        *active_version = Some(version.to_string());
        Ok(entry.metadata.clone())
    }

    pub fn retire(&self, version: &str, now: SystemTime) -> Result<PolicyMetadata, String> {
        let mut policies = self
            .policies
            .write()
            .map_err(|_| "POLICY_REGISTRY_UNAVAILABLE".to_string())?;
        let mut active_version = self
            .active_version
            .write()
            .map_err(|_| "POLICY_REGISTRY_UNAVAILABLE".to_string())?;
        if active_version.as_deref() == Some(version) {
            *active_version = None;
        }
        let entry = policies
            .get_mut(version)
            .ok_or_else(|| "POLICY_VERSION_NOT_FOUND".to_string())?;
        entry.metadata.active = false;
        entry.metadata.retired_at = Some(now);
        Ok(entry.metadata.clone())
    }

    pub fn active(&self) -> Result<PolicyEntry, String> {
        let version = self
            .active_version
            .read()
            .map_err(|_| "POLICY_REGISTRY_UNAVAILABLE".to_string())?
            .clone()
            .ok_or_else(|| "NO_ACTIVE_POLICY".to_string())?;
        self.get(&version)
    }

    pub fn get(&self, version: &str) -> Result<PolicyEntry, String> {
        self.policies
            .read()
            .map_err(|_| "POLICY_REGISTRY_UNAVAILABLE".to_string())?
            .get(version)
            .cloned()
            .ok_or_else(|| "POLICY_VERSION_NOT_FOUND".to_string())
    }

    pub fn list(&self) -> Result<Vec<PolicyMetadata>, String> {
        let policies = self
            .policies
            .read()
            .map_err(|_| "POLICY_REGISTRY_UNAVAILABLE".to_string())?;
        Ok(policies
            .values()
            .map(|entry| entry.metadata.clone())
            .collect())
    }
}

impl Default for PolicyRegistry {
    fn default() -> Self {
        Self::new()
    }
}

fn validate_metadata(version: &str, name: &str, description: &str) -> Result<(), String> {
    if version.trim().is_empty() || version.len() > 40 {
        return Err("POLICY_VERSION_INVALID".into());
    }
    if name.trim().is_empty() || name.len() > 100 {
        return Err("POLICY_NAME_INVALID".into());
    }
    if description.trim().is_empty() || description.len() > 1_000 {
        return Err("POLICY_DESCRIPTION_INVALID".into());
    }
    Ok(())
}
