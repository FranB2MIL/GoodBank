namespace GoodBank.Infrastructure.Banks.BadBank.Contracts;

internal sealed record BadBankWireRequest(string OperationRef, string Origin, string Beneficiary, long Cents);