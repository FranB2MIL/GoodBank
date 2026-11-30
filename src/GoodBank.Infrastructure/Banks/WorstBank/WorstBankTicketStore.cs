using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;

namespace GoodBank.Infrastructure.Banks.WorstBank;

internal sealed class WorstBankTicketStore
{
    private readonly ConcurrentDictionary<Guid, string> _tickets = new();

    public void Save(Guid transferId, string ticket) => _tickets[transferId] = ticket;

    public bool TryGet(Guid transferId, [NotNullWhen(true)] out string? ticket) =>
        _tickets.TryGetValue(transferId, out ticket);
}