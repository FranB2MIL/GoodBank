using GoodBank.Domain.Entities;

namespace GoodBank.Application.Transfers.TransferMoney;

public sealed record TransferMoneyResult(Guid TransferId, TransferStatus Status, string? FailureReason);