using GoodBank.Domain.Entities;

namespace GoodBank.Application.Transfers.Strategies;

public interface ITransferStrategy
{
    bool CanHandle(Transfer transfer);
    Task ExecuteAsync(Transfer transfer);
}