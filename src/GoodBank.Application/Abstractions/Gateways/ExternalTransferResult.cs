namespace GoodBank.Application.Abstractions.Gateways;

public enum ExternalTransferOutcome
{
    Accepted,
    Rejected,
    Pending
}

public sealed record ExternalTransferResult(ExternalTransferOutcome Outcome, string? Reason = null)
{
    public static ExternalTransferResult Accepted() => new(ExternalTransferOutcome.Accepted);
    public static ExternalTransferResult Rejected(string reason) => new(ExternalTransferOutcome.Rejected, reason);
    public static ExternalTransferResult Pending(string? reason = null) => new(ExternalTransferOutcome.Pending, reason);
}