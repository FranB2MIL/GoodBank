namespace GoodBank.Infrastructure.Banks.BadBank.Contracts;

internal sealed record BadBankWireResponse(bool Ok, string? ErrorCode = null);