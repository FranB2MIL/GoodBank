namespace GoodBank.Infrastructure.Banks.WorstBank.Contracts;

internal sealed record WorstBankTransferenciaRequest(
    string ReferenciaCliente,
    string CuentaOrigen,
    string CuentaDestino,
    WorstBankMonto Monto);