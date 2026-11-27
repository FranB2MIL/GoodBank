using GoodBank.Domain.Exceptions;
using GoodBank.Domain.ValueObjects;

namespace GoodBank.Domain.Entities;

public sealed class Account
{
    public AccountNumber Number { get; }
    public string HolderName { get; }
    public Money Balance { get; private set; }

    private Account(AccountNumber number, string holderName)
    {
        Number = number;
        HolderName = holderName;
        Balance = Money.Zero;
    }

    public static Account Open(AccountNumber number, string holderName)
    {
        if (!number.BelongsToGoodBank)
            throw new InvalidAccountOperationException(
                $"Solo se pueden abrir cuentas de GoodBank. Número recibido: {number}.");

        if (string.IsNullOrWhiteSpace(holderName))
            throw new InvalidAccountOperationException("El titular de la cuenta no puede estar vacío.");

        return new Account(number, holderName.Trim());
    }

    public void Credit(Money amount)
    {
        EnsureNotZero(amount, "acreditar");
        Balance = Balance.Add(amount);
    }

    public void Debit(Money amount)
    {
        EnsureNotZero(amount, "debitar");

        if (amount.IsGreaterThan(Balance))
            throw new InsufficientFundsException(Number, Balance, amount);

        Balance = Balance.Subtract(amount);
    }

    private static void EnsureNotZero(Money amount, string operation)
    {
        if (amount.IsZero)
            throw new InvalidAccountOperationException($"No se puede {operation} un monto de cero.");
    }

    public override bool Equals(object? obj) => obj is Account other && Number == other.Number;

    public override int GetHashCode() => Number.GetHashCode();
}