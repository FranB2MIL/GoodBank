using GoodBank.Domain.ValueObjects;

namespace GoodBank.Domain.Exceptions;

public sealed class InsufficientFundsException : DomainException
{
    public InsufficientFundsException(AccountNumber account, Money balance, Money requested)
        : base($"La cuenta {account} no tiene fondos suficientes. Saldo: {balance}, solicitado: {requested}.") { }
}