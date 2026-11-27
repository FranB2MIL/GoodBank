namespace GoodBank.Application.Exceptions;

public sealed class UnknownBankException : UseCaseException
{
    public UnknownBankException(string bankCode)
        : base($"No hay ningún banco registrado con el código '{bankCode}'.") { }
}