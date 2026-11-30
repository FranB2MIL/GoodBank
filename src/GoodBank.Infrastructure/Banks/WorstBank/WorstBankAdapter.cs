using GoodBank.Application.Abstractions.Gateways;
using GoodBank.Domain.Entities;
using GoodBank.Infrastructure.Banks.WorstBank.Contracts;

namespace GoodBank.Infrastructure.Banks.WorstBank;

internal sealed class WorstBankAdapter : IBankGateway
{
    public const string Code = "004";

    private readonly IWorstBankClient _client;
    private readonly WorstBankTicketStore _tickets;

    public WorstBankAdapter(IWorstBankClient client, WorstBankTicketStore tickets)
    {
        _client = client;
        _tickets = tickets;
    }

    public string BankCode => Code;

    public async Task<ExternalTransferResult> SendAsync(Transfer transfer)
    {
        var request = new WorstBankTransferenciaRequest(
            ReferenciaCliente: transfer.Id.ToString(),
            CuentaOrigen: transfer.Source.Value,
            CuentaDestino: transfer.Destination.Value,
            Monto: new WorstBankMonto(transfer.Amount.Amount, "ARS"));

        try
        {
            var response = await _client.CrearTransferenciaAsync(request);
            _tickets.Save(transfer.Id, response.Ticket);
            return Translate(response);
        }
        catch (Exception ex) when (IsCommunicationError(ex))
        {
            return ExternalTransferResult.Pending($"WorstBank no respondió: {ex.Message}");
        }
    }

    public async Task<ExternalTransferResult> GetStatusAsync(Guid transferId)
    {
        if (!_tickets.TryGet(transferId, out var ticket))
            return ExternalTransferResult.Pending(
                "No hay ticket de WorstBank para esta transferencia, así que no se puede consultar.");

        try
        {
            var response = await _client.ConsultarTicketAsync(ticket);

            return response is null
                ? ExternalTransferResult.Rejected($"WorstBank no reconoce el ticket {ticket}.")
                : Translate(response);
        }
        catch (Exception ex) when (IsCommunicationError(ex))
        {
            return ExternalTransferResult.Pending($"WorstBank no respondió: {ex.Message}");
        }
    }

    private static ExternalTransferResult Translate(WorstBankTicketResponse response) => response.Estado switch
    {
        "LIQUIDADA" => ExternalTransferResult.Accepted(),
        "RECHAZADA" => ExternalTransferResult.Rejected(TranslateMotivo(response.Motivo)),
        "RECIBIDA" or "EN_PROCESO" => ExternalTransferResult.Pending(
            $"WorstBank está procesando la transferencia (ticket {response.Ticket}, estado {response.Estado})."),
        _ => ExternalTransferResult.Pending(
            $"WorstBank respondió un estado desconocido: {response.Estado} (ticket {response.Ticket}).")
    };

    private static string TranslateMotivo(string? motivo) => motivo switch
    {
        "CUENTA_INEXISTENTE" => "La cuenta destino no existe en WorstBank.",
        "CUENTA_BLOQUEADA" => "La cuenta destino está bloqueada en WorstBank.",
        _ => $"WorstBank rechazó la transferencia (motivo: {motivo ?? "no informado"})."
    };

    private static bool IsCommunicationError(Exception ex) =>
        ex is TimeoutException or HttpRequestException or TaskCanceledException;
}