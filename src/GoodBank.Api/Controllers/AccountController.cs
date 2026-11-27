using GoodBank.Application.Accounts.GetAccount;
using Microsoft.AspNetCore.Mvc;

namespace GoodBank.Api.Controllers;

[ApiController]
[Route("api/accounts")]
public sealed class AccountsController : ControllerBase
{
    private readonly GetAccountUseCase _getAccount;

    public AccountsController(GetAccountUseCase getAccount)
    {
        _getAccount = getAccount;
    }

    [HttpGet("{number}")]
    [ProducesResponseType<AccountResult>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<AccountResult>> Get(string number)
    {
        return Ok(await _getAccount.ExecuteAsync(number));
    }
}