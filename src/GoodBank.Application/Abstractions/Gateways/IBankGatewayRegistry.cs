using GoodBank.Domain.ValueObjects;

namespace GoodBank.Application.Abstractions.Gateways;

public interface IBankGatewayRegistry
{
    IBankGateway Resolve(AccountNumber account);
}