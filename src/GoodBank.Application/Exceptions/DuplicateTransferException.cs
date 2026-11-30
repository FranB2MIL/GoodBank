namespace GoodBank.Application.Exceptions;

public sealed class DuplicateTransferException : ConflictException
{
    public DuplicateTransferException(Guid id)
        : base($"Ya existe una transferencia con el id {id} y con datos distintos.") { }
}