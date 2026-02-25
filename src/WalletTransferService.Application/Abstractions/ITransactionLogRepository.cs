using WalletTransferService.Domain;

namespace WalletTransferService.Application.Abstractions;

public interface ITransactionLogRepository
{
    void Add(TransactionRecord record);
    IReadOnlyList<TransactionRecord> GetRecent(int take = 200);
}
