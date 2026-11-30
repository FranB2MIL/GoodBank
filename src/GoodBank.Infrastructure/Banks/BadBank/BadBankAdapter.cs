using GoodBank.Application.Abstractions.Gateways;
using GoodBank.Domain.Entities;
using GoodBank.Domain.ValueObjects;
using GoodBank.Infrastructure.Banks.BadBank.Contracts;

namespace GoodBank.Infrastructure.Banks.BadBank;

internal sealed class BadBankAdapter : IBankGateway
{
    public const string Code = "002";

    private readonly IBadBankClient _client;

    public BadBankAdapter(IBadBankClient client)
    {
        _client = client;
    }

    public string BankCode => Code;

    public async Task<ExternalTransferResult> SendAsync(Transfer transfer)
    {
        var request = new BadBankWireRequest(
            OperationRef: ToOperationRef(transfer.Id),
            Origin: transfer.Source.Value,
            Beneficiary: transfer.Destination.Value,
            Cents: ToCents(transfer.Amount));

        try
        {
            var response = await _client.SendWireAsync(request);
            return Translate(response);
        }
        catch (Exception ex) when (IsCommunicationError(ex))
        {
            return ExternalTransferResult.Pending($"BadBank no respondió: {ex.Message}");
        }
    }

    public async Task<ExternalTransferResult> GetStatusAsync(Guid transferId)
    {
        try
        {
            var response = await _client.GetWireAsync(ToOperationRef(transferId));

            return response is null
                ? ExternalTransferResult.Rejected("BadBank no registra la transferencia.")
                : Translate(response);
        }
        catch (Exception ex) when (IsCommunicationError(ex))
        {
            return ExternalTransferResult.Pending($"BadBank no respondió: {ex.Message}");
        }
    }

    private static string ToOperationRef(Guid id) => id.ToString("N");

    private static long ToCents(Money amount) => (long)(amount.Amount * 100);

    private static ExternalTransferResult Translate(BadBankWireResponse response) =>
        response.Ok
            ? ExternalTransferResult.Accepted()
            : ExternalTransferResult.Rejected(TranslateError(response.ErrorCode));

    private static string TranslateError(string? errorCode) => errorCode switch
    {
        "BENEFICIARY_NOT_FOUND" => "La cuenta destino no existe en BadBank.",
        "BENEFICIARY_BLOCKED" => "La cuenta destino está bloqueada en BadBank.",
        _ => $"BadBank rechazó la transferencia (código: {errorCode ?? "desconocido"})."
    };

    private static bool IsCommunicationError(Exception ex) =>
        ex is TimeoutException or HttpRequestException or TaskCanceledException;
}