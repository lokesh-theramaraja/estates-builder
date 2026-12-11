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
    public async Task ValidateTransferAsync(PaymentRequest payment, CancellationToken ct)
    {
        var source = await ReadAccountAsync(payment.SourceAccountId, ct);
        var destination = await ReadAccountAsync(payment.DestinationAccountId, ct);
        if (source.CustomerId != payment.CustomerId)
            throw new PaymentRejectedException("Source account does not belong to the customer");
        if (source.Status != "OPEN" || destination.Status != "OPEN")
            throw new PaymentRejectedException("Both accounts must be open");
        if (source.Currency != payment.Currency || destination.Currency != payment.Currency)
            throw new PaymentRejectedException("Payment currency does not match both accounts");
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

public sealed class PaymentService(RiskClient risk, LedgerClient ledger)
{
    private readonly Dictionary<string, PaymentRequest> _requests = new(StringComparer.Ordinal);
    private readonly Dictionary<string, PaymentResult> _completed = new(StringComparer.Ordinal);

    public async Task<PaymentResult> TransferAsync(string idempotencyKey, PaymentRequest request, CancellationToken ct)
    {
        if (idempotencyKey.Length is < 8 or > 80 || idempotencyKey.Any(c =>
                !char.IsAsciiLetterOrDigit(c) && c is not ('.' or '_' or ':' or '-')))
            throw new PaymentRejectedException("Idempotency key must be 8-80 letters, digits, or . _ : -");
        if (request is null) throw new PaymentRejectedException("Payment request is required");
        if (request.CustomerId == Guid.Empty || request.SourceAccountId == Guid.Empty || request.DestinationAccountId == Guid.Empty)
            throw new PaymentRejectedException("Customer and account identifiers are required");
        if (request.SourceAccountId == request.DestinationAccountId)
            throw new PaymentRejectedException("Source and destination accounts must differ");
        if (request.AmountMinor <= 0 || request.AmountMinor > 10_000_000)
            throw new PaymentRejectedException("Payment amount is outside allowed limits");
        if (request.Currency is not ("USD" or "EUR" or "GBP"))
            throw new PaymentRejectedException("Supported currencies are USD, EUR, and GBP");
        if (string.IsNullOrWhiteSpace(request.CorrelationId) || request.CorrelationId.Length is < 8 or > 80)
            throw new PaymentRejectedException("Correlation identifier must be 8-80 characters");

        lock (_requests)
        {
            if (_requests.TryGetValue(idempotencyKey, out var original) && original != request)
                throw new PaymentRejectedException("Idempotency key reused for a different payment");
            if (_completed.TryGetValue(idempotencyKey, out var completed)) return completed;
            _requests[idempotencyKey] = request;
        }

        await ledger.ValidateTransferAsync(request, ct);
        var decision = await risk.AssessAsync(request, ct);
        if (decision.Decision != "APPROVE")
            throw new PaymentRejectedException($"Risk decision rejected payment ({decision.ReasonCode})");

        var paymentId = StablePaymentId(idempotencyKey);
        await ledger.PostAsync(new LedgerPosting(paymentId, request.CustomerId, request.SourceAccountId, request.DestinationAccountId,
            request.AmountMinor, request.Currency), idempotencyKey, ct);
        var result = new PaymentResult(paymentId, "POSTED", request.CorrelationId);
        lock (_requests) _completed[idempotencyKey] = result;
        return result;
    }

    private static string StablePaymentId(string idempotencyKey)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(idempotencyKey));
        return new Guid(hash.AsSpan(0, 16)).ToString();
    }
}
