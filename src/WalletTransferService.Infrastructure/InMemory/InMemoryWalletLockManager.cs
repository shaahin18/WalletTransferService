using System.Collections.Concurrent;
using WalletTransferService.Application.Abstractions;

namespace WalletTransferService.Infrastructure.InMemory;

public sealed class InMemoryWalletLockManager : IWalletLockManager
{
    private readonly ConcurrentDictionary<Guid, object> _locks = new();

    public T ExecuteInWalletLocks<T>(Guid walletA, Guid walletB, Func<T> action)
    {
        if (action is null) throw new ArgumentNullException(nameof(action));

        // نکته  : ترتیب ثابت برای جلوگیری از deadlock
        var (first, second) = Order(walletA, walletB);

        var firstLock = _locks.GetOrAdd(first, _ => new object());
        var secondLock = _locks.GetOrAdd(second, _ => new object());

        lock (firstLock)
        {
            lock (secondLock)
            {
                return action();
            }
        }
    }

    public void ExecuteInWalletLocks(Guid walletA, Guid walletB, Action action)
        => ExecuteInWalletLocks(walletA, walletB, () =>
        {
            action();
            return 0;
        });

    private static (Guid First, Guid Second) Order(Guid a, Guid b)
        => a.CompareTo(b) <= 0 ? (a, b) : (b, a);
}
