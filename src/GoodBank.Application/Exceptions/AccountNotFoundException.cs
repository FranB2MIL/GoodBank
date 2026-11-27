using GoodBank.Domain.ValueObjects;

namespace GoodBank.Application.Exceptions;

public sealed class AccountNotFoundException : UseCaseException
{
    public AccountNotFoundException(AccountNumber number)
        : base($"No existe la cuenta {number}.") { }
}