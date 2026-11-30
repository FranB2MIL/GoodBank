namespace GoodBank.Application.Exceptions;

public abstract class NotFoundException : UseCaseException
{
    protected NotFoundException(string message) : base(message) { }
}