using Microsoft.AspNetCore.Mvc;
using LoyaltyPointSystem.Backend.Shared.Mappers;
using LoyaltyPointSystem.Shared.Pagination;

namespace LoyaltyPointSystem.Backend.Features.Systems.V1;

[ApiController]
[Route("api/v1/systems")]
public class SystemController : ControllerBase
{
    private readonly ISystemService _systemService;

    public SystemController(ISystemService systemService)
    {
        _systemService = systemService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateSystem([FromBody] CreateSystemRequest request)
    {
        try
        {
            var result = await _systemService.CreateSystemAsync(request);
            if (result is { IsSuccess: true, Data: not null })
                return CreatedAtRoute("GetSystemRoute", new { id = result.Data.Id }, result);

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
    public async Task<IActionResult> GetSystems([FromQuery] GetSystemsRequest request)
    {
        try
        {
            var result = await _systemService.GetSystemsAsync(request);
            if (result is { IsSuccess: true, Data: not null })
            {
                var response = new PaginatedResponse<SystemDto>(result.Data);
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

    [HttpGet("{id}", Name = "GetSystemRoute")]
    public async Task<IActionResult> GetSystemById(Guid id)
    {
        try
        {
            var result = await _systemService.GetSystemByIdAsync(id);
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

    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateSystem(Guid id, [FromBody] UpdateSystemRequest request)
    {
        try
        {
            request.SystemId = id;
            var result = await _systemService.UpdateSystemAsync(request);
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

    [HttpPatch("{id}/activate")]
    public async Task<IActionResult> ActivateSystem(Guid id)
    {
        try
        {
            var request = new DeOrActivateSystemRequest { SystemId = id };
            var result = await _systemService.ActivateSystemAsync(request);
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

    [HttpPatch("{id}/deactivate")]
    public async Task<IActionResult> DeactivateSystem(Guid id)
    {
        try
        {
            var request = new DeOrActivateSystemRequest { SystemId = id };
            var result = await _systemService.DeactivateSystemAsync(request);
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

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSystem(Guid id)
    {
        try
        {
            var request = new DeleteSystemRequest { SystemId = id };
            var result = await _systemService.DeleteSystemAsync(request);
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
