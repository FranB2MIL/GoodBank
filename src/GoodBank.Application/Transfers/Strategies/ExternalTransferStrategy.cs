using GoodBank.Application.Abstractions.Gateways;
using GoodBank.Application.Abstractions.Persistence;
using GoodBank.Application.Exceptions;
using GoodBank.Application.Transfers;
using GoodBank.Application.Transfers.Strategies;
using GoodBank.Domain.Entities;

public sealed class ExternalTransferStrategy : ITransferStrategy
{
    private readonly IAccountRepository _accounts;
    private readonly IBankGatewayRegistry _gateways;
    private readonly ExternalTransferSettlement _settlement;

    public ExternalTransferStrategy(
        IAccountRepository accounts,
        IBankGatewayRegistry gateways,
        ExternalTransferSettlement settlement)
    {
        _accounts = accounts;
        _gateways = gateways;
        _settlement = settlement;
    }

    public bool CanHandle(Transfer transfer) => !transfer.IsInternal;

    public async Task ExecuteAsync(Transfer transfer)
    {
        var gateway = _gateways.Resolve(transfer.Destination);

        var source = await _accounts.GetByNumberAsync(transfer.Source)
            ?? throw new AccountNotFoundException(transfer.Source);

        source.Debit(transfer.Amount);
        await _accounts.UpdateAsync(source);

        var result = await gateway.SendAsync(transfer);
        await _settlement.ApplyAsync(transfer, result);
    }
}