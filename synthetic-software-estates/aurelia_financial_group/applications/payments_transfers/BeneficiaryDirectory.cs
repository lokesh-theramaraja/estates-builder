namespace Aurelia.Payments;

public enum BeneficiaryStatus
{
    PendingVerification,
    Verified,
    Suspended,
    Removed
}

public sealed record BeneficiaryVerification(
    string Provider,
    string EvidenceReference,
    string VerifiedBy,
    DateTimeOffset VerifiedAt,
    DateTimeOffset ExpiresAt);

public sealed record Beneficiary(
    Guid BeneficiaryId,
    Guid CustomerId,
    Guid DestinationAccountId,
    string DisplayName,
    string Currency,
    BeneficiaryStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    long Version,
    BeneficiaryVerification? Verification,
    string? StatusReason);

public sealed record CreateBeneficiaryRequest(
    Guid CustomerId,
    Guid DestinationAccountId,
    string DisplayName,
    string Currency,
    string IdempotencyKey);

public sealed class BeneficiaryDirectory
{
    private readonly object _gate = new();
    private readonly Dictionary<Guid, Beneficiary> _beneficiaries = new();
    private readonly Dictionary<(Guid CustomerId, string Key), (string Fingerprint, Guid BeneficiaryId)> _idempotency = new();
    private readonly Dictionary<(Guid CustomerId, Guid AccountId), Guid> _accountIndex = new();
    private const int MaximumBeneficiariesPerCustomer = 500;

    public Beneficiary Create(CreateBeneficiaryRequest request, DateTimeOffset now)
    {
        ValidateRequest(request);
        var fingerprint = string.Join(
            "|",
            request.CustomerId,
            request.DestinationAccountId,
            request.DisplayName.Trim(),
            request.Currency);
        var idempotencyScope = (request.CustomerId, request.IdempotencyKey);
        lock (_gate)
        {
            if (_idempotency.TryGetValue(idempotencyScope, out var previous))
            {
                if (!StringComparer.Ordinal.Equals(previous.Fingerprint, fingerprint))
                    throw new PaymentRejectedException("Beneficiary idempotency key was reused with different details");
                return _beneficiaries[previous.BeneficiaryId];
            }
            if (_accountIndex.TryGetValue((request.CustomerId, request.DestinationAccountId), out var existingId))
            {
                var existing = _beneficiaries[existingId];
                if (!StringComparer.OrdinalIgnoreCase.Equals(existing.DisplayName, request.DisplayName.Trim())
                    || !StringComparer.Ordinal.Equals(existing.Currency, request.Currency))
                    throw new PaymentRejectedException("Destination account already has a beneficiary with different details");
                _idempotency.Add(idempotencyScope, (fingerprint, existingId));
                return existing;
            }
            var count = _beneficiaries.Values.Count(item =>
                item.CustomerId == request.CustomerId && item.Status != BeneficiaryStatus.Removed);
            if (count >= MaximumBeneficiariesPerCustomer)
                throw new PaymentRejectedException("Beneficiary limit per customer was reached");
            var beneficiary = new Beneficiary(
                Guid.NewGuid(),
                request.CustomerId,
                request.DestinationAccountId,
                request.DisplayName.Trim(),
                request.Currency,
                BeneficiaryStatus.PendingVerification,
                now,
                now,
                1,
                null,
                null);
            _beneficiaries.Add(beneficiary.BeneficiaryId, beneficiary);
            _accountIndex.Add((request.CustomerId, request.DestinationAccountId), beneficiary.BeneficiaryId);
            _idempotency.Add(idempotencyScope, (fingerprint, beneficiary.BeneficiaryId));
            return beneficiary;
        }
    }

    public Beneficiary Verify(
        Guid customerId,
        Guid beneficiaryId,
        BeneficiaryVerification evidence,
        long expectedVersion)
    {
        ValidateEvidence(evidence);
        lock (_gate)
        {
            var current = GetOwned(customerId, beneficiaryId);
            EnsureVersion(current, expectedVersion);
            if (current.Status != BeneficiaryStatus.PendingVerification)
                throw new PaymentRejectedException("Only a pending beneficiary can be verified");
            var verified = current with
            {
                Status = BeneficiaryStatus.Verified,
                UpdatedAt = evidence.VerifiedAt,
                Version = checked(current.Version + 1),
                Verification = evidence
            };
            _beneficiaries[beneficiaryId] = verified;
            return verified;
        }
    }

    public Beneficiary Suspend(
        Guid customerId,
        Guid beneficiaryId,
        string reason,
        long expectedVersion,
        DateTimeOffset now)
    {
        var normalizedReason = RequiredText(reason, 240, "Suspension reason");
        lock (_gate)
        {
            var current = GetOwned(customerId, beneficiaryId);
            EnsureVersion(current, expectedVersion);
            if (current.Status is BeneficiaryStatus.Removed or BeneficiaryStatus.Suspended)
                throw new PaymentRejectedException("Beneficiary cannot be suspended in its current state");
            var suspended = current with
            {
                Status = BeneficiaryStatus.Suspended,
                UpdatedAt = now,
                Version = checked(current.Version + 1),
                StatusReason = normalizedReason
            };
            _beneficiaries[beneficiaryId] = suspended;
            return suspended;
        }
    }

    public Beneficiary Remove(
        Guid customerId,
        Guid beneficiaryId,
        string reason,
        long expectedVersion,
        DateTimeOffset now)
    {
        var normalizedReason = RequiredText(reason, 240, "Removal reason");
        lock (_gate)
        {
            var current = GetOwned(customerId, beneficiaryId);
            EnsureVersion(current, expectedVersion);
            if (current.Status == BeneficiaryStatus.Removed)
                return current;
            var removed = current with
            {
                Status = BeneficiaryStatus.Removed,
                UpdatedAt = now,
                Version = checked(current.Version + 1),
                StatusReason = normalizedReason
            };
            _beneficiaries[beneficiaryId] = removed;
            _accountIndex.Remove((customerId, current.DestinationAccountId));
            return removed;
        }
    }

    public Beneficiary Get(Guid customerId, Guid beneficiaryId)
    {
        lock (_gate)
        {
            return GetOwned(customerId, beneficiaryId);
        }
    }

    public IReadOnlyList<Beneficiary> List(Guid customerId, bool includeRemoved = false)
    {
        if (customerId == Guid.Empty)
            throw new ArgumentException("Customer identifier is required", nameof(customerId));
        lock (_gate)
        {
            return _beneficiaries.Values
                .Where(item => item.CustomerId == customerId)
                .Where(item => includeRemoved || item.Status != BeneficiaryStatus.Removed)
                .OrderBy(item => item.DisplayName, StringComparer.OrdinalIgnoreCase)
                .ThenBy(item => item.BeneficiaryId)
                .ToArray();
        }
    }

    public bool CanPay(Guid customerId, Guid beneficiaryId, string currency, DateTimeOffset now)
    {
        lock (_gate)
        {
            var beneficiary = GetOwned(customerId, beneficiaryId);
            return IsPayable(beneficiary, currency, now);
        }
    }

    public Beneficiary GetPayable(Guid customerId, Guid beneficiaryId, string currency, DateTimeOffset now)
    {
        lock (_gate)
        {
            var beneficiary = GetOwned(customerId, beneficiaryId);
            if (!IsPayable(beneficiary, currency, now))
                throw new PaymentRejectedException("Beneficiary is not verified for this currency or its verification expired");
            return beneficiary;
        }
    }

    public bool IsVerifiedDestination(
        Guid customerId,
        Guid destinationAccountId,
        string currency,
        DateTimeOffset now)
    {
        lock (_gate)
        {
            if (!_accountIndex.TryGetValue((customerId, destinationAccountId), out var beneficiaryId))
                return false;
            var beneficiary = _beneficiaries[beneficiaryId];
            return beneficiary.DestinationAccountId == destinationAccountId
                && IsPayable(beneficiary, currency, now);
        }
    }

    public int ExpireVerifications(DateTimeOffset now)
    {
        lock (_gate)
        {
            var expired = _beneficiaries.Values
                .Where(item => item.Status == BeneficiaryStatus.Verified)
                .Where(item => item.Verification is { } verification && verification.ExpiresAt <= now)
                .ToArray();
            foreach (var item in expired)
            {
                _beneficiaries[item.BeneficiaryId] = item with
                {
                    Status = BeneficiaryStatus.PendingVerification,
                    UpdatedAt = now,
                    Version = checked(item.Version + 1),
                    Verification = null
                };
            }
            return expired.Length;
        }
    }

    private Beneficiary GetOwned(Guid customerId, Guid beneficiaryId)
    {
        if (!_beneficiaries.TryGetValue(beneficiaryId, out var beneficiary)
            || beneficiary.CustomerId != customerId)
            throw new KeyNotFoundException("Beneficiary does not exist for this customer");
        return beneficiary;
    }

    private static bool IsPayable(Beneficiary beneficiary, string currency, DateTimeOffset now) =>
        beneficiary.Status == BeneficiaryStatus.Verified
        && beneficiary.Currency == currency
        && beneficiary.Verification is { } verification
        && verification.ExpiresAt > now;

    private static void EnsureVersion(Beneficiary beneficiary, long expectedVersion)
    {
        if (beneficiary.Version != expectedVersion)
            throw new PaymentRejectedException("Beneficiary version conflict; reload before retrying");
    }

    private static void ValidateRequest(CreateBeneficiaryRequest request)
    {
        if (request.CustomerId == Guid.Empty || request.DestinationAccountId == Guid.Empty)
            throw new ArgumentException("Customer and destination account identifiers are required");
        RequiredText(request.DisplayName, 80, "Beneficiary name");
        if (!PaymentService.IsSupportedCurrency(request.Currency))
            throw new ArgumentException("Beneficiary currency is not supported");
        if (string.IsNullOrEmpty(request.IdempotencyKey) || request.IdempotencyKey.Length is < 8 or > 80
            || request.IdempotencyKey.Any(character =>
                !char.IsAsciiLetterOrDigit(character) && character is not ('.' or '_' or ':' or '-')))
            throw new ArgumentException("Beneficiary idempotency key is invalid");
    }

    private static void ValidateEvidence(BeneficiaryVerification evidence)
    {
        ArgumentNullException.ThrowIfNull(evidence);
        RequiredText(evidence.Provider, 80, "Verification provider");
        RequiredText(evidence.EvidenceReference, 128, "Verification evidence reference");
        RequiredText(evidence.VerifiedBy, 120, "Verifier");
        if (evidence.VerifiedAt == default || evidence.ExpiresAt <= evidence.VerifiedAt)
            throw new ArgumentException("Verification evidence timestamps are invalid");
        if (evidence.ExpiresAt > evidence.VerifiedAt.AddDays(365))
            throw new ArgumentException("Verification evidence cannot be valid for more than one year");
    }

    private static string RequiredText(string value, int maximumLength, string label)
    {
        var normalized = value?.Trim();
        if (string.IsNullOrEmpty(normalized) || normalized.Length > maximumLength)
            throw new ArgumentException($"{label} must contain 1-{maximumLength} characters");
        return normalized;
    }
}
