using GoodBank.Application.Abstractions.Persistence;
using GoodBank.Domain.Entities;
using GoodBank.Domain.ValueObjects;

namespace GoodBank.Infrastructure.Persistence.InMemory;

public static class SeedData
{
    public static async Task SeedAsync(IAccountRepository accounts)
    {
        await OpenWithBalance(accounts, "0010000001", "Ana Gómez", 150_000m);
        await OpenWithBalance(accounts, "0010000002", "Bruno Díaz", 80_000m);
        await OpenWithBalance(accounts, "0010000003", "Carla Ruiz", 0m);
    }

    private static async Task OpenWithBalance(IAccountRepository accounts, string number, string holder, decimal balance)
    {
        var account = Account.Open(AccountNumber.From(number), holder);

        if (balance > 0)
            account.Credit(Money.From(balance));

        await accounts.AddAsync(account);
    }
}