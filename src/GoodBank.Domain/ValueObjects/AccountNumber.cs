using GoodBank.Domain.Exceptions;

namespace GoodBank.Domain.ValueObjects;

public sealed record AccountNumber
{
    public const int Length = 10;
    public const int BankCodeLength = 3;
    public const string GoodBankCode = "001";

    public string Value { get; }

    private AccountNumber(string value)
    {
        Value = value;
    }

    public static AccountNumber From(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidAccountNumberException("El número de cuenta no puede estar vacío.");

        var normalized = value.Trim();

        if (normalized.Length != Length || !normalized.All(char.IsDigit))
            throw new InvalidAccountNumberException(
                $"El número de cuenta debe tener exactamente {Length} dígitos: '{value}'.");

        return new AccountNumber(normalized);
    }

    public string BankCode => Value[..BankCodeLength];

    public bool BelongsToGoodBank => BankCode == GoodBankCode;

    public override string ToString() => Value;
}