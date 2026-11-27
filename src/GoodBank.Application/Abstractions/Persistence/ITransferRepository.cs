using GoodBank.Domain.Entities;

namespace GoodBank.Application.Abstractions.Persistence;

public interface ITransferRepository
{
    Task<Transfer?> GetByIdAsync(Guid id);
    Task AddAsync(Transfer transfer);
    Task UpdateAsync(Transfer transfer);
}