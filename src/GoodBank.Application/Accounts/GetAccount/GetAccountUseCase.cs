using GoodBank.Application.Abstractions.Persistence;
using GoodBank.Application.Exceptions;
using GoodBank.Domain.ValueObjects;

namespace GoodBank.Application.Accounts.GetAccount;

public sealed class GetAccountUseCase
{
    private readonly IAccountRepository _accounts;

    public GetAccountUseCase(IAccountRepository accounts)
    {
        _accounts = accounts;
    }

    public async Task<AccountResult> ExecuteAsync(string accountNumber)
    {
        var number = AccountNumber.From(accountNumber);

        var account = await _accounts.GetByNumberAsync(number)
            ?? throw new AccountNotFoundException(number);

        return new AccountResult(account.Number.Value, account.HolderName, account.Balance.Amount);
    }
}