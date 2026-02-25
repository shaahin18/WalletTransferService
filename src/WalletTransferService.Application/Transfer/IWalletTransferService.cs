namespace WalletTransferService.Application.Transfer;

public interface IWalletTransferService
{
    /// <summary>
    /// امضای مورد انتظار تسک: اگر انتقال انجام شد true وگرنه false.
    /// </summary>
    bool Transfer(Guid fromWalletId, Guid toWalletId, decimal amount);

    /// <summary>
    /// نکته  : این متد برای دیباگ/پنل بهتره چون دلیل شکست رو هم می‌ده.
    /// </summary>
    TransferResult TransferDetailed(Guid fromWalletId, Guid toWalletId, decimal amount);
}
