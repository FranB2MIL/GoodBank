using GoodBank.Application.Abstractions.Persistence;
using GoodBank.Application.Exceptions;
using GoodBank.Application.Transfers.Strategies;
using GoodBank.Domain.Entities;
using GoodBank.Domain.Exceptions;
using GoodBank.Domain.ValueObjects;

namespace GoodBank.Application.Transfers.TransferMoney;

public sealed class TransferMoneyUseCase
{
    private readonly ITransferRepository _transfers;
    private readonly IEnumerable<ITransferStrategy> _strategies;

    public TransferMoneyUseCase(ITransferRepository transfers, IEnumerable<ITransferStrategy> strategies)
    {
        _transfers = transfers;
        _strategies = strategies;
    }

    public async Task<TransferMoneyResult> ExecuteAsync(TransferMoneyCommand command)
    {
        var transfer = Transfer.Initiate(
            AccountNumber.From(command.SourceAccount),
            AccountNumber.From(command.DestinationAccount),
            Money.From(command.Amount));

        var strategy = _strategies.SingleOrDefault(s => s.CanHandle(transfer))
            ?? throw new InvalidOperationException(
                $"No hay ninguna estrategia que maneje la transferencia {transfer.Id}.");

        await _transfers.AddAsync(transfer);

        try
        {
            await strategy.ExecuteAsync(transfer);
        }
        catch (Exception ex) when (ex is DomainException or UseCaseException)
        {
            transfer.Fail(ex.Message);
            await _transfers.UpdateAsync(transfer);
            throw;
        }

        await _transfers.UpdateAsync(transfer);

        return new TransferMoneyResult(transfer.Id, transfer.Status, transfer.FailureReason);
    }
}