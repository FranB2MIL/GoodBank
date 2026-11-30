using GoodBank.Application.Abstractions.Gateways;
using GoodBank.Application.Abstractions.Persistence;
using GoodBank.Application.Exceptions;
using GoodBank.Domain.Entities;

namespace GoodBank.Application.Transfers;

public sealed class ExternalTransferSettlement
{
    private readonly IAccountRepository _accounts;

    public ExternalTransferSettlement(IAccountRepository accounts)
    {
        _accounts = accounts;
    }

    public async Task ApplyAsync(Transfer transfer, ExternalTransferResult result)
    {
        switch (result.Outcome)
        {
            case ExternalTransferOutcome.Accepted:
                transfer.Complete();
                break;

            case ExternalTransferOutcome.Rejected:
                var source = await _accounts.GetByNumberAsync(transfer.Source)
                    ?? throw new AccountNotFoundException(transfer.Source);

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