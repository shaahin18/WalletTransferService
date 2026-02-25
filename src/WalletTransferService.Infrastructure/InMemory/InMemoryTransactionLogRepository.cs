using System.Collections.Concurrent;
using WalletTransferService.Application.Abstractions;
using WalletTransferService.Domain;

namespace WalletTransferService.Infrastructure.InMemory;

public sealed class InMemoryTransactionLogRepository : ITransactionLogRepository
{
    private readonly ConcurrentQueue<TransactionRecord> _records = new();

    public void Add(TransactionRecord record)
        => _records.Enqueue(record);

    public IReadOnlyList<TransactionRecord> GetRecent(int take = 200)
    {
        if (take <= 0) return Array.Empty<TransactionRecord>();

        // نکته  : چون ConcurrentQueue مستقیم reverse/take نداره، یک snapshot می‌گیریم.
        var snapshot = _records.ToArray();
        return snapshot
            .OrderByDescending(r => r.TimestampUtc)
            .Take(take)
            .ToArray();
    }
}
