namespace GoodBank.Application.Accounts.GetAccount;

public sealed record AccountResult(string Number, string HolderName, decimal Balance);