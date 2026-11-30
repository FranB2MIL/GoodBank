using System.Collections.Concurrent;
using GoodBank.Infrastructure.Banks.WorstBank.Contracts;

namespace GoodBank.Infrastructure.Banks.WorstBank;

internal sealed class FakeWorstBankClient : IWorstBankClient
{
    private readonly ConcurrentDictionary<string, Operacion> _operaciones = new();
    private int _secuencia;

    public Task<WorstBankTicketResponse> CrearTransferenciaAsync(WorstBankTransferenciaRequest request)
    {
        var ticket = $"WB-{Interlocked.Increment(ref _secuencia):D6}";
        _operaciones[ticket] = new Operacion(request.CuentaDestino);

        return Task.FromResult(new WorstBankTicketResponse(ticket, "RECIBIDA"));
    }

    public Task<WorstBankTicketResponse?> ConsultarTicketAsync(string ticket)
    {
        if (!_operaciones.TryGetValue(ticket, out var operacion))
            return Task.FromResult<WorstBankTicketResponse?>(null);

        WorstBankTicketResponse respuesta = operacion.RegistrarConsulta() == 1
            ? new(ticket, "EN_PROCESO")
            : Resultado(ticket, operacion.CuentaDestino);

        return Task.FromResult<WorstBankTicketResponse?>(respuesta);
    }

    private static WorstBankTicketResponse Resultado(string ticket, string cuentaDestino) => cuentaDestino switch
    {
        _ when cuentaDestino.EndsWith("9999") => new(ticket, "RECHAZADA", "CUENTA_INEXISTENTE"),
        _ when cuentaDestino.EndsWith("6666") => new(ticket, "RECHAZADA", "CUENTA_BLOQUEADA"),
        _ => new(ticket, "LIQUIDADA")
    };

    private sealed class Operacion
    {
        private int _consultas;

        public Operacion(string cuentaDestino)
        {
            CuentaDestino = cuentaDestino;
        }

        public string CuentaDestino { get; }

        public int RegistrarConsulta() => Interlocked.Increment(ref _consultas);
    }
}