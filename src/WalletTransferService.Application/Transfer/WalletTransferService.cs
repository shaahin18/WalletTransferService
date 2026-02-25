using WalletTransferService.Application.Abstractions;
using WalletTransferService.Domain;

namespace WalletTransferService.Application.Transfer;

public sealed class WalletTransferService : IWalletTransferService
{
    private readonly IWalletRepository _wallets;
    private readonly ITransactionLogRepository _txLog;
    private readonly IWalletLockManager _locks;

    public WalletTransferService(
        IWalletRepository wallets,
        ITransactionLogRepository txLog,
        IWalletLockManager locks)
    {
        _wallets = wallets ?? throw new ArgumentNullException(nameof(wallets));
        _txLog = txLog ?? throw new ArgumentNullException(nameof(txLog));
        _locks = locks ?? throw new ArgumentNullException(nameof(locks));
    }

    public bool Transfer(Guid fromWalletId, Guid toWalletId, decimal amount)
        => TransferDetailed(fromWalletId, toWalletId, amount).Succeeded;

    public TransferResult TransferDetailed(Guid fromWalletId, Guid toWalletId, decimal amount)
    {
        var txId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        // Guard clauses (ورودی‌های نامعتبر سریع برگشت بخورن)
        if (fromWalletId == Guid.Empty || toWalletId == Guid.Empty || amount <= 0m)
        {
            WriteLog(txId, fromWalletId, toWalletId, amount, now, TransactionStatus.Failed, "Invalid input.");
            return new TransferResult(false, TransferFailureReason.InvalidInput, txId);
        }

        if (fromWalletId == toWalletId)
        {
            WriteLog(txId, fromWalletId, toWalletId, amount, now, TransactionStatus.Failed, "Source and destination are the same.");
            return new TransferResult(false, TransferFailureReason.SameWallet, txId);
        }

        //  اینجا ریسک همزمانی داریم، پس کل منطق انتقال باید داخل قفل‌ها انجام بشه.
        TransferResult result = _locks.ExecuteInWalletLocks(fromWalletId, toWalletId, () =>
        {
            var from = _wallets.Get(fromWalletId);
            var to = _wallets.Get(toWalletId);

            if (from is null || to is null)
            {
                WriteLog(txId, fromWalletId, toWalletId, amount, now, TransactionStatus.Failed, "Wallet not found.");
                return new TransferResult(false, TransferFailureReason.WalletNotFound, txId);
            }

            // اول debit، اگر شکست خورد هیچ تغییری نباید ایجاد بشه
            if (!from.TryDebit(amount))
            {
                WriteLog(txId, fromWalletId, toWalletId, amount, now, TransactionStatus.Failed, "Insufficient funds.");
                return new TransferResult(false, TransferFailureReason.InsufficientFunds, txId);
            }

            // credit باید موفق بشه (ولی برای ایمنی چک می‌کنیم)
            if (!to.TryCredit(amount))
            {
                // نکته : اینجا عملاً نباید رخ بده چون amount>0 هست.
                // ولی اگر رخ داد باید rollback کنیم تا atomicity حفظ بشه.
                from.TryCredit(amount);
                WriteLog(txId, fromWalletId, toWalletId, amount, now, TransactionStatus.Failed, "Unexpected credit failure.");
                return new TransferResult(false, TransferFailureReason.InvalidInput, txId);
            }

            // Upsert برای سازگاری با ذخیره‌سازهای آینده
            _wallets.Upsert(from);
            _wallets.Upsert(to);

            WriteLog(txId, fromWalletId, toWalletId, amount, now, TransactionStatus.Success, null);
            return new TransferResult(true, TransferFailureReason.None, txId);
        });

        return result;
    }


    private void WriteLog(Guid txId, Guid from, Guid to, decimal amount, DateTimeOffset ts, TransactionStatus status, string? failureReason)
    {
        _txLog.Add(new TransactionRecord(
            TransactionId: txId,
            FromWalletId: from,
            ToWalletId: to,
            Amount: amount,
            TimestampUtc: ts,
            Status: status,
            FailureReason: failureReason
        ));
    }
}
