using System.Collections.Concurrent;
using System.Xml.Linq;

namespace GoodBank.Infrastructure.Banks.WorseBank;

internal sealed class FakeWorseBankClient : IWorseBankClient
{
    private readonly ConcurrentDictionary<string, string> _operaciones = new();

    public Task<string> PostTransferenciaAsync(string requestXml)
    {
        var request = XElement.Parse(requestXml);
        var idOperacion = request.Element("IdOperacion")!.Value;
        var cuentaCredito = request.Element("CuentaCredito")!.Value;

        var respuesta = cuentaCredito switch
        {
            _ when cuentaCredito.EndsWith("9999") => Respuesta("14", "Cuenta inexistente"),
            _ when cuentaCredito.EndsWith("6666") => Respuesta("62", "Cuenta restringida"),
            _ => Respuesta("00", "Aprobada")
        };

        _operaciones[idOperacion] = respuesta;

        if (cuentaCredito.EndsWith("0408"))
            return Task.FromResult(Respuesta("96", "Error del sistema"));

        return Task.FromResult(respuesta);
    }

    public Task<string> ConsultarAsync(string idOperacion)
    {
        return Task.FromResult(
            _operaciones.TryGetValue(idOperacion, out var respuesta)
                ? respuesta
                : Respuesta("25", "Operación no encontrada"));
    }

    private static string Respuesta(string codigo, string descripcion) =>
        new XElement("Respuesta",
            new XElement("Codigo", codigo),
            new XElement("Descripcion", descripcion)).ToString();
}