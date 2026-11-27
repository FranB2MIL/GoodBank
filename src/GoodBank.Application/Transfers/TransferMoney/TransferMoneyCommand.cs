namespace GoodBank.Application.Transfers.TransferMoney;

public sealed record TransferMoneyCommand(string SourceAccount, string DestinationAccount, decimal Amount);