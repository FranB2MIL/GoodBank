using GoodBank.Application.Exceptions;
using GoodBank.Domain.ValueObjects;

namespace GoodBank.Application.Abstractions.Gateways;

internal sealed class BankGatewayRegistry : IBankGatewayRegistry
{
    private readonly Dictionary<string, IBankGateway> _gateways;

    public BankGatewayRegistry(IEnumerable<IBankGateway> gateways)
    {
        _gateways = gateways.ToDictionary(g => g.BankCode);
    }

    public IBankGateway Resolve(AccountNumber account)
    {
        if (account.BelongsToGoodBank)
            throw new InvalidOperationException(
                "Las cuentas de GoodBank no se resuelven por gateway: son transferencias internas.");

        if (!_gateways.TryGetValue(account.BankCode, out var gateway))
            throw new UnknownBankException(account.BankCode);

        return gateway;
    }
}