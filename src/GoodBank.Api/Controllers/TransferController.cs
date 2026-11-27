using GoodBank.Application.Transfers.TransferMoney;
using GoodBank.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GoodBank.Api.Controllers;

[ApiController]
[Route("api/transfers")]
public sealed class TransfersController : ControllerBase
{
    private readonly TransferMoneyUseCase _transferMoney;

    public TransfersController(TransferMoneyUseCase transferMoney)
    {
        _transferMoney = transferMoney;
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
}