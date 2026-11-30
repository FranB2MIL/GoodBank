namespace GoodBank.Application.Exceptions;

public sealed class TransferNotFoundException : NotFoundException
{
    public TransferNotFoundException(Guid id)
        : base($"No existe la transferencia {id}.") { }
}