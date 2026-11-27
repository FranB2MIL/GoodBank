using GoodBank.Domain.Exceptions;

namespace GoodBank.Domain.ValueObjects;
public sealed record Money
{
    public static readonly Money Zero = new(0m);
    public decimal Amount { get; }

    private Money(decimal amount)
    {
        Amount = amount;
    }

    public static Money From(decimal amount)
    {
        if (amount < 0)
        {
            throw new InvalidMoneyException("Amount cannot be negative.");
        }
        if (decimal.Round(amount, 2) != amount)
        {
            throw new InvalidMoneyException("Amount cannot have more than two decimal places.");
        }

        return new Money(amount);
    }

    public Money Add(Money other)
    {
        return new Money(Amount + other.Amount);
    }

    public Money Subtract(Money other)
    {
        var result = Amount - other.Amount;
        if (result < 0)
        {
            throw new InvalidMoneyException("Resulting amount cannot be negative.");
        }
        return new Money(result);
    }
    public bool IsZero => Amount == 0m;

    public bool IsGreaterThan(Money other) => Amount > other.Amount;

    public bool IsGreaterThanOrEqualTo(Money other) => Amount >= other.Amount;

    public override string ToString() => $"${Amount:N2}";
}