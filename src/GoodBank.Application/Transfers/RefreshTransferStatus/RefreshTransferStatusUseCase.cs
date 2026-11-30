using GoodBank.Application.Abstractions.Gateways;
using GoodBank.Application.Abstractions.Persistence;
using GoodBank.Application.Exceptions;
using GoodBank.Domain.Entities;

namespace GoodBank.Application.Transfers.RefreshTransferStatus;

public sealed class RefreshTransferStatusUseCase
{
    private readonly ITransferRepository _transfers;
    private readonly IBankGatewayRegistry _gateways;
    private readonly ExternalTransferSettlement _settlement;

    public RefreshTransferStatusUseCase(
        ITransferRepository transfers,
        IBankGatewayRegistry gateways,
        ExternalTransferSettlement settlement)
    {
        _transfers = transfers;
        _gateways = gateways;
        _settlement = settlement;
    }

    public async Task<TransferResult> ExecuteAsync(Guid transferId)
    {
        var transfer = await _transfers.GetByIdAsync(transferId)
            ?? throw new TransferNotFoundException(transferId);

        if (transfer.Status != TransferStatus.Pending)
            return TransferResult.From(transfer);

        var gateway = _gateways.Resolve(transfer.Destination);
        var result = await gateway.GetStatusAsync(transfer.Id);

        await _settlement.ApplyAsync(transfer, result);
        await _transfers.UpdateAsync(transfer);

        return TransferResult.From(transfer);
    }
}