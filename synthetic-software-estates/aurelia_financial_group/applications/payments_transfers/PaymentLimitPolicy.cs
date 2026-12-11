namespace Aurelia.Payments;

public sealed record TransferLimit(
    long PerTransferMinor,
    long DailyAmountMinor,
    int DailyTransferCount,
    long NewPayeeAmountMinor,
    bool RequireReviewForNewPayee)
{
    public void Validate()
    {
        if (PerTransferMinor <= 0 || DailyAmountMinor < PerTransferMinor)
            throw new ArgumentOutOfRangeException(nameof(DailyAmountMinor), "Daily amount must be at least the single-transfer limit");
        if (DailyTransferCount is < 1 or > 500)
            throw new ArgumentOutOfRangeException(nameof(DailyTransferCount), "Daily transfer count must be between 1 and 500");
        if (NewPayeeAmountMinor <= 0 || NewPayeeAmountMinor > PerTransferMinor)
            throw new ArgumentOutOfRangeException(nameof(NewPayeeAmountMinor), "New-payee amount must be positive and within the transfer limit");
    }
}

public sealed record TransferLimitRequest(
    Guid CustomerId,
    string IdempotencyKey,
    long AmountMinor,
    string Currency,
    bool NewPayee,
    DateTimeOffset OccurredAt);

public sealed record TransferLimitDecision(
    bool Allowed,
    bool RequiresReview,
    string ReasonCode,
    long RemainingDailyMinor,
    int RemainingDailyCount);

public sealed class PaymentLimitPolicy
{
    private sealed record Usage(long AmountMinor, int TransferCount);
    private sealed record Reservation(TransferLimitRequest Request, TransferLimitDecision Decision);

    private readonly object _gate = new();
    private readonly Dictionary<(Guid CustomerId, DateOnly Date, string Currency), Usage> _usage = new();
    private readonly Dictionary<(Guid CustomerId, string Key), Reservation> _reservations = new();
    private readonly TransferLimit _limits;

    public PaymentLimitPolicy(TransferLimit limits)
    {
        limits.Validate();
        _limits = limits;
    }

    public TransferLimitDecision Reserve(TransferLimitRequest request)
    {
        ValidateRequest(request);
        var reservationKey = (request.CustomerId, request.IdempotencyKey);
        var businessDate = DateOnly.FromDateTime(request.OccurredAt.UtcDateTime);
        var usageKey = (request.CustomerId, businessDate, request.Currency);

        lock (_gate)
        {
            if (_reservations.TryGetValue(reservationKey, out var previous))
            {
                if (!SameTransfer(previous.Request, request))
                    throw new PaymentRejectedException("Limit idempotency key was reused with different transfer details");
                return previous.Decision;
            }

            var current = _usage.GetValueOrDefault(usageKey, new Usage(0, 0));
            var remainingAmount = Math.Max(0, _limits.DailyAmountMinor - current.AmountMinor);
            var remainingCount = Math.Max(0, _limits.DailyTransferCount - current.TransferCount);
            if (request.AmountMinor > _limits.PerTransferMinor)
                return Denied("PER_TRANSFER_LIMIT", remainingAmount, remainingCount);
            if (request.NewPayee && request.AmountMinor > _limits.NewPayeeAmountMinor)
                return Denied("NEW_PAYEE_LIMIT", remainingAmount, remainingCount);
            if (request.AmountMinor > remainingAmount)
                return Denied("DAILY_AMOUNT_LIMIT", remainingAmount, remainingCount);
            if (remainingCount == 0)
                return Denied("DAILY_COUNT_LIMIT", remainingAmount, remainingCount);

            var review = request.NewPayee && _limits.RequireReviewForNewPayee;
            var decision = new TransferLimitDecision(
                true,
                review,
                review ? "NEW_PAYEE_REVIEW" : "WITHIN_LIMITS",
                remainingAmount - request.AmountMinor,
                remainingCount - 1);
            _usage[usageKey] = new Usage(
                checked(current.AmountMinor + request.AmountMinor),
                checked(current.TransferCount + 1));
            _reservations.Add(reservationKey, new Reservation(request, decision));
            return decision;
        }
    }

    public TransferLimitDecision Reverse(Guid customerId, string idempotencyKey)
    {
        if (customerId == Guid.Empty || string.IsNullOrWhiteSpace(idempotencyKey))
            throw new ArgumentException("Customer and idempotency identifiers are required");
        lock (_gate)
        {
            var reservationKey = (customerId, idempotencyKey);
            if (!_reservations.TryGetValue(reservationKey, out var reservation))
                throw new KeyNotFoundException("Transfer reservation was not found");
            var request = reservation.Request;
            var usageKey = (
                customerId,
                DateOnly.FromDateTime(request.OccurredAt.UtcDateTime),
                request.Currency);
            var current = _usage.GetValueOrDefault(usageKey)
                ?? throw new InvalidOperationException("Daily limit ledger is inconsistent");
            if (current.TransferCount == 0 || current.AmountMinor < request.AmountMinor)
                throw new InvalidOperationException("Daily limit usage cannot be reversed safely");
            var reversed = new Usage(
                current.AmountMinor - request.AmountMinor,
                current.TransferCount - 1);
            _usage[usageKey] = reversed;
            _reservations.Remove(reservationKey);
            return new TransferLimitDecision(
                true,
                false,
                "LIMIT_RESERVATION_REVERSED",
                Math.Max(0, _limits.DailyAmountMinor - reversed.AmountMinor),
                Math.Max(0, _limits.DailyTransferCount - reversed.TransferCount));
        }
    }

    public TransferLimitDecision Remaining(Guid customerId, string currency, DateOnly businessDate)
    {
        if (customerId == Guid.Empty || !PaymentService.IsSupportedCurrency(currency))
            throw new ArgumentException("Customer and supported currency are required");
        lock (_gate)
        {
            var current = _usage.GetValueOrDefault((customerId, businessDate, currency), new Usage(0, 0));
            return new TransferLimitDecision(
                true,
                false,
                "REMAINING",
                Math.Max(0, _limits.DailyAmountMinor - current.AmountMinor),
                Math.Max(0, _limits.DailyTransferCount - current.TransferCount));
        }
    }

    public int PruneBefore(DateOnly firstRetainedDate)
    {
        lock (_gate)
        {
            var expiredKeys = _usage.Keys.Where(key => key.Date < firstRetainedDate).ToHashSet();
            foreach (var key in expiredKeys)
                _usage.Remove(key);
            var expiredReservations = _reservations
                .Where(pair => DateOnly.FromDateTime(pair.Value.Request.OccurredAt.UtcDateTime) < firstRetainedDate)
                .Select(pair => pair.Key)
                .ToArray();
            foreach (var key in expiredReservations)
                _reservations.Remove(key);
            return expiredKeys.Count;
        }
    }

    private static TransferLimitDecision Denied(string reason, long remainingAmount, int remainingCount) =>
        new(false, false, reason, remainingAmount, remainingCount);

    private static bool SameTransfer(TransferLimitRequest original, TransferLimitRequest retry) =>
        original.CustomerId == retry.CustomerId
        && original.IdempotencyKey == retry.IdempotencyKey
        && original.AmountMinor == retry.AmountMinor
        && original.Currency == retry.Currency
        && original.NewPayee == retry.NewPayee;

    private static void ValidateRequest(TransferLimitRequest request)
    {
        if (request.CustomerId == Guid.Empty)
            throw new PaymentRejectedException("Customer identifier is required");
        if (string.IsNullOrEmpty(request.IdempotencyKey) || request.IdempotencyKey.Length is < 8 or > 80
            || request.IdempotencyKey.Any(character =>
                !char.IsAsciiLetterOrDigit(character) && character is not ('.' or '_' or ':' or '-')))
            throw new PaymentRejectedException("Transfer idempotency key is invalid");
        if (request.AmountMinor <= 0)
            throw new PaymentRejectedException("Transfer amount must be positive");
        if (!PaymentService.IsSupportedCurrency(request.Currency))
            throw new PaymentRejectedException("Transfer currency is not supported");
        if (request.OccurredAt == default)
            throw new PaymentRejectedException("Transfer occurrence time is required");
    }
}
