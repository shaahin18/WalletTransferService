namespace WalletTransferService.Domain;

public sealed class Wallet
{
    public Guid WalletId { get; }
    public decimal Balance { get; private set; }

    public Wallet(Guid walletId, decimal initialBalance)
    {
        if (walletId == Guid.Empty) throw new ArgumentException("WalletId cannot be empty.", nameof(walletId));
        if (initialBalance < 0m) throw new ArgumentOutOfRangeException(nameof(initialBalance), "Initial balance cannot be negative.");

        WalletId = walletId;
        Balance = Normalize(initialBalance);
    }

    public bool TryDebit(decimal amount)
    {
        amount = Normalize(amount);

        if (amount <= 0m) return false;
        if (Balance < amount) return false;

        Balance = Normalize(Balance - amount);
        return true;
    }

    public bool TryCredit(decimal amount)
    {
        amount = Normalize(amount);

        if (amount <= 0m) return false;

        Balance = Normalize(Balance + amount);
        return true;
    }

    public void SetBalance(decimal newBalance)
    {
        // نکته  : این متد فقط برای storage layer مفیده؛ داخل بیزینس بهتره با Debit/Credit کار کرد.
        if (newBalance < 0m) throw new ArgumentOutOfRangeException(nameof(newBalance), "Balance cannot be negative.");
        Balance = Normalize(newBalance);
    }

    private static decimal Normalize(decimal value)
    {
        // نکته  : برای پول، بهتره یک قانون رُند کردن ثابت داشته باشیم.
        // اینجا 2 رقم اعشار در نظر گرفته شده؛ اگر دامنه طلا اعشار بیشتری خواست، همین‌جا تغییرش میدیم.
        return decimal.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}
