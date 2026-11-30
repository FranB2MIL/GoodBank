using GoodBank.Application.Transfers;
using GoodBank.Application.Transfers.ReceiveExternalTransfer;
using Microsoft.AspNetCore.Mvc;

namespace GoodBank.Api.Controllers;

[ApiController]
[Route("api/incoming-transfers")]
public sealed class IncomingTransfersController : ControllerBase
{
    private readonly ReceiveExternalTransferUseCase _receive;

    public IncomingTransfersController(ReceiveExternalTransferUseCase receive)
    {
        _receive = receive;
    }

    [HttpPost]
    [ProducesResponseType<TransferResult>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TransferResult>> Receive(ReceiveExternalTransferCommand command)
    {
        return Ok(await _receive.ExecuteAsync(command));
    }
}