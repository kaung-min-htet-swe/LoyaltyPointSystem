using LoyaltyPointSystem.Shared.Result;

namespace LoyaltyPointSystem.Backend.Features.Rules.V1;

public interface IRuleService
{
    Task<Result<CreateRuleResponse>> CreateRuleAsync(CreateRuleRequest request);
    Task<Result<PagedResult<RuleDto>>> GetRulesAsync(GetRulesRequest request);
    Task<Result<RuleDetails>> GetRuleByIdAsync(GetRuleByIdRequest request);
    Task<Result> SetExpirationAsync(SetExpirationRequest request);
    Task<Result> DeactivateRuleAsync(DeOrActivateRuleRequest request);
    Task<Result> ActivateRuleAsync(DeOrActivateRuleRequest request);
    Task<Result> DeleteRuleAsync(DeleteRuleRequest request);
}