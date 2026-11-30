using GoodBank.Application.Abstractions.Persistence;
using GoodBank.Application.Exceptions;
using GoodBank.Domain.Entities;
using GoodBank.Domain.Exceptions;
using GoodBank.Domain.ValueObjects;

namespace GoodBank.Application.Transfers.ReceiveExternalTransfer;

public sealed class ReceiveExternalTransferUseCase
{
    private readonly IAccountRepository _accounts;
    private readonly ITransferRepository _transfers;

    public ReceiveExternalTransferUseCase(IAccountRepository accounts, ITransferRepository transfers)
    {
        _accounts = accounts;
        _transfers = transfers;
    }

    public async Task<TransferResult> ExecuteAsync(ReceiveExternalTransferCommand command)
    {
        var transfer = Transfer.Receive(
            command.TransferId,
            AccountNumber.From(command.SourceAccount),
            AccountNumber.From(command.DestinationAccount),
            Money.From(command.Amount));

        var existing = await _transfers.GetByIdAsync(transfer.Id);
        if (existing is not null)
        {
            return IsSameTransfer(existing, transfer)
                ? TransferResult.From(existing)
                : throw new DuplicateTransferException(transfer.Id);
        }

        await _transfers.AddAsync(transfer);

        try
        {
            var destination = await _accounts.GetByNumberAsync(transfer.Destination)
                ?? throw new AccountNotFoundException(transfer.Destination);

            destination.Credit(transfer.Amount);
            transfer.Complete();
            await _accounts.UpdateAsync(destination);
        }
        catch (Exception ex) when (ex is DomainException or UseCaseException)
        {
            transfer.Fail(ex.Message);
            await _transfers.UpdateAsync(transfer);
            throw;
        }

        await _transfers.UpdateAsync(transfer);

        return TransferResult.From(transfer);
    }

    private static bool IsSameTransfer(Transfer existing, Transfer incoming) =>
        existing.Source == incoming.Source
        && existing.Destination == incoming.Destination
        && existing.Amount == incoming.Amount;
}