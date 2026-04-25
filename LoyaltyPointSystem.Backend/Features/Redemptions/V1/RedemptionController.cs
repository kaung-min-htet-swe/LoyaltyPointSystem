using LoyaltyPointSystem.Backend.Shared.Mappers;
using LoyaltyPointSystem.Shared.Pagination;
using Microsoft.AspNetCore.Mvc;

namespace LoyaltyPointSystem.Backend.Features.Redemptions.V1;

[ApiController]
[Route("api/v1/systems/{systemId:guid}/redemptions")]
public class RedemptionController : ControllerBase
{
    private readonly IRedemptionService _redemptionService;

    public RedemptionController(IRedemptionService redemptionService)
    {
        _redemptionService = redemptionService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateRedemption(Guid systemId, [FromBody] CreateRedemptionRequest request)
    {
        try
        {
            var result = await _redemptionService.CreateRedemptionAsync(request);
            if (result is { IsSuccess: true, Data: not null })
                return CreatedAtRoute("GetRedemptionRoute", new { id = result.Data.Id }, result);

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
    public async Task<IActionResult> GetRedemptions(Guid systemId, [FromQuery] GetRedemptionsRequest request)
    {
        try
        {
            var result = await _redemptionService.GetRedemptionsAsync(request);
            if (result is { IsSuccess: true, Data: not null })
            {
                var response = new PaginatedResponse<RedemptionDto>(result.Data);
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

    [HttpGet("pendings")]
    public async Task<IActionResult> GetPendingRedemptions(Guid systemId, [FromQuery] GetRedemptionsRequest request)
    {
        try
        {
            var result = await _redemptionService.GetPendingRedemptionsAsync(request);
            if (result is { IsSuccess: true, Data: not null })
            {
                var response = new PaginatedResponse<RedemptionDto>(result.Data);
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

    [HttpGet("histories")]
    public async Task<IActionResult> GetRedemptionHistories(Guid systemId, [FromQuery] GetRedemptionsRequest request)
    {
        try
        {
            var result = await _redemptionService.GetRedemptionHistoriesAsync(request);
            if (result is { IsSuccess: true, Data: not null })
            {
                var response = new PaginatedResponse<RedemptionDto>(result.Data);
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

    [HttpGet("{redemptionId:guid}", Name = "GetRedemptionRoute")]
    public async Task<IActionResult> GetRedemptionById(Guid systemId, Guid redemptionId)
    {
        try
        {
            var result = await _redemptionService.GetRedemptionByIdAsync(redemptionId);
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

    [HttpPatch("{redemptionId:guid}/status/approve")]
    public async Task<IActionResult> ApproveRedemption(Guid systemId, Guid redemptionId)
    {
        var request = new UpdateRedemptionStatusRequest
        {
            RedemptionId = redemptionId
        };
        var result = await _redemptionService.ApproveRedemptionAsync(request);
        if (result.IsSuccess)
            return Ok();

        var statusCode = AppErrorHttpMapper.GetStatusCode(result.Error!.ErrType);
        return StatusCode(statusCode, new { result.Error.Message });
    }

    [HttpPatch("{redemptionId:guid}/status/reject")]
    public async Task<IActionResult> RejectRedemption(Guid systemId, Guid redemptionId)
    {
        var request = new UpdateRedemptionStatusRequest
        {
            RedemptionId = redemptionId
        };
        var result = await _redemptionService.RejectRedemptionAsync(request);
        if (result.IsSuccess)
            return Ok();

        var statusCode = AppErrorHttpMapper.GetStatusCode(result.Error!.ErrType);
        return StatusCode(statusCode, new { result.Error.Message });
    }
}