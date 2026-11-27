using GoodBank.Application.Abstractions.Persistence;
using GoodBank.Application.Exceptions;
using GoodBank.Domain.Entities;

namespace GoodBank.Application.Transfers.Strategies;

public sealed class InternalTransferStrategy : ITransferStrategy
{
    private readonly IAccountRepository _accounts;

    public InternalTransferStrategy(IAccountRepository accounts)
    {
        _accounts = accounts;
    }

    public bool CanHandle(Transfer transfer) => transfer.IsInternal;

    public async Task ExecuteAsync(Transfer transfer)
    {
        var source = await _accounts.GetByNumberAsync(transfer.Source)
            ?? throw new AccountNotFoundException(transfer.Source);

        var destination = await _accounts.GetByNumberAsync(transfer.Destination)
            ?? throw new AccountNotFoundException(transfer.Destination);

        source.Debit(transfer.Amount);
        destination.Credit(transfer.Amount);
        transfer.Complete();

        await _accounts.UpdateAsync(source);
        await _accounts.UpdateAsync(destination);
    }
}