using LoyaltyPointSystem.Backend.Shared.Mappers;
using LoyaltyPointSystem.Shared.Pagination;
using Microsoft.AspNetCore.Mvc;

namespace LoyaltyPointSystem.Backend.Features.Accounts.V1;

[ApiController]
[Route("api/v1/systems/{systemId:guid}/accounts")]
public class AccountController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAccount(Guid systemId, [FromBody] CreateAccountRequest request)
    {
        try
        {
            var result = await _accountService.CreateAccountAsync(request);
            if (result is { IsSuccess: true, Data: not null })
                return CreatedAtRoute("GetAccountRoute", new { id = result.Data.Id }, result);

            var statusCode = AppErrorHttpMapper.GetStatusCode(result.Error!.ErrType);
            return StatusCode(statusCode, new { result.Error.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAccounts(Guid systemId, [FromQuery] GetAccountsRequest request)
    {
        try
        {
            var result = await _accountService.GetAccountsAsync(request);
            if (result is { IsSuccess: true, Data: not null })
            {
                var response = new PaginatedResponse<AccountDto>(result.Data);
                return Ok(response);
            }

            var statusCode = AppErrorHttpMapper.GetStatusCode(result.Error!.ErrType);
            return StatusCode(statusCode, new { result.Error.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpGet("{accountId:guid}", Name = "GetAccountRoute")]
    public async Task<IActionResult> GetAccountById(Guid systemId, Guid accountId)
    {
        try
        {
            var result = await _accountService.GetAccountByIdAsync(accountId);
            if (result is { IsSuccess: true, Data: not null })
                return Ok(result.Data);

            var statusCode = AppErrorHttpMapper.GetStatusCode(result.Error!.ErrType);
            return StatusCode(statusCode, new { result.Error.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpPatch("{accountId:guid}/activate")]
    public async Task<IActionResult> ActivateAccount(Guid systemId, Guid accountId)
    {
        try
        {
            var request = new DeOrActivateAccountRequest { AccountId = accountId };
            var result = await _accountService.ActivateAccountAsync(request);
            if (result.IsSuccess)
                return NoContent();

            var statusCode = AppErrorHttpMapper.GetStatusCode(result.Error!.ErrType);
            return StatusCode(statusCode, new { result.Error.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpPatch("{accountId:guid}/deactivate")]
    public async Task<IActionResult> DeactivateAccount(Guid systemId, Guid accountId)
    {
        try
        {
            var request = new DeOrActivateAccountRequest { AccountId = accountId };
            var result = await _accountService.DeactivateAccountAsync(request);
            if (result.IsSuccess)
                return NoContent();

            var statusCode = AppErrorHttpMapper.GetStatusCode(result.Error!.ErrType);
            return StatusCode(statusCode, new { result.Error.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpDelete("{accountId:guid}")]
    public async Task<IActionResult> DeleteAccount(Guid systemId, Guid accountId)
    {
        try
        {
            var request = new DeleteAccountRequest { AccountId = accountId };
            var result = await _accountService.DeleteAccountAsync(request);
            if (result.IsSuccess)
                return NoContent();

            var statusCode = AppErrorHttpMapper.GetStatusCode(result.Error!.ErrType);
            return StatusCode(statusCode, new { result.Error.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }
}