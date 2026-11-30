using System.Collections.Concurrent;
using GoodBank.Infrastructure.Banks.BadBank.Contracts;

namespace GoodBank.Infrastructure.Banks.BadBank;

internal sealed class FakeBadBankClient : IBadBankClient
{
    private readonly ConcurrentDictionary<string, BadBankWireResponse> _wires = new();

    public Task<BadBankWireResponse> SendWireAsync(BadBankWireRequest request)
    {
        if (request.Beneficiary.EndsWith("9999"))
            return Task.FromResult(Register(request, new BadBankWireResponse(false, "BENEFICIARY_NOT_FOUND")));

        if (request.Beneficiary.EndsWith("6666"))
            return Task.FromResult(Register(request, new BadBankWireResponse(false, "BENEFICIARY_BLOCKED")));

        if (request.Beneficiary.EndsWith("0408"))
        {
            Register(request, new BadBankWireResponse(true));
            throw new TimeoutException("BadBank no respondió a tiempo.");
        }

        return Task.FromResult(Register(request, new BadBankWireResponse(true)));
    }

    public Task<BadBankWireResponse?> GetWireAsync(string operationRef)
    {
        _wires.TryGetValue(operationRef, out var response);
        return Task.FromResult(response);
    }

    private BadBankWireResponse Register(BadBankWireRequest request, BadBankWireResponse response)
    {
        _wires[request.OperationRef] = response;
        return response;
    }
}