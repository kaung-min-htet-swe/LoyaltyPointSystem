using LoyaltyPointSystem.Backend.Shared.Mappers;
using LoyaltyPointSystem.Shared.Pagination;
using Microsoft.AspNetCore.Mvc;

namespace LoyaltyPointSystem.Backend.Features.Rewards.V1;

[ApiController]
[Route("api/v1/systems/{systemId:guid}/rewards")]
public class RewardController : ControllerBase
{
    private readonly IRewardService _rewardService;

    public RewardController(IRewardService rewardService)
    {
        _rewardService = rewardService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateReward(Guid systemId, [FromBody] CreateRewardRequest request)
    {
        try
        {
            var result = await _rewardService.CreateRewardAsync(request);
            if (result is { IsSuccess: true, Data: not null })
                return CreatedAtRoute("GetRewardRoute", new { id = result.Data.Id }, result);

            var statusCode = AppErrorHttpMapper.GetStatusCode(result.Error!.ErrType);
            return StatusCode(statusCode, new { result.Error.Message });
        }
        catch (Exception e)
        {
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetRewards(Guid systemId, [FromQuery] GetRewardsRequest request)
    {
        try
        {
            var result = await _rewardService.GetRewardsAsync(request);
            if (result is { IsSuccess: true, Data: not null })
            {
                var response = new PaginatedResponse<RewardDto>(result.Data);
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

    [HttpGet("{rewardId:guid}", Name = "GetRewardRoute")]
    public async Task<IActionResult> GetRewardById(Guid systemId, Guid rewardId)
    {
        try
        {
            var request = new GetRewardByIdRequest { RewardId = rewardId };
            var result = await _rewardService.GetRewardByIdAsync(request);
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

    [HttpPut("{rewardId:guid}")]
    public async Task<IActionResult> UpdateReward(Guid systemId, Guid rewardId, [FromBody] UpdateRewardRequest request)
    {
        try
        {
            request.RewardId = rewardId;
            var result = await _rewardService.UpdateRewardAsync(request);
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

    [HttpPatch("{rewardId:guid}/activate")]
    public async Task<IActionResult> ActivateReward(Guid systemId, Guid rewardId)
    {
        try
        {
            var request = new DeOrActivateRewardRequest
            {
                RewardId = rewardId
            };
            var result = await _rewardService.ActivateRewardAsync(request);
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

    [HttpPatch("{rewardId:guid}/deactivate")]
    public async Task<IActionResult> DeactivateReward(Guid systemId, Guid rewardId)
    {
        try
        {
            var request = new DeOrActivateRewardRequest
            {
                RewardId = rewardId
            };
            var result = await _rewardService.DeactivateRewardAsync(request);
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

    [HttpDelete("{rewardId:guid}")]
    public async Task<IActionResult> DeleteReward(Guid systemId, Guid rewardId)
    {
        try
        {
            var request = new DeleteRewardRequest { RewardId = rewardId };
            var result = await _rewardService.DeleteRewardAsync(request);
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