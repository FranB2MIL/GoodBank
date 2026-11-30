namespace GoodBank.Application.Transfers.ReceiveExternalTransfer;

public sealed record ReceiveExternalTransferCommand(
    Guid TransferId,
    string SourceAccount,
    string DestinationAccount,
    decimal Amount);