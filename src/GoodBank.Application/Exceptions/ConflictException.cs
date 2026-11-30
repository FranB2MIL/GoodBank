namespace GoodBank.Application.Exceptions;

public abstract class ConflictException : UseCaseException
{
    protected ConflictException(string message) : base(message) { }
}