using LoyaltyPointSystem.Shared.Result;
using LoyaltyPointSystem.Shared.Pagination;

namespace LoyaltyPointSystem.Backend.Features.Systems.V1;

public interface ISystemService
{
    Task<Result<CreateSystemResponse>> CreateSystemAsync(CreateSystemRequest request);
    Task<Result<PagedResult<SystemDto>>> GetSystemsAsync(GetSystemsRequest request);
    Task<Result<SystemDto>> GetSystemByIdAsync(Guid id);
    Task<Result> UpdateSystemAsync(UpdateSystemRequest request);
    Task<Result> ActivateSystemAsync(DeOrActivateSystemRequest request);
    Task<Result> DeactivateSystemAsync(DeOrActivateSystemRequest request);
    Task<Result> DeleteSystemAsync(DeleteSystemRequest request);
}
