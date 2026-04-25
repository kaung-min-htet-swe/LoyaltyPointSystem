using LoyaltyPointSystem.Backend.Shared.Mappers;
using LoyaltyPointSystem.Shared.Pagination;
using Microsoft.AspNetCore.Mvc;

namespace LoyaltyPointSystem.Backend.Features.Rules.V1;

[ApiController]
[Route("api/v1/systems/{systemId:guid}/rules")]
public class RuleController : ControllerBase
{
    private readonly IRuleService _ruleService;

    public RuleController(IRuleService ruleService)
    {
        _ruleService = ruleService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateRule(Guid systemId, [FromBody] CreateRuleRequest request)
    {
        try
        {
            var result = await _ruleService.CreateRuleAsync(request);
            if (result is { IsSuccess: true, Data: not null })
                return CreatedAtRoute("GetRuleRoute", new { id = result.Data.Id }, result);

            var statusCode = AppErrorHttpMapper.GetStatusCode(result.Error!.ErrType);
            return StatusCode(statusCode, new { result.Error.Message });
        }
        catch (Exception e)
        {
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetRules(Guid systemId, [FromQuery] GetRulesRequest request)
    {
        try
        {
            var result = await _ruleService.GetRulesAsync(request);
            if (result is { IsSuccess: true, Data: not null })
            {
                var response = new PaginatedResponse<RuleDto>(result.Data);
                return Ok(response);
            }

            var statusCode = AppErrorHttpMapper.GetStatusCode(result.Error!.ErrType);
            return StatusCode(statusCode, new { result.Error.Message });
        }
        catch (Exception e)
        {
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpGet("{ruleId:guid}", Name = "GetRuleRoute")]
    public async Task<IActionResult> GetRuleById(Guid systemId, Guid ruleId)
    {
        try
        {
            var request = new GetRuleByIdRequest { RuleId = ruleId };
            var result = await _ruleService.GetRuleByIdAsync(request);
            if (result is { IsSuccess: true, Data: not null })
                return Ok(result.Data);

            var statusCode = AppErrorHttpMapper.GetStatusCode(result.Error!.ErrType);
            return StatusCode(statusCode, new { result.Error.Message });
        }
        catch (Exception e)
        {
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpPatch("{ruleId:guid}")]
    public async Task<IActionResult> SetExpiration(Guid systemId, Guid ruleId, [FromBody] SetExpirationRequest request)
    {
        try
        {
            request.RuleId = ruleId;
            var result = await _ruleService.SetExpirationAsync(request);
            if (result.IsSuccess)
                return NoContent();

            var statusCode = AppErrorHttpMapper.GetStatusCode(result.Error!.ErrType);
            return StatusCode(statusCode, new { result.Error.Message });
        }
        catch (Exception e)
        {
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpPatch("{ruleId:guid}/activate")]
    public async Task<IActionResult> ActivateRule(Guid systemId, Guid ruleId)
    {
        try
        {
            var request = new DeOrActivateRuleRequest { RuleId = ruleId };
            var result = await _ruleService.ActivateRuleAsync(request);
            if (result.IsSuccess)
                return NoContent();

            var statusCode = AppErrorHttpMapper.GetStatusCode(result.Error!.ErrType);
            return StatusCode(statusCode, new { result.Error.Message });
        }
        catch (Exception e)
        {
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpPatch("{ruleId:guid}/deactivate")]
    public async Task<IActionResult> DeactivateRule(Guid systemId, Guid ruleId)
    {
        try
        {
            var request = new DeOrActivateRuleRequest { RuleId = ruleId };
            var result = await _ruleService.DeactivateRuleAsync(request);
            if (result.IsSuccess)
                return NoContent();

            var statusCode = AppErrorHttpMapper.GetStatusCode(result.Error!.ErrType);
            return StatusCode(statusCode, new { result.Error.Message });
        }
        catch (Exception e)
        {
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpDelete("{ruleId:guid}")]
    public async Task<IActionResult> DeleteRule(Guid systemId, Guid ruleId)
    {
        try
        {
            var request = new DeleteRuleRequest { RuleId = ruleId };
            var result = await _ruleService.DeleteRuleAsync(request);
            if (result.IsSuccess)
                return NoContent();

            var statusCode = AppErrorHttpMapper.GetStatusCode(result.Error!.ErrType);
            return StatusCode(statusCode, new { result.Error.Message });
        }
        catch (Exception e)
        {
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }
}