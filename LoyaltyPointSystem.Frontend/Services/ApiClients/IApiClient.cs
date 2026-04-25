using LoyaltyPointSystem.Frontend.Features.Rewards.Models;
using LoyaltyPointSystem.Frontend.Features.Rules.Models;
using LoyaltyPointSystem.Frontend.Features.Systems.Models;
using LoyaltyPointSystem.Frontend.Features.Accounts.Models;
using LoyaltyPointSystem.Frontend.Features.Redemptions.Models;
using LoyaltyPointSystem.Shared.Pagination;

namespace LoyaltyPointSystem.Frontend.Services.ApiClients;

public interface IApiClient
{
    Task<ResponseModel> CreateRuleAsync(CreateRuleModel rule);
    Task<ResponseModel<PaginatedResponse<Rule>>> GetRulesAsync(GetRulesModel model);
    Task<ResponseModel<RuleDetailsModel>> GetRuleDetailsAsync(Guid systemId, Guid ruleId);
    Task<ResponseModel> UpdateRuleAsync(Guid systemId, Guid ruleId, UpdateRuleModel rule);
    Task<ResponseModel> DeactivateRuleAsync(Guid systemId, Guid ruleId);
    Task<ResponseModel> ActivateRuleAsync(Guid systemId, Guid ruleId);
    Task<ResponseModel> DeleteRuleAsync(Guid systemId, Guid ruleId);

    Task<ResponseModel> CreateRewardAsync(CreateRewardModel request);
    Task<ResponseModel<PaginatedResponse<Reward>>> GetRewardsAsync(GetRewardsModel model);
    Task<ResponseModel<RewardDetailsModel>> GetRewardDetailsAsync(Guid systemId, Guid rewardId);
    Task<ResponseModel> UpdateRewardAsync(Guid systemId, Guid rewardId, UpdateRewardModel model);
    Task<ResponseModel> DeleteRewardAsync(Guid systemId, Guid rewardId);
    Task<ResponseModel> ActivateRewardAsync(Guid systemId, Guid rewardId);
    Task<ResponseModel> DeactivateRewardAsync(Guid systemId, Guid rewardId);

    Task<ResponseModel> CreateSystemAsync(CreateSystemModel request);
    Task<ResponseModel<PaginatedResponse<SystemDto>>> GetSystemsAsync(GetSystemsModel model);
    Task<ResponseModel<SystemDetailsModel>> GetSystemDetailsAsync(Guid systemId);
    Task<ResponseModel> UpdateSystemAsync(Guid systemId, UpdateSystemModel model);
    Task<ResponseModel> DeleteSystemAsync(Guid systemId);
    Task<ResponseModel> ActivateSystemAsync(Guid systemId);
    Task<ResponseModel> DeactivateSystemAsync(Guid systemId);

    Task<ResponseModel> CreateAccountAsync(CreateAccountModel request);
    Task<ResponseModel<PaginatedResponse<Account>>> GetAccountsAsync(GetAccountsModel model);
    Task<ResponseModel<AccountDetailsModel>> GetAccountDetailsAsync(Guid systemId, Guid accountId);
    Task<ResponseModel> DeleteAccountAsync(Guid systemId, Guid accountId);
    Task<ResponseModel> ActivateAccountAsync(Guid systemId, Guid accountId);
    Task<ResponseModel> DeactivateAccountAsync(Guid systemId, Guid accountId);

    Task<ResponseModel<PaginatedResponse<RedemptionDto>>> GetRedemptionsAsync(GetRedemptionsModel model);
    Task<ResponseModel<RedemptionDetailsModel>> GetRedemptionDetailsAsync(Guid systemId, Guid redemptionId);
    Task<ResponseModel> ApproveRedemptionAsync(Guid systemId, Guid redemptionId);
    Task<ResponseModel> RejectRedemptionAsync(Guid systemId, Guid redemptionId);
}