namespace Aurelia.Payments;

public enum ScheduleFrequency
{
    Weekly,
    Fortnightly,
    Monthly
}

public enum ScheduleStatus
{
    Active,
    Paused,
    Completed,
    Cancelled,
    Failed
}

public sealed record CreateScheduleRequest(
    Guid CustomerId,
    Guid SourceAccountId,
    Guid BeneficiaryId,
    long AmountMinor,
    string Currency,
    string Reference,
    ScheduleFrequency Frequency,
    DateTimeOffset FirstExecutionAt,
    DateTimeOffset? EndAt,
    int? MaximumOccurrences,
    string IdempotencyKey);

public sealed record ScheduledTransfer(
    Guid ScheduleId,
    Guid CustomerId,
    Guid SourceAccountId,
    Guid BeneficiaryId,
    long AmountMinor,
    string Currency,
    string Reference,
    ScheduleFrequency Frequency,
    ScheduleStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    DateTimeOffset NextExecutionAt,
    DateTimeOffset? EndAt,
    int? MaximumOccurrences,
    int CompletedOccurrences,
    int FailedAttemptsForCurrentOccurrence,
    DateTimeOffset? LastCompletedAt,
    string? LeaseOwner,
    DateTimeOffset? LeaseUntil,
    long Version);

public sealed record ScheduleClaim(
    ScheduledTransfer Schedule,
    string IdempotencyKey,
    int OccurrenceNumber,
    DateTimeOffset ClaimedAt);

public sealed class ScheduledTransferService
{
    private sealed record StoredSchedule(ScheduledTransfer Schedule, string IdempotencyKey);

    private readonly object _gate = new();
    private readonly Dictionary<Guid, StoredSchedule> _schedules = new();
    private readonly Dictionary<(Guid CustomerId, string Key), Guid> _idempotency = new();
    private readonly BeneficiaryDirectory _beneficiaries;

    public ScheduledTransferService(BeneficiaryDirectory beneficiaries)
    {
        _beneficiaries = beneficiaries;
    }

    public ScheduledTransfer Create(CreateScheduleRequest request, DateTimeOffset now)
    {
        ValidateRequest(request, now);
        var idempotencyScope = (request.CustomerId, request.IdempotencyKey);
        lock (_gate)
        {
            if (_idempotency.TryGetValue(idempotencyScope, out var existingId))
            {
                var existing = _schedules[existingId].Schedule;
                if (!SameRequest(existing, request))
                    throw new PaymentRejectedException("Schedule idempotency key was reused with different details");
                return existing;
            }
            var beneficiary = _beneficiaries.GetPayable(
                request.CustomerId,
                request.BeneficiaryId,
                request.Currency,
                now);
            if (beneficiary.DestinationAccountId == request.SourceAccountId)
                throw new PaymentRejectedException("A scheduled transfer cannot pay the source account");
            var scheduleId = Guid.NewGuid();
            var schedule = new ScheduledTransfer(
                scheduleId,
                request.CustomerId,
                request.SourceAccountId,
                request.BeneficiaryId,
                request.AmountMinor,
                request.Currency,
                request.Reference.Trim(),
                request.Frequency,
                ScheduleStatus.Active,
                now,
                now,
                request.FirstExecutionAt,
                request.EndAt,
                request.MaximumOccurrences,
                0,
                0,
                null,
                null,
                null,
                1);
            _schedules.Add(scheduleId, new StoredSchedule(schedule, request.IdempotencyKey));
            _idempotency.Add(idempotencyScope, scheduleId);
            return schedule;
        }
    }

    public IReadOnlyList<ScheduleClaim> ClaimDue(
        string workerId,
        DateTimeOffset now,
        TimeSpan leaseDuration,
        int maximumClaims)
    {
        ValidateWorker(workerId);
        if (leaseDuration <= TimeSpan.Zero || leaseDuration > TimeSpan.FromMinutes(15))
            throw new ArgumentOutOfRangeException(nameof(leaseDuration), "Lease must be between zero and 15 minutes");
        if (maximumClaims is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(maximumClaims), "Claim batch must be between 1 and 100");

        lock (_gate)
        {
            var due = _schedules.Values
                .Where(item => item.Schedule.Status == ScheduleStatus.Active)
                .Where(item => item.Schedule.NextExecutionAt <= now)
                .Where(item => item.Schedule.LeaseUntil is null || item.Schedule.LeaseUntil <= now)
                .OrderBy(item => item.Schedule.NextExecutionAt)
                .ThenBy(item => item.Schedule.ScheduleId)
                .Take(maximumClaims)
                .ToArray();
            var claims = new List<ScheduleClaim>(due.Length);
            foreach (var stored in due)
            {
                var current = stored.Schedule;
                var claimed = current with
                {
                    LeaseOwner = workerId,
                    LeaseUntil = now.Add(leaseDuration),
                    UpdatedAt = now,
                    Version = checked(current.Version + 1)
                };
                _schedules[current.ScheduleId] = stored with { Schedule = claimed };
                claims.Add(new ScheduleClaim(
                    claimed,
                    $"{current.ScheduleId:N}-{current.CompletedOccurrences + 1}",
                    current.CompletedOccurrences + 1,
                    now));
            }
            return claims;
        }
    }

    public ScheduledTransfer CompleteOccurrence(
        Guid scheduleId,
        string workerId,
        long expectedVersion,
        bool succeeded,
        DateTimeOffset now)
    {
        ValidateWorker(workerId);
        lock (_gate)
        {
            var stored = GetStored(scheduleId);
            var current = stored.Schedule;
            EnsureLease(current, workerId, expectedVersion, now);
            if (succeeded)
            {
                var completedCount = checked(current.CompletedOccurrences + 1);
                var shouldFinish = HasReachedEnd(current, completedCount);
                var nextRun = shouldFinish
                    ? current.NextExecutionAt
                    : NextOccurrence(current.NextExecutionAt, current.Frequency);
                if (!shouldFinish && current.EndAt is { } endAt && nextRun > endAt)
                    shouldFinish = true;
                var completed = current with
                {
                    Status = shouldFinish ? ScheduleStatus.Completed : ScheduleStatus.Active,
                    CompletedOccurrences = completedCount,
                    FailedAttemptsForCurrentOccurrence = 0,
                    LastCompletedAt = now,
                    UpdatedAt = now,
                    NextExecutionAt = nextRun,
                    LeaseOwner = null,
                    LeaseUntil = null,
                    Version = checked(current.Version + 1)
                };
                _schedules[scheduleId] = stored with { Schedule = completed };
                return completed;
            }

            var failedAttempt = checked(current.FailedAttemptsForCurrentOccurrence + 1);
            var retryAt = now.AddMinutes(Math.Pow(2, failedAttempt));
            var terminalFailure = failedAttempt >= 3
                || current.EndAt is { } endAt && retryAt > endAt;
            var failed = current with
            {
                Status = terminalFailure ? ScheduleStatus.Failed : ScheduleStatus.Active,
                FailedAttemptsForCurrentOccurrence = failedAttempt,
                NextExecutionAt = terminalFailure ? current.NextExecutionAt : retryAt,
                UpdatedAt = now,
                LeaseOwner = null,
                LeaseUntil = null,
                Version = checked(current.Version + 1)
            };
            _schedules[scheduleId] = stored with { Schedule = failed };
            return failed;
        }
    }

    public ScheduledTransfer Pause(Guid customerId, Guid scheduleId, long expectedVersion, DateTimeOffset now)
    {
        return UpdateCustomerSchedule(customerId, scheduleId, expectedVersion, now, schedule =>
        {
            if (schedule.Status != ScheduleStatus.Active)
                throw new PaymentRejectedException("Only an active schedule can be paused");
            if (schedule.LeaseUntil > now)
                throw new PaymentRejectedException("A currently processing schedule cannot be paused");
            return schedule with
            {
                Status = ScheduleStatus.Paused,
                LeaseOwner = null,
                LeaseUntil = null
            };
        });
    }

    public ScheduledTransfer Resume(Guid customerId, Guid scheduleId, long expectedVersion, DateTimeOffset now)
    {
        return UpdateCustomerSchedule(customerId, scheduleId, expectedVersion, now, schedule =>
        {
            if (schedule.Status != ScheduleStatus.Paused)
                throw new PaymentRejectedException("Only a paused schedule can be resumed");
            if (schedule.EndAt is { } endAt && endAt <= now)
                throw new PaymentRejectedException("An expired schedule cannot be resumed");
            return schedule with
            {
                Status = ScheduleStatus.Active,
                NextExecutionAt = schedule.NextExecutionAt < now ? now : schedule.NextExecutionAt
            };
        });
    }

    public ScheduledTransfer Cancel(Guid customerId, Guid scheduleId, long expectedVersion, DateTimeOffset now)
    {
        return UpdateCustomerSchedule(customerId, scheduleId, expectedVersion, now, schedule =>
        {
            if (schedule.Status is ScheduleStatus.Cancelled or ScheduleStatus.Completed)
                return schedule;
            if (schedule.LeaseUntil > now)
                throw new PaymentRejectedException("A currently processing schedule cannot be cancelled");
            return schedule with
            {
                Status = ScheduleStatus.Cancelled,
                LeaseOwner = null,
                LeaseUntil = null
            };
        });
    }

    public ScheduledTransfer Get(Guid customerId, Guid scheduleId)
    {
        lock (_gate)
        {
            var schedule = GetStored(scheduleId).Schedule;
            if (schedule.CustomerId != customerId)
                throw new KeyNotFoundException("Schedule was not found for this customer");
            return schedule;
        }
    }

    public IReadOnlyList<ScheduledTransfer> List(Guid customerId, ScheduleStatus? status = null)
    {
        lock (_gate)
        {
            return _schedules.Values
                .Select(item => item.Schedule)
                .Where(item => item.CustomerId == customerId)
                .Where(item => status is null || item.Status == status)
                .OrderBy(item => item.NextExecutionAt)
                .ToArray();
        }
    }

    private ScheduledTransfer UpdateCustomerSchedule(
        Guid customerId,
        Guid scheduleId,
        long expectedVersion,
        DateTimeOffset now,
        Func<ScheduledTransfer, ScheduledTransfer> update)
    {
        lock (_gate)
        {
            var stored = GetStored(scheduleId);
            var current = stored.Schedule;
            if (current.CustomerId != customerId)
                throw new KeyNotFoundException("Schedule was not found for this customer");
            if (current.Version != expectedVersion)
                throw new PaymentRejectedException("Schedule version conflict; reload before retrying");
            var updated = update(current) with
            {
                UpdatedAt = now,
                Version = checked(current.Version + 1)
            };
            _schedules[scheduleId] = stored with { Schedule = updated };
            return updated;
        }
    }

    private StoredSchedule GetStored(Guid scheduleId)
    {
        if (!_schedules.TryGetValue(scheduleId, out var schedule))
            throw new KeyNotFoundException("Scheduled transfer was not found");
        return schedule;
    }

    private static void EnsureLease(
        ScheduledTransfer schedule,
        string workerId,
        long expectedVersion,
        DateTimeOffset now)
    {
        if (schedule.Version != expectedVersion)
            throw new PaymentRejectedException("Schedule claim version conflict");
        if (schedule.Status != ScheduleStatus.Active || schedule.LeaseOwner != workerId)
            throw new PaymentRejectedException("Schedule is not leased to this worker");
        if (schedule.LeaseUntil is null || schedule.LeaseUntil <= now)
            throw new PaymentRejectedException("Schedule processing lease expired");
    }

    private static bool HasReachedEnd(ScheduledTransfer schedule, int completedCount) =>
        schedule.MaximumOccurrences is { } maximum && completedCount >= maximum;

    private static DateTimeOffset NextOccurrence(DateTimeOffset current, ScheduleFrequency frequency) =>
        frequency switch
        {
            ScheduleFrequency.Weekly => current.AddDays(7),
            ScheduleFrequency.Fortnightly => current.AddDays(14),
            ScheduleFrequency.Monthly => AddCalendarMonth(current),
            _ => throw new ArgumentOutOfRangeException(nameof(frequency))
        };

    private static DateTimeOffset AddCalendarMonth(DateTimeOffset current)
    {
        var nextMonth = current.AddMonths(1);
        return new DateTimeOffset(
            nextMonth.Year,
            nextMonth.Month,
            nextMonth.Day,
            current.Hour,
            current.Minute,
            current.Second,
            current.Offset);
    }

    private static bool SameRequest(ScheduledTransfer existing, CreateScheduleRequest request) =>
        existing.CustomerId == request.CustomerId
        && existing.SourceAccountId == request.SourceAccountId
        && existing.BeneficiaryId == request.BeneficiaryId
        && existing.AmountMinor == request.AmountMinor
        && existing.Currency == request.Currency
        && existing.Reference == request.Reference.Trim()
        && existing.Frequency == request.Frequency
        && existing.NextExecutionAt == request.FirstExecutionAt
        && existing.EndAt == request.EndAt
        && existing.MaximumOccurrences == request.MaximumOccurrences;

    private static void ValidateRequest(CreateScheduleRequest request, DateTimeOffset now)
    {
        if (request.CustomerId == Guid.Empty || request.SourceAccountId == Guid.Empty || request.BeneficiaryId == Guid.Empty)
            throw new ArgumentException("Customer, source account, and beneficiary identifiers are required");
        if (request.AmountMinor <= 0 || request.AmountMinor > 10_000_000)
            throw new ArgumentOutOfRangeException(nameof(request.AmountMinor), "Scheduled amount is outside allowed bounds");
        if (!PaymentService.IsSupportedCurrency(request.Currency))
            throw new ArgumentException("Scheduled currency is not supported");
        if (request.Reference is null || request.Reference.Length > 80)
            throw new ArgumentException("Payment reference cannot exceed 80 characters");
        if (request.FirstExecutionAt <= now || request.FirstExecutionAt > now.AddYears(2))
            throw new ArgumentException("First execution must be within the next two years");
        if (request.EndAt is { } end && (end <= request.FirstExecutionAt || end > now.AddYears(5)))
            throw new ArgumentException("Schedule end date must follow its first execution and be within five years");
        if (request.MaximumOccurrences is < 1 or > 520)
            throw new ArgumentOutOfRangeException(nameof(request.MaximumOccurrences), "Occurrences must be between 1 and 520");
        if (request.MaximumOccurrences is null && request.EndAt is null)
            throw new ArgumentException("A recurring schedule requires an end date or occurrence limit");
        if (string.IsNullOrEmpty(request.IdempotencyKey) || request.IdempotencyKey.Length is < 8 or > 80)
            throw new ArgumentException("Schedule idempotency key must be 8-80 characters");
        if (request.IdempotencyKey.Any(character =>
                !char.IsAsciiLetterOrDigit(character) && character is not ('.' or '_' or ':' or '-')))
            throw new ArgumentException("Schedule idempotency key contains unsupported characters");
        if (!Enum.IsDefined(request.Frequency))
            throw new ArgumentException("Schedule frequency is not supported");
    }

    private static void ValidateWorker(string workerId)
    {
        if (string.IsNullOrWhiteSpace(workerId) || workerId.Length > 120)
            throw new ArgumentException("Schedule worker identifier is invalid", nameof(workerId));
    }
}
