using GoodBank.Domain.Entities;

namespace GoodBank.Application.Abstractions.Gateways;

public interface IBankGateway
{
    string BankCode { get; }
    Task<ExternalTransferResult> SendAsync(Transfer transfer);
    Task<ExternalTransferResult> GetStatusAsync(Guid transferId);
}