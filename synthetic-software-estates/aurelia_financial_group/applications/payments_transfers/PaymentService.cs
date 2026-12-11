using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;

namespace Aurelia.Payments;

public sealed record PaymentRequest(Guid CustomerId, Guid SourceAccountId, Guid DestinationAccountId,
    long AmountMinor, string Currency, string CorrelationId);
public sealed record RiskRequest(string SubjectType, string SubjectId, long AmountMinor, string Currency, string CorrelationId);
public sealed record RiskResponse(string Decision, string ReasonCode);
public sealed record AccountSnapshot(Guid AccountId, Guid CustomerId, string Currency, long AvailableBalanceMinor, string Status);
public sealed record LedgerPosting(string TransactionId, Guid CustomerId, Guid DebitAccountId, Guid CreditAccountId,
    long AmountMinor, string Currency);
public sealed record PaymentResult(string PaymentId, string Status, string CorrelationId);
public sealed class PaymentRejectedException(string message) : Exception(message);

public sealed class RiskClient(HttpClient client)
{
    public async Task<RiskResponse> AssessAsync(PaymentRequest payment, CancellationToken ct)
    {
        using var response = await client.PostAsJsonAsync("/internal/v1/risk-assessments",
            new RiskRequest("PAYMENT", payment.CustomerId.ToString(), payment.AmountMinor, payment.Currency, payment.CorrelationId), ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<RiskResponse>(cancellationToken: ct)
            ?? throw new InvalidOperationException("Risk service returned an empty response");
    }
}

public sealed class LedgerClient(HttpClient client)
{
    public async Task<AccountSnapshot> ValidateTransferAsync(PaymentRequest payment, CancellationToken ct)
    {
        var source = await ReadAccountAsync(payment.SourceAccountId, ct);
        var destination = await ReadAccountAsync(payment.DestinationAccountId, ct);
        if (source.CustomerId != payment.CustomerId)
            throw new PaymentRejectedException("Source account does not belong to the customer");
        if (source.Status != "OPEN" || destination.Status != "OPEN")
            throw new PaymentRejectedException("Both accounts must be open");
        if (source.Currency != payment.Currency || destination.Currency != payment.Currency)
            throw new PaymentRejectedException("Payment currency does not match both accounts");
        return destination;
    }

    private async Task<AccountSnapshot> ReadAccountAsync(Guid accountId, CancellationToken ct)
    {
        using var response = await client.GetAsync($"/v1/accounts/{accountId}", ct);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            throw new PaymentRejectedException("Account does not exist");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AccountSnapshot>(cancellationToken: ct)
            ?? throw new InvalidOperationException("Ledger service returned an empty account");
    }

    public async Task PostAsync(LedgerPosting posting, string idempotencyKey, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/internal/v1/ledger/postings")
        {
            Content = JsonContent.Create(posting),
        };
        request.Headers.Add("Idempotency-Key", idempotencyKey);
        using var response = await client.SendAsync(request, ct);
        if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            throw new PaymentRejectedException("Ledger rejected the posting");
        response.EnsureSuccessStatusCode();
    }
}

public sealed class PaymentService(
    RiskClient risk,
    LedgerClient ledger,
    PaymentLimitPolicy limits,
    PaymentLifecycleRegistry lifecycle,
    BeneficiaryDirectory beneficiaries)
{
    private readonly Dictionary<(Guid CustomerId, string Key), PaymentRequest> _requests = new();
    private readonly Dictionary<(Guid CustomerId, string Key), PaymentResult> _completed = new();

    public async Task<PaymentResult> TransferAsync(string idempotencyKey, PaymentRequest request, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(idempotencyKey) || idempotencyKey.Length is < 8 or > 80 || idempotencyKey.Any(c =>
                !char.IsAsciiLetterOrDigit(c) && c is not ('.' or '_' or ':' or '-')))
            throw new PaymentRejectedException("Idempotency key must be 8-80 letters, digits, or . _ : -");
        if (request is null) throw new PaymentRejectedException("Payment request is required");
        if (request.CustomerId == Guid.Empty || request.SourceAccountId == Guid.Empty || request.DestinationAccountId == Guid.Empty)
            throw new PaymentRejectedException("Customer and account identifiers are required");
        if (request.SourceAccountId == request.DestinationAccountId)
            throw new PaymentRejectedException("Source and destination accounts must differ");
        if (request.AmountMinor <= 0 || request.AmountMinor > 10_000_000)
            throw new PaymentRejectedException("Payment amount is outside allowed limits");
        if (!IsSupportedCurrency(request.Currency))
            throw new PaymentRejectedException("Supported currencies are USD, EUR, and GBP");
        if (string.IsNullOrWhiteSpace(request.CorrelationId) || request.CorrelationId.Length is < 8 or > 80
            || request.CorrelationId.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('.' or '_' or ':' or '-')))
            throw new PaymentRejectedException("Correlation identifier must be 8-80 letters, digits, or . _ : -");

        var idempotencyScope = (request.CustomerId, idempotencyKey);
        lock (_requests)
        {
            if (_requests.TryGetValue(idempotencyScope, out var original) && original != request)
                throw new PaymentRejectedException("Idempotency key reused for a different payment");
            if (_completed.TryGetValue(idempotencyScope, out var completed)) return completed;
            _requests[idempotencyScope] = request;
        }

        var destination = await ledger.ValidateTransferAsync(request, ct);
        var now = DateTimeOffset.UtcNow;
        var isNewPayee = destination.CustomerId != request.CustomerId
            && !beneficiaries.IsVerifiedDestination(
                request.CustomerId,
                destination.AccountId,
                request.Currency,
                now);
        var paymentGuid = StablePaymentId(request.CustomerId, idempotencyKey);
        var paymentId = paymentGuid.ToString();
        var state = lifecycle.Create(paymentGuid, request, idempotencyKey, isNewPayee, now);
        isNewPayee = state.IsNewPayee;
        if (state.Status == PaymentStatus.Posted)
            return ToResult(state);
        if (state.Status is PaymentStatus.AwaitingReview or PaymentStatus.Declined or PaymentStatus.Failed or PaymentStatus.Returned)
            throw new PaymentRejectedException($"Payment cannot proceed from lifecycle status {state.Status}");

        if (state.Status == PaymentStatus.Received)
            state = lifecycle.BeginScreening(paymentGuid, state.Version, now);
        if (state.Status == PaymentStatus.Screening)
        {
            var decision = await risk.AssessAsync(request, ct);
            state = lifecycle.RecordRiskDecision(
                paymentGuid,
                state.Version,
                decision.Decision,
                decision.ReasonCode,
                DateTimeOffset.UtcNow);
            if (state.Status != PaymentStatus.Posting)
                throw new PaymentRejectedException($"Risk decision requires {state.Status} ({decision.ReasonCode})");
        }

        var limitDecision = limits.Reserve(new TransferLimitRequest(
            request.CustomerId,
            idempotencyKey,
            request.AmountMinor,
            request.Currency,
            isNewPayee,
            DateTimeOffset.UtcNow));
        if (!limitDecision.Allowed)
        {
            state = lifecycle.MarkFailed(
                paymentGuid,
                state.Version,
                limitDecision.ReasonCode,
                reconciliationRequired: false,
                now: DateTimeOffset.UtcNow);
            throw new PaymentRejectedException($"Transfer is not eligible for posting ({limitDecision.ReasonCode})");
        }
        state = lifecycle.MarkLimitReserved(paymentGuid, state.Version, DateTimeOffset.UtcNow);
        if (limitDecision.RequiresReview && !state.ManualReviewApproved)
        {
            state = lifecycle.MarkAwaitingReview(
                paymentGuid,
                state.Version,
                limitDecision.ReasonCode,
                DateTimeOffset.UtcNow);
            throw new PaymentRejectedException($"Transfer requires manual review ({limitDecision.ReasonCode})");
        }

        try
        {
            await ledger.PostAsync(
                new LedgerPosting(paymentId, request.CustomerId, request.SourceAccountId, request.DestinationAccountId,
                    request.AmountMinor, request.Currency),
                paymentId,
                ct);
        }
        catch (PaymentRejectedException e)
        {
            state = lifecycle.MarkFailed(
                paymentGuid,
                state.Version,
                "LEDGER_REJECTED",
                reconciliationRequired: false,
                now: DateTimeOffset.UtcNow);
            limits.Reverse(request.CustomerId, idempotencyKey);
            lifecycle.MarkLimitReversed(paymentGuid, state.Version, DateTimeOffset.UtcNow);
            throw new PaymentRejectedException($"Ledger rejected payment ({e.Message})");
        }
        catch (HttpRequestException)
        {
            lifecycle.MarkFailed(
                paymentGuid,
                state.Version,
                "LEDGER_OUTCOME_UNKNOWN",
                reconciliationRequired: true,
                now: DateTimeOffset.UtcNow);
            throw;
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            lifecycle.MarkFailed(
                paymentGuid,
                state.Version,
                "LEDGER_TIMEOUT",
                reconciliationRequired: true,
                now: DateTimeOffset.UtcNow);
            throw;
        }

        state = lifecycle.MarkPosted(paymentGuid, state.Version, DateTimeOffset.UtcNow);
        var result = ToResult(state);
        lock (_requests) _completed[idempotencyScope] = result;
        return result;
    }

    public PaymentLifecycleEntry ResolveReview(
        Guid customerId,
        Guid paymentId,
        long expectedVersion,
        bool approved,
        string reviewer,
        string reasonCode)
    {
        var existing = lifecycle.Get(customerId, paymentId);
        var updated = lifecycle.ResolveReview(
            paymentId,
            expectedVersion,
            approved,
            reviewer,
            reasonCode,
            DateTimeOffset.UtcNow);
        if (!approved && existing.LimitReserved)
        {
            limits.Reverse(customerId, existing.IdempotencyKey);
            updated = lifecycle.MarkLimitReversed(paymentId, updated.Version, DateTimeOffset.UtcNow);
        }
        return updated;
    }

    private static Guid StablePaymentId(Guid customerId, string idempotencyKey)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes($"{customerId:N}:{idempotencyKey}"));
        return new Guid(hash.AsSpan(0, 16));
    }

    private static PaymentResult ToResult(PaymentLifecycleEntry entry) =>
        new(entry.PaymentId.ToString(), entry.Status.ToString().ToUpperInvariant(), entry.CorrelationId);

    public static bool IsSupportedCurrency(string? currency) =>
        currency is "USD" or "EUR" or "GBP";
}
