using GoodBank.Domain.Exceptions;
using GoodBank.Domain.ValueObjects;

namespace GoodBank.Domain.Entities;

public sealed class Transfer
{
    public Guid Id { get; }
    public AccountNumber Source { get; }
    public AccountNumber Destination { get; }
    public Money Amount { get; }
    public DateTime CreatedAt { get; }
    public TransferStatus Status { get; private set; }
    public string? FailureReason { get; private set; }

    public bool IsInternal => Source.BelongsToGoodBank && Destination.BelongsToGoodBank;

    private Transfer(Guid id, AccountNumber source, AccountNumber destination, Money amount)
    {
        Id = id;
        Source = source;
        Destination = destination;
        Amount = amount;
        CreatedAt = DateTime.UtcNow;
        Status = TransferStatus.Pending;
    }

    public static Transfer Initiate(AccountNumber source, AccountNumber destination, Money amount)
    {
        if (!source.BelongsToGoodBank)
            throw new InvalidTransferException(
                $"Solo se pueden iniciar transferencias desde cuentas de GoodBank. Origen: {source}.");

        EnsureValid(source, destination, amount);
        return new Transfer(Guid.NewGuid(), source, destination, amount);
    }

    public static Transfer Receive(Guid externalId, AccountNumber source, AccountNumber destination, Money amount)
    {
        if (externalId == Guid.Empty)
            throw new InvalidTransferException("Una transferencia entrante debe tener un identificador.");

        if (source.BelongsToGoodBank)
            throw new InvalidTransferException(
                $"Una transferencia entrante no puede tener origen en GoodBank. Origen: {source}.");

        if (!destination.BelongsToGoodBank)
            throw new InvalidTransferException(
                $"Una transferencia entrante debe tener destino en GoodBank. Destino: {destination}.");

        EnsureValid(source, destination, amount);
        return new Transfer(externalId, source, destination, amount);
    }

    public void Complete()
    {
        EnsureStatus(TransferStatus.Pending, "completar");
        Status = TransferStatus.Completed;
    }

    public void Fail(string reason)
    {
        EnsureStatus(TransferStatus.Pending, "marcar como fallida");

        if (string.IsNullOrWhiteSpace(reason))
            throw new InvalidTransferException("Una transferencia fallida debe indicar el motivo.");

        Status = TransferStatus.Failed;
        FailureReason = reason;
    }

    public void Reverse()
    {
        EnsureStatus(TransferStatus.Failed, "revertir");
        Status = TransferStatus.Reversed;
    }

    private static void EnsureValid(AccountNumber source, AccountNumber destination, Money amount)
    {
        if (source == destination)
            throw new InvalidTransferException("El origen y el destino no pueden ser la misma cuenta.");

        if (amount.IsZero)
            throw new InvalidTransferException("No se puede transferir un monto de cero.");
    }

    private void EnsureStatus(TransferStatus expected, string action)
    {
        if (Status != expected)
            throw new InvalidTransferException(
                $"No se puede {action} la transferencia {Id}: está en estado {Status} y se esperaba {expected}.");
    }

    public override bool Equals(object? obj) => obj is Transfer other && Id == other.Id;

    public override int GetHashCode() => Id.GetHashCode();
}