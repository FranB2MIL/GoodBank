namespace GoodBank.Domain.Exceptions;

public sealed class InvalidAccountNumberException : DomainException
{
    public InvalidAccountNumberException(string message) : base(message) { }
}