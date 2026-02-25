using WalletTransferService.Application.Abstractions;
using WalletTransferService.Application.Transfer;
using WalletTransferService.Blazor;
using WalletTransferService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddWalletTransferInMemory();

var app = builder.Build();

Seed(app.Services);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();

app.Run();

static void Seed(IServiceProvider services)
{
    using var scope = services.CreateScope();
    var repo = scope.ServiceProvider.GetRequiredService<IWalletRepository>();

    repo.GetOrCreate(Guid.Parse("11111111-1111-1111-1111-111111111111"), 1000m);
    repo.GetOrCreate(Guid.Parse("22222222-2222-2222-2222-222222222222"), 500m);
    repo.GetOrCreate(Guid.Parse("33333333-3333-3333-3333-333333333333"), 250m);
}
