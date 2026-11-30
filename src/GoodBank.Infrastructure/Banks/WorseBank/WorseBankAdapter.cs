using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using GoodBank.Application.Abstractions.Gateways;
using GoodBank.Domain.Entities;

namespace GoodBank.Infrastructure.Banks.WorseBank;

internal sealed class WorseBankAdapter : IBankGateway
{
    public const string Code = "003";

    private static readonly CultureInfo Argentina = CultureInfo.GetCultureInfo("es-AR");

    private readonly IWorseBankClient _client;

    public WorseBankAdapter(IWorseBankClient client)
    {
        _client = client;
    }

    public string BankCode => Code;

    public async Task<ExternalTransferResult> SendAsync(Transfer transfer)
    {
        try
        {
            var responseXml = await _client.PostTransferenciaAsync(BuildRequest(transfer));
            return Translate(responseXml);
        }
        catch (Exception ex) when (IsUnknownOutcome(ex))
        {
            return ExternalTransferResult.Pending($"No se pudo confirmar con WorseBank: {ex.Message}");
        }
    }

    public async Task<ExternalTransferResult> GetStatusAsync(Guid transferId)
    {
        try
        {
            var responseXml = await _client.ConsultarAsync(transferId.ToString());
            return Translate(responseXml);
        }
        catch (Exception ex) when (IsUnknownOutcome(ex))
        {
            return ExternalTransferResult.Pending($"No se pudo confirmar con WorseBank: {ex.Message}");
        }
    }

    private static string BuildRequest(Transfer transfer) =>
        new XElement("Transferencia",
            new XElement("IdOperacion", transfer.Id.ToString()),
            new XElement("CuentaDebito", transfer.Source.Value),
            new XElement("CuentaCredito", transfer.Destination.Value),
            new XElement("Importe", transfer.Amount.Amount.ToString("0.00", Argentina)),
            new XElement("Fecha", transfer.CreatedAt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture))
        ).ToString();

    private static ExternalTransferResult Translate(string responseXml)
    {
        var respuesta = XElement.Parse(responseXml);
        var codigo = respuesta.Element("Codigo")?.Value;
        var descripcion = respuesta.Element("Descripcion")?.Value;

        return codigo switch
        {
            "00" => ExternalTransferResult.Accepted(),
            "14" => ExternalTransferResult.Rejected("La cuenta destino no existe en WorseBank."),
            "62" => ExternalTransferResult.Rejected("La cuenta destino está restringida en WorseBank."),
            "25" => ExternalTransferResult.Rejected("WorseBank no registra la transferencia."),
            "96" => ExternalTransferResult.Pending("WorseBank tuvo un error interno y no confirmó el resultado."),
            _ => ExternalTransferResult.Pending($"WorseBank respondió un código desconocido: {codigo} ({descripcion}).")
        };
    }

    private static bool IsUnknownOutcome(Exception ex) =>
        ex is TimeoutException or HttpRequestException or TaskCanceledException or XmlException;
}