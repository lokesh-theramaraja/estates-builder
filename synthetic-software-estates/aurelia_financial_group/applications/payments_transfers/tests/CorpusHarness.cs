using System.Globalization;
using System.Text.Json;
using Aurelia.Payments;

var corpusPath = FindCorpus();
var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
var rows = File.ReadLines(corpusPath)
    .Select((line, index) => JsonSerializer.Deserialize<Scenario>(line, jsonOptions)
        ?? throw new InvalidDataException($"Scenario row {index + 1} is empty"))
    .ToArray();
Check(rows.Length >= 2_500, "payment scenario corpus is too small");

var identifiers = new HashSet<string>(StringComparer.Ordinal);
var allowed = 0;
var denied = 0;
foreach (var row in rows)
{
    Check(identifiers.Add(row.ScenarioId), $"duplicate scenario {row.ScenarioId}");
    Check(row.ScenarioId.StartsWith("PAY-", StringComparison.Ordinal), "scenario ID format is invalid");
    Check(Guid.TryParse(row.CustomerId, out var customerId) && customerId != Guid.Empty,
        "customer reference is invalid");
    Check(PaymentService.IsSupportedCurrency(row.Currency), "currency is not supported");
    Check(row.IdempotencyKey.Length is >= 8 and <= 80, "idempotency key is invalid");
    Check(row.Region.Length == 2 && row.Channel.Length > 0, "scenario business context is incomplete");
    Check(row.SettlementPurpose.Length > 0, "settlement purpose is missing");
    Check(row.DailyAmountMinor >= row.PerTransferMinor, "daily amount must cover a transfer");
    Check(row.NewPayeeAmountMinor is > 0 && row.NewPayeeAmountMinor <= row.PerTransferMinor,
        "new-payee threshold is invalid");
    Check(row.PriorCount >= 0 && row.PriorCount <= row.DailyTransferCount, "prior count is invalid");
    Check(row.PriorAmountMinor >= 0 && row.PriorAmountMinor <= row.DailyAmountMinor,
        "prior amount is invalid");
    Check(row.PriorCount == 0 ? row.PriorAmountMinor == 0 : row.PriorAmountMinor >= row.PriorCount,
        "prior usage cannot be distributed into positive transfers");

    var policy = new PaymentLimitPolicy(new TransferLimit(
        row.PerTransferMinor,
        row.DailyAmountMinor,
        row.DailyTransferCount,
        row.NewPayeeAmountMinor,
        row.RequireReviewForNewPayee));
    var occurredAt = DateTimeOffset.Parse(row.OccurredAtUtc, CultureInfo.InvariantCulture);
    SeedUsage(policy, row, customerId, occurredAt);

    var request = new TransferLimitRequest(
        customerId,
        row.IdempotencyKey,
        row.AmountMinor,
        row.Currency,
        row.NewPayee,
        occurredAt);
    var decision = policy.Reserve(request);
    Check(decision.Allowed == row.ExpectedAllowed, $"{row.ScenarioId}: allow/deny mismatch");
    Check(decision.ReasonCode == row.ExpectedReason, $"{row.ScenarioId}: reason mismatch");
    Check(decision.RequiresReview == row.ExpectedReview, $"{row.ScenarioId}: review mismatch");
    if (decision.Allowed)
    {
        var retry = policy.Reserve(request);
        Check(retry == decision, $"{row.ScenarioId}: idempotent retry changed its decision");
        if (row.VerifyChangedPayloadRejection)
        {
            try
            {
                policy.Reserve(request with { AmountMinor = request.AmountMinor + 1 });
                throw new InvalidOperationException($"{row.ScenarioId}: changed idempotency payload was accepted");
            }
            catch (PaymentRejectedException)
            {
                // A scoped key cannot be reused for a different payment amount.
            }
        }
        allowed++;
    }
    else
    {
        denied++;
    }
}

Check(identifiers.Count == rows.Length, "not every payment scenario was checked");
Check(allowed > 1_500 && denied > 100, "corpus lacks positive and rejected scenarios");
Console.WriteLine($"Validated {rows.Length} payment-limit scenarios ({allowed} allowed, {denied} denied).");

static void SeedUsage(
    PaymentLimitPolicy policy,
    Scenario row,
    Guid customerId,
    DateTimeOffset occurredAt)
{
    if (row.PriorCount == 0) return;
    var baseAmount = row.PriorAmountMinor / row.PriorCount;
    var remainder = row.PriorAmountMinor % row.PriorCount;
    for (var index = 0; index < row.PriorCount; index++)
    {
        var amount = baseAmount + (index < remainder ? 1 : 0);
        var seeded = policy.Reserve(new TransferLimitRequest(
            customerId,
            $"seed-{row.ScenarioId}-{index:D3}",
            amount,
            row.Currency,
            false,
            occurredAt));
        Check(seeded.Allowed, $"{row.ScenarioId}: valid prior usage was rejected");
    }
}

static string FindCorpus()
{
    var candidates = new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory };
    foreach (var candidate in candidates)
    {
        var directory = new DirectoryInfo(candidate);
        while (directory is not null)
        {
            var path = Path.Combine(directory.FullName, "testdata", "payment_scenarios.jsonl");
            if (File.Exists(path)) return path;
            directory = directory.Parent;
        }
    }
    throw new FileNotFoundException("Could not locate testdata/payment_scenarios.jsonl");
}

static void Check(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

sealed class Scenario
{
    public string ScenarioId { get; set; } = "";
    public string CustomerId { get; set; } = "";
    public string IdempotencyKey { get; set; } = "";
    public long AmountMinor { get; set; }
    public string Currency { get; set; } = "";
    public bool NewPayee { get; set; }
    public long PerTransferMinor { get; set; }
    public long DailyAmountMinor { get; set; }
    public int DailyTransferCount { get; set; }
    public long NewPayeeAmountMinor { get; set; }
    public bool RequireReviewForNewPayee { get; set; }
    public long PriorAmountMinor { get; set; }
    public int PriorCount { get; set; }
    public string OccurredAtUtc { get; set; } = "";
    public string Channel { get; set; } = "";
    public string Region { get; set; } = "";
    public bool ExpectedAllowed { get; set; }
    public string ExpectedReason { get; set; } = "";
    public bool ExpectedReview { get; set; }
    public bool VerifyChangedPayloadRejection { get; set; }
    public string SettlementPurpose { get; set; } = "";
}
