using GoodBank.Domain.Entities;

namespace GoodBank.Application.Transfers;

public sealed record TransferResult(Guid TransferId, TransferStatus Status, string? FailureReason)
{
    public static TransferResult From(Transfer transfer) =>
        new(transfer.Id, transfer.Status, transfer.FailureReason);
}