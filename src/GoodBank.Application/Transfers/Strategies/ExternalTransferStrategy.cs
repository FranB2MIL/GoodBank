using GoodBank.Application.Abstractions.Gateways;
using GoodBank.Application.Abstractions.Persistence;
using GoodBank.Application.Exceptions;
using GoodBank.Domain.Entities;

namespace GoodBank.Application.Transfers.Strategies;

public sealed class ExternalTransferStrategy : ITransferStrategy
{
    private readonly IAccountRepository _accounts;
    private readonly IBankGatewayRegistry _gateways;

    public ExternalTransferStrategy(IAccountRepository accounts, IBankGatewayRegistry gateways)
    {
        _accounts = accounts;
        _gateways = gateways;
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

        switch (result.Outcome)
        {
            case ExternalTransferOutcome.Accepted:
                transfer.Complete();
                break;

            case ExternalTransferOutcome.Rejected:
                transfer.Fail(result.Reason ?? "Rechazada por el banco destino.");
                source.Credit(transfer.Amount);
                transfer.Reverse();
                await _accounts.UpdateAsync(source);
                break;

            case ExternalTransferOutcome.Pending:
                break;
        }
    }
}