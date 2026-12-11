using Aurelia.Payments;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient<RiskClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["RiskServiceUrl"] ?? "http://localhost:8085");
    client.Timeout = TimeSpan.FromSeconds(3);
});
builder.Services.AddHttpClient<LedgerClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["LedgerServiceUrl"] ?? "http://localhost:8083");
    client.Timeout = TimeSpan.FromSeconds(5);
});
builder.Services.AddSingleton(new PaymentLimitPolicy(new TransferLimit(
    PerTransferMinor: 10_000_000,
    DailyAmountMinor: 25_000_000,
    DailyTransferCount: 20,
    NewPayeeAmountMinor: 2_500_000,
    RequireReviewForNewPayee: true)));
builder.Services.AddSingleton<PaymentLifecycleRegistry>();
builder.Services.AddSingleton<BeneficiaryDirectory>();
builder.Services.AddSingleton<ScheduledTransferService>();
builder.Services.AddSingleton<PaymentService>();
var app = builder.Build();

app.MapPost("/v1/payments", async (PaymentRequest request, HttpRequest http, PaymentService service, CancellationToken ct) =>
{
    var key = http.Headers["Idempotency-Key"].FirstOrDefault();
    if (string.IsNullOrWhiteSpace(key))
        return Results.BadRequest(new { error = "Idempotency-Key header is required" });
    try
    {
        var result = await service.TransferAsync(key, request, ct);
        return Results.Ok(result);
    }
    catch (PaymentRejectedException e)
    {
        return Results.Conflict(new { error = e.Message });
    }
});

app.Run();
