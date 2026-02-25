namespace WalletTransferService.Application.Transfer;

public enum TransferFailureReason
{
    None = 0,
    InvalidInput = 1,
    WalletNotFound = 2,
    SameWallet = 3,
    InsufficientFunds = 4
}
