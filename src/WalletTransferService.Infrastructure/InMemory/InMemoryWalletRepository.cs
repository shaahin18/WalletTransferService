using System.Collections.Concurrent;
using WalletTransferService.Application.Abstractions;
using WalletTransferService.Domain;

namespace WalletTransferService.Infrastructure.InMemory;

public sealed class InMemoryWalletRepository : IWalletRepository
{
    private readonly ConcurrentDictionary<Guid, Wallet> _store = new();

    public Wallet? Get(Guid walletId)
        => _store.TryGetValue(walletId, out var wallet) ? wallet : null;

    public Wallet GetOrCreate(Guid walletId, decimal initialBalance = 0m)
        => _store.GetOrAdd(walletId, id => new Wallet(id, initialBalance));

    public IReadOnlyCollection<Wallet> GetAll()
        => _store.Values
            .OrderBy(w => w.WalletId)
            .ToArray();

    public void Upsert(Wallet wallet)
    {
        if (wallet is null) throw new ArgumentNullException(nameof(wallet));
        _store[wallet.WalletId] = wallet;
    }
}
