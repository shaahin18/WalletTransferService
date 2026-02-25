using WalletTransferService.Domain;

namespace WalletTransferService.Application.Abstractions;

public interface IWalletRepository
{
    Wallet? Get(Guid walletId);

    /// <summary>
    /// نکته : اگر کیف پول وجود نداشت بسازش (برای تست خیلی کمک می‌کنه).
    /// </summary>
    Wallet GetOrCreate(Guid walletId, decimal initialBalance = 0m);

    IReadOnlyCollection<Wallet> GetAll();

    /// <summary>
    /// نکته : در InMemory عملاً لازم نیست، ولی برای سازگاری با ذخیره‌سازهای آینده نگهش داریم.
    /// </summary>
    void Upsert(Wallet wallet);
}
