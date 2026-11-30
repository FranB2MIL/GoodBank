using GoodBank.Application.Transfers;
using GoodBank.Application.Transfers.RefreshTransferStatus;
using GoodBank.Application.Transfers.TransferMoney;
using GoodBank.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GoodBank.Api.Controllers;

[ApiController]
[Route("api/transfers")]
public sealed class TransfersController : ControllerBase
{
    private readonly TransferMoneyUseCase _transferMoney;
    private readonly RefreshTransferStatusUseCase _refreshStatus;

    public TransfersController(TransferMoneyUseCase transferMoney, RefreshTransferStatusUseCase refreshStatus)
    {
        _transferMoney = transferMoney;
        _refreshStatus = refreshStatus;
    }
    

    [HttpPost]
    [ProducesResponseType<TransferMoneyResult>(StatusCodes.Status200OK)]
    [ProducesResponseType<TransferMoneyResult>(StatusCodes.Status202Accepted)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TransferMoneyResult>> Transfer(TransferMoneyCommand command)
    {
        var result = await _transferMoney.ExecuteAsync(command);

        return result.Status == TransferStatus.Pending
            ? Accepted(result)
            : Ok(result);
    }

    [HttpPost("{id:guid}/refresh-status")]
[ProducesResponseType<TransferResult>(StatusCodes.Status200OK)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
public async Task<ActionResult<TransferResult>> RefreshStatus(Guid id)
{
    return Ok(await _refreshStatus.ExecuteAsync(id));
}
}