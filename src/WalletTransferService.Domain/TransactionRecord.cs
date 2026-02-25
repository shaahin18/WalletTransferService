namespace WalletTransferService.Domain;

public enum TransactionStatus
{
    Success = 1,
    Failed = 2
}

public sealed record TransactionRecord(
    Guid TransactionId,
    Guid FromWalletId,
    Guid ToWalletId,
    decimal Amount,
    DateTimeOffset TimestampUtc,
    TransactionStatus Status,
    string? FailureReason
);
