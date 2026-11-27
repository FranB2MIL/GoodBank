using System.Collections.Concurrent;
using GoodBank.Application.Abstractions.Persistence;
using GoodBank.Domain.Entities;

namespace GoodBank.Infrastructure.Persistence.InMemory;

internal sealed class InMemoryTransferRepository : ITransferRepository
{
    private readonly ConcurrentDictionary<Guid, Transfer> _transfers = new();

    public Task<Transfer?> GetByIdAsync(Guid id)
    {
        _transfers.TryGetValue(id, out var transfer);
        return Task.FromResult(transfer);
    }

    public Task AddAsync(Transfer transfer)
    {
        if (!_transfers.TryAdd(transfer.Id, transfer))
            throw new InvalidOperationException($"Ya existe una transferencia con el id {transfer.Id}.");

        return Task.CompletedTask;
    }

    public Task UpdateAsync(Transfer transfer)
    {
        _transfers[transfer.Id] = transfer;
        return Task.CompletedTask;
    }
}