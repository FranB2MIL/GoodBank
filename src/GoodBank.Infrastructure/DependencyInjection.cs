using GoodBank.Application.Abstractions.Gateways;
using GoodBank.Application.Abstractions.Persistence;
using GoodBank.Infrastructure.Banks.BadBank;
using GoodBank.Infrastructure.Banks.WorseBank;
using GoodBank.Infrastructure.Banks.WorstBank;
using GoodBank.Infrastructure.Persistence.InMemory;
using Microsoft.Extensions.DependencyInjection;

namespace GoodBank.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IAccountRepository, InMemoryAccountRepository>();
        services.AddSingleton<ITransferRepository, InMemoryTransferRepository>();
        services.AddSingleton<IBadBankClient, FakeBadBankClient>();
        services.AddSingleton<IBankGateway, BadBankAdapter>();
        services.AddSingleton<IWorseBankClient, FakeWorseBankClient>();
        services.AddSingleton<IBankGateway, WorseBankAdapter>();
        services.AddSingleton<IWorstBankClient, FakeWorstBankClient>();
        services.AddSingleton<WorstBankTicketStore>();
        services.AddSingleton<IBankGateway, WorstBankAdapter>();

        return services;
    }
}