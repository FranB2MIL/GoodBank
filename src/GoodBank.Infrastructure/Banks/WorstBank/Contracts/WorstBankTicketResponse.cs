namespace GoodBank.Infrastructure.Banks.WorstBank.Contracts;

internal sealed record WorstBankTicketResponse(string Ticket, string Estado, string? Motivo = null);