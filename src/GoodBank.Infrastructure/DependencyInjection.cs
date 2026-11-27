using GoodBank.Application.Abstractions.Persistence;
using GoodBank.Infrastructure.Persistence.InMemory;
using Microsoft.Extensions.DependencyInjection;

namespace GoodBank.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IAccountRepository, InMemoryAccountRepository>();
        services.AddSingleton<ITransferRepository, InMemoryTransferRepository>();

        return services;
    }
}