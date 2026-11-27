using GoodBank.Domain.Entities;
using GoodBank.Domain.ValueObjects;

namespace GoodBank.Application.Abstractions.Persistence;

public interface IAccountRepository
{
    Task<Account?> GetByNumberAsync(AccountNumber number);
    Task AddAsync(Account account);
    Task UpdateAsync(Account account);
}