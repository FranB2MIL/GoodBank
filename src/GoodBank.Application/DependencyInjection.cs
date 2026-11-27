using GoodBank.Application.Abstractions.Gateways;
using GoodBank.Application.Accounts.GetAccount;
using GoodBank.Application.Transfers.Strategies;
using GoodBank.Application.Transfers.TransferMoney;
using Microsoft.Extensions.DependencyInjection;

namespace GoodBank.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IBankGatewayRegistry, BankGatewayRegistry>();

        services.AddScoped<ITransferStrategy, InternalTransferStrategy>();
        services.AddScoped<ITransferStrategy, ExternalTransferStrategy>();

        services.AddScoped<TransferMoneyUseCase>();
        services.AddScoped<GetAccountUseCase>();

        return services;
    }
}