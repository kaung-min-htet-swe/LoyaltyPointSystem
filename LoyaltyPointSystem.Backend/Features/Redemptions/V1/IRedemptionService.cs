using LoyaltyPointSystem.Shared.Result;

namespace LoyaltyPointSystem.Backend.Features.Redemptions.V1;

public interface IRedemptionService
{
    Task<Result<CreateRedemptionResponse>> CreateRedemptionAsync(CreateRedemptionRequest request);
    Task<Result<PagedResult<RedemptionDto>>> GetRedemptionsAsync(GetRedemptionsRequest request);
    Task<Result<PagedResult<RedemptionDto>>> GetPendingRedemptionsAsync(GetRedemptionsRequest request);
    Task<Result<PagedResult<RedemptionDto>>> GetRedemptionHistoriesAsync(GetRedemptionsRequest request);
    Task<Result<RedemptionDetailsDto>> GetRedemptionByIdAsync(Guid id);
    Task<Result> ApproveRedemptionAsync(UpdateRedemptionStatusRequest request);
    Task<Result> RejectRedemptionAsync(UpdateRedemptionStatusRequest request);
}
