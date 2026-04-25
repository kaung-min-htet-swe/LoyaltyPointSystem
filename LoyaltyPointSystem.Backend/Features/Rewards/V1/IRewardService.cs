using LoyaltyPointSystem.Shared.Pagination;
using LoyaltyPointSystem.Shared.Result;

namespace LoyaltyPointSystem.Backend.Features.Rewards.V1;

public interface IRewardService
{
    Task<Result<CreateRewardResponse>> CreateRewardAsync(CreateRewardRequest request);
    Task<Result<PagedResult<RewardDto>>> GetRewardsAsync(GetRewardsRequest request);
    Task<Result<RewardDetails>> GetRewardByIdAsync(GetRewardByIdRequest request);
    Task<Result> UpdateRewardAsync(UpdateRewardRequest request);
    Task<Result> DeleteRewardAsync(DeleteRewardRequest request);
    Task<Result> ActivateRewardAsync(DeOrActivateRewardRequest request);
    Task<Result> DeactivateRewardAsync(DeOrActivateRewardRequest request);
}