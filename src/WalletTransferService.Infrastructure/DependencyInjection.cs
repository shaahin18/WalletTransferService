using Microsoft.Extensions.DependencyInjection;
using WalletTransferService.Application.Abstractions;
using WalletTransferService.Application.Transfer;
// نکته  : اسم کلاس UseCase با namespace اصلی یکیه (WalletTransferService) و ممکنه ابهام بسازه.
// برای اینکه کامپایلر اشتباه نکنه، اینجا یک alias می‌ذاریم.
using WalletTransferUseCase = global::WalletTransferService.Application.Transfer.WalletTransferService;
using WalletTransferService.Infrastructure.InMemory;

namespace WalletTransferService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddWalletTransferInMemory(this IServiceCollection services)
    {
        // Storage
        services.AddSingleton<IWalletRepository, InMemoryWalletRepository>();
        services.AddSingleton<ITransactionLogRepository, InMemoryTransactionLogRepository>();

        // Concurrency
        services.AddSingleton<IWalletLockManager, InMemoryWalletLockManager>();

        // Use case
        services.AddSingleton<IWalletTransferService, WalletTransferUseCase>();

        return services;
    }
}
