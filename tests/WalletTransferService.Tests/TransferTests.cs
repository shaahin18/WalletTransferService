using WalletTransferService.Application.Abstractions;
using WalletTransferService.Application.Transfer;
using WalletTransferService.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace WalletTransferService.Tests;

public sealed class TransferTests
{
    private static ServiceProvider Build()
    {
        var sc = new ServiceCollection();
        sc.AddWalletTransferInMemory();
        return sc.BuildServiceProvider();
    }

    [Fact]
    public void Transfer_Succeeds_WhenFundsAreEnough()
    {
        var sp = Build();
        var wallets = sp.GetRequiredService<IWalletRepository>();
        var svc = sp.GetRequiredService<IWalletTransferService>();

        var a = Guid.NewGuid();
        var b = Guid.NewGuid();

        wallets.GetOrCreate(a, 100m);
        wallets.GetOrCreate(b, 50m);

        var ok = svc.Transfer(a, b, 30m);

        Assert.True(ok);
        Assert.Equal(70m, wallets.Get(a)!.Balance);
        Assert.Equal(80m, wallets.Get(b)!.Balance);
    }

    [Fact]
    public void Transfer_Fails_Atomically_WhenFundsAreInsufficient()
    {
        var sp = Build();
        var wallets = sp.GetRequiredService<IWalletRepository>();
        var svc = sp.GetRequiredService<IWalletTransferService>();

        var a = Guid.NewGuid();
        var b = Guid.NewGuid();

        wallets.GetOrCreate(a, 10m);
        wallets.GetOrCreate(b, 50m);

        var ok = svc.Transfer(a, b, 30m);

        Assert.False(ok);
        Assert.Equal(10m, wallets.Get(a)!.Balance);
        Assert.Equal(50m, wallets.Get(b)!.Balance);
    }

    [Fact]
    public async Task Transfer_IsThreadSafe_NoMoneyIsCreatedOrLost()
    {
        var sp = Build();
        var wallets = sp.GetRequiredService<IWalletRepository>();
        var svc = sp.GetRequiredService<IWalletTransferService>();

        var ids = Enumerable.Range(0, 10).Select(_ => Guid.NewGuid()).ToArray();

        foreach (var id in ids)
            wallets.GetOrCreate(id, 1000m);

        var initialTotal = wallets.GetAll().Sum(w => w.Balance);

        var rnd = new Random(123);
        var tasks = new List<Task>();

        // نکته  : اینجا عمداً فشار همزمانی می‌ذاریم تا race condition لو بره.
        for (int i = 0; i < 2000; i++)
        {
            tasks.Add(Task.Run(() =>
            {
                var from = ids[rnd.Next(ids.Length)];
                var to = ids[rnd.Next(ids.Length)];
                if (from == to) return;

                var amount = rnd.Next(1, 50);
                svc.Transfer(from, to, amount);
            }));
        }

        await Task.WhenAll(tasks);

        var finalWallets = wallets.GetAll();
        var finalTotal = finalWallets.Sum(w => w.Balance);

        Assert.Equal(initialTotal, finalTotal);

        // هیچ موجودی نباید منفی بشه
        Assert.All(finalWallets, w => Assert.True(w.Balance >= 0m));
    }
}
