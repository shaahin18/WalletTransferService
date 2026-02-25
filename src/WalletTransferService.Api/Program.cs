using Microsoft.AspNetCore.Mvc;
using WalletTransferService.Application.Abstractions;
using WalletTransferService.Application.Transfer;
using WalletTransferService.Domain;
using WalletTransferService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddWalletTransferInMemory();

var app = builder.Build();

Seed(app.Services);

app.UseSwagger();
app.UseSwaggerUI();

app.Use(async (ctx, next) =>
{
    //  یک میدل ور ساده برای traceId تا دیباگ راحت‌تر بشه
    ctx.Response.Headers["X-Trace-Id"] = ctx.TraceIdentifier;
    await next();
});

app.MapGet("/api/wallets", ([FromServices] IWalletRepository repo) =>
{
    var wallets = repo.GetAll().Select(w => new { w.WalletId, w.Balance });
    return Results.Ok(wallets);
});

app.MapGet("/api/wallets/{walletId:guid}", ([FromServices] IWalletRepository repo, Guid walletId) =>
{
    var w = repo.Get(walletId);
    return w is null
        ? Results.NotFound()
        : Results.Ok(new { w.WalletId, w.Balance });
});

app.MapPost("/api/wallets", ([FromServices] IWalletRepository repo, [FromBody] CreateWalletRequest req) =>
{
    if (req.WalletId == Guid.Empty) req = req with { WalletId = Guid.NewGuid() };
    if (req.InitialBalance < 0m) return Results.BadRequest(new { message = "InitialBalance cannot be negative." });

    var w = repo.GetOrCreate(req.WalletId, req.InitialBalance);
    return Results.Created($"/api/wallets/{w.WalletId}", new { w.WalletId, w.Balance });
});

app.MapPost("/api/transfers", (
    [FromServices] IWalletTransferService svc,
    [FromBody] TransferRequest req) =>
{
    var result = svc.TransferDetailed(req.FromWalletId, req.ToWalletId, req.Amount);

    return Results.Ok(new
    {
        result.Succeeded,
        result.FailureReason,
        result.TransactionId
    });
});

app.MapGet("/api/transactions", ([FromServices] ITransactionLogRepository log, int take = 50) =>
{
    var items = log.GetRecent(Math.Clamp(take, 1, 500));
    return Results.Ok(items);
});

app.Run();

static void Seed(IServiceProvider services)
{
    using var scope = services.CreateScope();
    var repo = scope.ServiceProvider.GetRequiredService<IWalletRepository>();

    //  چند دیتا تستی ثابت
    repo.GetOrCreate(Guid.Parse("11111111-1111-1111-1111-111111111111"), 1000m);
    repo.GetOrCreate(Guid.Parse("22222222-2222-2222-2222-222222222222"), 500m);
    repo.GetOrCreate(Guid.Parse("33333333-3333-3333-3333-333333333333"), 250m);
}

public sealed record CreateWalletRequest(Guid WalletId, decimal InitialBalance);
public sealed record TransferRequest(Guid FromWalletId, Guid ToWalletId, decimal Amount);
