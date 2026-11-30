using GoodBank.Infrastructure.Banks.WorstBank.Contracts;

namespace GoodBank.Infrastructure.Banks.WorstBank;

internal interface IWorstBankClient
{
    Task<WorstBankTicketResponse> CrearTransferenciaAsync(WorstBankTransferenciaRequest request);
    Task<WorstBankTicketResponse?> ConsultarTicketAsync(string ticket);
}