using GoodBank.Infrastructure.Banks.BadBank.Contracts;

namespace GoodBank.Infrastructure.Banks.BadBank;

internal interface IBadBankClient
{
    Task<BadBankWireResponse> SendWireAsync(BadBankWireRequest request);
    Task<BadBankWireResponse?> GetWireAsync(string operationRef);
}