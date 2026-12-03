using AccountManagementService.Dtos;
using AccountManagementService.Models;
using AccountManagementService.Services;
using Microsoft.AspNetCore.Mvc;

namespace AccountManagementService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class AccountsController(IAccountService accountService) : ControllerBase
{
    [HttpPost("deposit")]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<AccountResponse>> Deposit(DepositRequest request)
    {
        var account = await accountService.DepositAsync(
            ToModel(request.Customer!),
            request.Amount,
            HttpContext.RequestAborted);
        return Ok(ToResponse(account));
    }

    [HttpPost("{accountId:guid}/withdraw")]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<AccountResponse>> Withdraw(Guid accountId, WithdrawRequest request)
    {
        var account = await accountService.WithdrawAsync(
            accountId,
            ToModel(request.Customer!),
            request.Amount,
            HttpContext.RequestAborted);
        return Ok(ToResponse(account));
    }

    [HttpGet("{accountId:guid}")]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<AccountResponse> GetAccount(Guid accountId)
    {
        var account = accountService.GetAccount(accountId);
        return account is null ? NotFound() : Ok(ToResponse(account));
    }

    [HttpDelete("{accountId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeleteAccount(Guid accountId)
    {
        return accountService.DeleteAccount(accountId) ? NoContent() : NotFound();
    }

    private static CustomerDetails ToModel(CustomerInfoRequest customer) => new(
        customer.Id,
        customer.Name,
        customer.Email,
        customer.Phone);

    private static AccountResponse ToResponse(Account account) => new(
        account.Id,
        account.Balance,
        new CustomerInfoResponse(
            account.Customer.Id,
            account.Customer.Name,
            account.Customer.Email,
            account.Customer.Phone),
        account.CreatedAt,
        account.UpdatedAt);
}
