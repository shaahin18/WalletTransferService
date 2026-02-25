namespace WalletTransferService.Application.Abstractions;

public interface IWalletLockManager
{
    /// <summary>
    /// نکته : برای جلوگیری از deadlock، اجرای action باید داخل قفل‌های مرتب‌شده انجام بشه.
    /// </summary>
    T ExecuteInWalletLocks<T>(Guid walletA, Guid walletB, Func<T> action);

    void ExecuteInWalletLocks(Guid walletA, Guid walletB, Action action);
}
