namespace Aurelia.Payments;

public enum PaymentStatus
{
    Received,
    Screening,
    AwaitingReview,
    Posting,
    Posted,
    Declined,
    Failed,
    ReconciliationRequired,
    Returned
}

public sealed record PaymentLifecycleEvent(
    Guid EventId,
    Guid PaymentId,
    string EventType,
    PaymentStatus PreviousStatus,
    PaymentStatus CurrentStatus,
    string Actor,
    string ReasonCode,
    DateTimeOffset OccurredAt,
    long Version);

public sealed record PaymentLifecycleEntry(
    Guid PaymentId,
    Guid CustomerId,
    Guid SourceAccountId,
    Guid DestinationAccountId,
    long AmountMinor,
    string Currency,
    bool IsNewPayee,
    string CorrelationId,
    string IdempotencyKey,
    PaymentStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    DateTimeOffset? PostedAt,
    string? RiskReasonCode,
    string? FailureReasonCode,
    bool LimitReserved,
    bool ManualReviewApproved,
    long Version);

public sealed class PaymentLifecycleRegistry
{
    private readonly object _gate = new();
    private readonly Dictionary<Guid, PaymentLifecycleEntry> _payments = new();
    private readonly Dictionary<(Guid CustomerId, string Key), Guid> _idempotency = new();
    private readonly Dictionary<Guid, List<PaymentLifecycleEvent>> _events = new();
    private readonly int _maximumEventsPerPayment;

    public PaymentLifecycleRegistry(int maximumEventsPerPayment = 100)
    {
        if (maximumEventsPerPayment is < 1 or > 1_000)
            throw new ArgumentOutOfRangeException(nameof(maximumEventsPerPayment));
        _maximumEventsPerPayment = maximumEventsPerPayment;
    }

    public PaymentLifecycleEntry Create(
        Guid paymentId,
        PaymentRequest request,
        string idempotencyKey,
        bool isNewPayee,
        DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidateKey(idempotencyKey);
        if (paymentId == Guid.Empty || request.CustomerId == Guid.Empty)
            throw new ArgumentException("Payment and customer identifiers are required");
        var scope = (request.CustomerId, idempotencyKey);
        lock (_gate)
        {
            if (_idempotency.TryGetValue(scope, out var existingId))
            {
                var existing = _payments[existingId];
                if (!SameRequest(existing, request))
                    throw new PaymentRejectedException("Payment idempotency key was reused with different details");
                return existing;
            }
            if (_payments.ContainsKey(paymentId))
                throw new InvalidOperationException("Payment identifier already exists");
            var entry = new PaymentLifecycleEntry(
                paymentId,
                request.CustomerId,
                request.SourceAccountId,
                request.DestinationAccountId,
                request.AmountMinor,
                request.Currency,
                isNewPayee,
                request.CorrelationId,
                idempotencyKey,
                PaymentStatus.Received,
                now,
                now,
                null,
                null,
                null,
                false,
                false,
                1);
            _payments.Add(paymentId, entry);
            _idempotency.Add(scope, paymentId);
            _events.Add(paymentId, new List<PaymentLifecycleEvent>());
            Append(entry, "PAYMENT_RECEIVED", "payments-service", "REQUEST_ACCEPTED", now);
            return entry;
        }
    }

    public PaymentLifecycleEntry BeginScreening(Guid paymentId, long expectedVersion, DateTimeOffset now) =>
        Transition(paymentId, expectedVersion, PaymentStatus.Screening, "RISK_SCREENING_STARTED", "payments-service", "RISK_CHECK_PENDING", now);

    public PaymentLifecycleEntry RecordRiskDecision(
        Guid paymentId,
        long expectedVersion,
        string decision,
        string reasonCode,
        DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(reasonCode) || reasonCode.Length > 80)
            throw new ArgumentException("Risk reason code is required", nameof(reasonCode));
        return decision switch
        {
            "APPROVE" => Transition(
                paymentId, expectedVersion, PaymentStatus.Posting,
                "RISK_APPROVED", "risk-service", reasonCode, now),
            "REVIEW" => Transition(
                paymentId, expectedVersion, PaymentStatus.AwaitingReview,
                "RISK_REVIEW_REQUIRED", "risk-service", reasonCode, now),
            "DECLINE" => Transition(
                paymentId, expectedVersion, PaymentStatus.Declined,
                "RISK_DECLINED", "risk-service", reasonCode, now),
            _ => throw new ArgumentException("Risk decision is not recognized", nameof(decision))
        };
    }

    public PaymentLifecycleEntry MarkPosted(Guid paymentId, long expectedVersion, DateTimeOffset now) =>
        Transition(paymentId, expectedVersion, PaymentStatus.Posted, "LEDGER_POSTED", "ledger-service", "POSTED", now);

    public PaymentLifecycleEntry ResolveReview(
        Guid paymentId,
        long expectedVersion,
        bool approved,
        string reviewer,
        string reasonCode,
        DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(reviewer) || reviewer.Length > 120)
            throw new ArgumentException("Reviewer identifier is required", nameof(reviewer));
        ValidateReasonCode(reasonCode, nameof(reasonCode));
        return Transition(
            paymentId,
            expectedVersion,
            approved ? PaymentStatus.Posting : PaymentStatus.Declined,
            approved ? "MANUAL_REVIEW_APPROVED" : "MANUAL_REVIEW_DECLINED",
            reviewer,
            reasonCode,
            now,
            manualReviewApproved: approved);
    }

    public PaymentLifecycleEntry MarkAwaitingReview(
        Guid paymentId,
        long expectedVersion,
        string reasonCode,
        DateTimeOffset now)
    {
        ValidateReasonCode(reasonCode, nameof(reasonCode));
        return Transition(
            paymentId,
            expectedVersion,
            PaymentStatus.AwaitingReview,
            "LIMIT_REVIEW_REQUIRED",
            "payment-limit-policy",
            reasonCode,
            now);
    }

    public PaymentLifecycleEntry MarkLimitReserved(
        Guid paymentId,
        long expectedVersion,
        DateTimeOffset now)
    {
        lock (_gate)
        {
            if (!_payments.TryGetValue(paymentId, out var current))
                throw new KeyNotFoundException("Payment was not found");
            if (current.Version != expectedVersion)
                throw new PaymentRejectedException("Payment version conflict; reload before retrying");
            if (current.Status != PaymentStatus.Posting)
                throw new PaymentRejectedException("Only a payment ready for posting can reserve its daily limit");
            if (current.LimitReserved)
                return current;
            var updated = current with
            {
                LimitReserved = true,
                UpdatedAt = now,
                Version = checked(current.Version + 1)
            };
            _payments[paymentId] = updated;
            Append(updated, "DAILY_LIMIT_RESERVED", "payment-limit-policy", "WITHIN_LIMITS", now, current.Status);
            return updated;
        }
    }

    public PaymentLifecycleEntry MarkLimitReversed(
        Guid paymentId,
        long expectedVersion,
        DateTimeOffset now)
    {
        lock (_gate)
        {
            if (!_payments.TryGetValue(paymentId, out var current))
                throw new KeyNotFoundException("Payment was not found");
            if (current.Version != expectedVersion)
                throw new PaymentRejectedException("Payment version conflict; reload before retrying");
            if (!current.LimitReserved)
                return current;
            var updated = current with
            {
                LimitReserved = false,
                UpdatedAt = now,
                Version = checked(current.Version + 1)
            };
            _payments[paymentId] = updated;
            Append(updated, "DAILY_LIMIT_REVERSED", "payment-limit-policy", "LIMIT_RELEASED", now, current.Status);
            return updated;
        }
    }

    public PaymentLifecycleEntry MarkFailed(
        Guid paymentId,
        long expectedVersion,
        string reasonCode,
        bool reconciliationRequired,
        DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(reasonCode) || reasonCode.Length > 80)
            throw new ArgumentException("Failure reason code is required", nameof(reasonCode));
        return Transition(
            paymentId,
            expectedVersion,
            reconciliationRequired ? PaymentStatus.ReconciliationRequired : PaymentStatus.Failed,
            reconciliationRequired ? "LEDGER_OUTCOME_UNCERTAIN" : "PAYMENT_FAILED",
            "payments-service",
            reasonCode,
            now);
    }

    public PaymentLifecycleEntry MarkReturned(
        Guid paymentId,
        long expectedVersion,
        string reasonCode,
        DateTimeOffset now)
    {
        ValidateReasonCode(reasonCode, nameof(reasonCode));
        return Transition(paymentId, expectedVersion, PaymentStatus.Returned, "PAYMENT_RETURNED", "return-processor", reasonCode, now);
    }

    public PaymentLifecycleEntry Get(Guid customerId, Guid paymentId)
    {
        lock (_gate)
        {
            if (!_payments.TryGetValue(paymentId, out var entry) || entry.CustomerId != customerId)
                throw new KeyNotFoundException("Payment was not found for this customer");
            return entry;
        }
    }

    public IReadOnlyList<PaymentLifecycleEvent> History(
        Guid customerId,
        Guid paymentId,
        int limit = 100)
    {
        if (limit is < 1 or > 1_000)
            throw new ArgumentOutOfRangeException(nameof(limit));
        lock (_gate)
        {
            _ = Get(customerId, paymentId);
            return _events[paymentId].TakeLast(limit).ToArray();
        }
    }

    public IReadOnlyList<PaymentLifecycleEntry> List(
        Guid customerId,
        PaymentStatus? status,
        int limit,
        DateTimeOffset? before = null)
    {
        if (customerId == Guid.Empty)
            throw new ArgumentException("Customer identifier is required", nameof(customerId));
        if (limit is < 1 or > 200)
            throw new ArgumentOutOfRangeException(nameof(limit));
        lock (_gate)
        {
            return _payments.Values
                .Where(entry => entry.CustomerId == customerId)
                .Where(entry => status is null || entry.Status == status)
                .Where(entry => before is null || entry.CreatedAt < before.Value)
                .OrderByDescending(entry => entry.CreatedAt)
                .ThenBy(entry => entry.PaymentId)
                .Take(limit)
                .ToArray();
        }
    }

    private PaymentLifecycleEntry Transition(
        Guid paymentId,
        long expectedVersion,
        PaymentStatus target,
        string eventType,
        string actor,
        string reasonCode,
        DateTimeOffset now,
        bool? manualReviewApproved = null)
    {
        lock (_gate)
        {
            if (!_payments.TryGetValue(paymentId, out var current))
                throw new KeyNotFoundException("Payment was not found");
            if (current.Version != expectedVersion)
                throw new PaymentRejectedException("Payment version conflict; reload before retrying");
            if (!CanTransition(current.Status, target))
                throw new PaymentRejectedException($"Payment cannot transition from {current.Status} to {target}");
            var updated = current with
            {
                Status = target,
                UpdatedAt = now,
                PostedAt = target == PaymentStatus.Posted ? now : current.PostedAt,
                RiskReasonCode = eventType.StartsWith("RISK_", StringComparison.Ordinal)
                    ? reasonCode
                    : current.RiskReasonCode,
                FailureReasonCode = target is PaymentStatus.Failed or PaymentStatus.ReconciliationRequired
                    ? reasonCode
                    : current.FailureReasonCode,
                ManualReviewApproved = manualReviewApproved ?? current.ManualReviewApproved,
                Version = checked(current.Version + 1)
            };
            _payments[paymentId] = updated;
            Append(updated, eventType, actor, reasonCode, now, current.Status);
            return updated;
        }
    }

    private void Append(
        PaymentLifecycleEntry entry,
        string eventType,
        string actor,
        string reasonCode,
        DateTimeOffset now,
        PaymentStatus previousStatus = PaymentStatus.Received)
    {
        var events = _events[entry.PaymentId];
        events.Add(new PaymentLifecycleEvent(
            Guid.NewGuid(),
            entry.PaymentId,
            eventType,
            previousStatus,
            entry.Status,
            actor,
            reasonCode,
            now,
            entry.Version));
        if (events.Count > _maximumEventsPerPayment)
            events.RemoveAt(0);
    }

    private static bool CanTransition(PaymentStatus current, PaymentStatus target) =>
        (current, target) switch
        {
            (PaymentStatus.Received, PaymentStatus.Screening) => true,
            (PaymentStatus.Screening, PaymentStatus.Posting or PaymentStatus.AwaitingReview or PaymentStatus.Declined) => true,
            (PaymentStatus.AwaitingReview, PaymentStatus.Posting or PaymentStatus.Declined) => true,
            (PaymentStatus.Posting, PaymentStatus.Posted or PaymentStatus.Failed or PaymentStatus.ReconciliationRequired) => true,
            (PaymentStatus.Posting, PaymentStatus.AwaitingReview) => true,
            (PaymentStatus.ReconciliationRequired, PaymentStatus.Posted or PaymentStatus.Failed) => true,
            (PaymentStatus.Posted, PaymentStatus.Returned) => true,
            _ => false
        };

    private static bool SameRequest(PaymentLifecycleEntry existing, PaymentRequest request) =>
        existing.CustomerId == request.CustomerId
        && existing.SourceAccountId == request.SourceAccountId
        && existing.DestinationAccountId == request.DestinationAccountId
        && existing.AmountMinor == request.AmountMinor
        && existing.Currency == request.Currency
        && existing.CorrelationId == request.CorrelationId;

    private static void ValidateKey(string idempotencyKey)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey)
            || idempotencyKey.Length is < 8 or > 80
            || idempotencyKey.Any(character =>
                !char.IsAsciiLetterOrDigit(character) && character is not ('.' or '_' or ':' or '-')))
            throw new ArgumentException("Payment idempotency key is invalid", nameof(idempotencyKey));
    }

    private static void ValidateReasonCode(string reasonCode, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(reasonCode) || reasonCode.Length > 80)
            throw new ArgumentException("Reason code is required and cannot exceed 80 characters", parameterName);
    }
}
