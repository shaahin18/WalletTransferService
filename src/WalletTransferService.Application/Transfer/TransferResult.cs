namespace WalletTransferService.Application.Transfer;

public sealed record TransferResult(
    bool Succeeded,
    TransferFailureReason FailureReason,
    Guid TransactionId
);
