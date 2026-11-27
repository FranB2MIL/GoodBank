using System.Collections.Concurrent;
using GoodBank.Application.Abstractions.Persistence;
using GoodBank.Domain.Entities;
using GoodBank.Domain.ValueObjects;

namespace GoodBank.Infrastructure.Persistence.InMemory;

internal sealed class InMemoryAccountRepository : IAccountRepository
{
    private readonly ConcurrentDictionary<AccountNumber, Account> _accounts = new();

    public Task<Account?> GetByNumberAsync(AccountNumber number)
    {
        _accounts.TryGetValue(number, out var account);
        return Task.FromResult(account);
    }

    public Task AddAsync(Account account)
    {
        if (!_accounts.TryAdd(account.Number, account))
            throw new InvalidOperationException($"Ya existe una cuenta con el número {account.Number}.");

        return Task.CompletedTask;
    }

    public Task UpdateAsync(Account account)
    {
        _accounts[account.Number] = account;
        return Task.CompletedTask;
    }
}