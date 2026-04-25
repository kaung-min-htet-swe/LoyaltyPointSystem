using System.Net.Http.Json;
using LoyaltyPointSystem.Frontend.Features.Rewards.Models;
using LoyaltyPointSystem.Frontend.Features.Rules.Models;
using LoyaltyPointSystem.Frontend.Features.Systems.Models;
using LoyaltyPointSystem.Frontend.Features.Accounts.Models;
using LoyaltyPointSystem.Frontend.Features.Redemptions.Models;
using LoyaltyPointSystem.Shared.Pagination;
using LoyaltyPointSystem.Shared.Result;

namespace LoyaltyPointSystem.Frontend.Services.ApiClients;

public class MockApiClient : IApiClient
{
    private readonly HttpClient _http;
    private static List<Rule>? _rules;
    private static List<Reward>? _rewards;
    private static List<Features.Systems.Models.SystemDto>? _systems;
    private static List<Account>? _accounts;
    private static List<RedemptionDetailsModel>? _redemptions;

    public MockApiClient(HttpClient http)
    {
        _http = http;
    }

    private async Task EnsureRulesLoadedAsync()
    {
        if (_rules == null)
        {
            _rules = await _http.GetFromJsonAsync<List<Rule>>("sample-data/rules.json") ?? new List<Rule>();
        }
    }

    private async Task EnsureRewardsLoadedAsync()
    {
        if (_rewards == null)
        {
            _rewards = await _http.GetFromJsonAsync<List<Reward>>("sample-data/rewards.json") ?? new List<Reward>();
        }
    }

    private async Task EnsureSystemsLoadedAsync()
    {
        if (_systems == null)
        {
            _systems = await _http.GetFromJsonAsync<List<Features.Systems.Models.SystemDto>>("sample-data/systems.json") ?? new List<Features.Systems.Models.SystemDto>();
        }
    }

    private async Task EnsureAccountsLoadedAsync()
    {
        if (_accounts == null)
        {
            _accounts = await _http.GetFromJsonAsync<List<Account>>("sample-data/accounts.json") ?? new List<Account>();
        }
    }

    private async Task EnsureRedemptionsLoadedAsync()
    {
        if (_redemptions == null)
        {
            _redemptions = await _http.GetFromJsonAsync<List<RedemptionDetailsModel>>("sample-data/redemptions.json") ?? new List<RedemptionDetailsModel>();
        }
    }

    public async Task<ResponseModel> CreateRuleAsync(CreateRuleModel rule)
    {
        await EnsureRulesLoadedAsync();
        var newRule = new Rule
        {
            Id = Guid.NewGuid(),
            SystemId = rule.SystemId,
            EventKey = rule.EventKey,
            CalcType = rule.CalcType.ToString(),
            RuleValue = rule.RuleValue,
            IsActive = rule.IsActive,
            ExpiresAt = rule.ExpiresAt,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };
        _rules!.Add(newRule);
        return ResponseModel.Success("Rule created successfully.");
    }

    public async Task<ResponseModel<PaginatedResponse<Rule>>> GetRulesAsync(GetRulesModel model)
    {
        await EnsureRulesLoadedAsync();
        var activeRules = _rules!.Where(r => r.DeletedAt == null).ToList();
        var pagedResult = new PagedResult<Rule>(activeRules, 1, 10, 1);
        var paginatedResponse = new PaginatedResponse<Rule>(pagedResult);
        return ResponseModel<PaginatedResponse<Rule>>.Success(paginatedResponse, "Rules fetched successfully");
    }

    public async Task<ResponseModel<RuleDetailsModel>> GetRuleDetailsAsync(Guid systemId, Guid ruleId)
    {
        await EnsureRulesLoadedAsync();
        var rule = _rules!.FirstOrDefault(x => x.Id == ruleId && x.DeletedAt == null);
        if (rule == null) return ResponseModel<RuleDetailsModel>.Failure("Rule not found");

        var ruleDetails = new RuleDetailsModel
        {
            Id = rule.Id,
            CalcType = rule.CalcType,
            CreatedAt = rule.CreatedAt,
            EventKey = rule.EventKey,
            ExpiresAt = rule.ExpiresAt,
            IsActive = rule.IsActive,
            RuleValue = rule.RuleValue,
            SystemId = rule.SystemId
        };
        return ResponseModel<RuleDetailsModel>.Success(ruleDetails, "Rule details fetched successfully");
    }

    public async Task<ResponseModel> UpdateRuleAsync(Guid systemId, Guid ruleId, UpdateRuleModel rule)
    {
        await EnsureRulesLoadedAsync();
        var existing = _rules!.FirstOrDefault(x => x.Id == ruleId && x.DeletedAt == null);
        if (existing == null) return ResponseModel.Failure("Rule not found");

        existing.ExpiresAt = rule.ExpiryDate;
        existing.UpdatedAt = DateTimeOffset.UtcNow;
        return ResponseModel.Success("Rule updated successfully.");
    }

    public async Task<ResponseModel> DeactivateRuleAsync(Guid systemId, Guid ruleId)
    {
        await EnsureRulesLoadedAsync();
        var existing = _rules!.FirstOrDefault(x => x.Id == ruleId && x.DeletedAt == null);
        if (existing == null) return ResponseModel.Failure("Rule not found");

        existing.IsActive = false;
        existing.UpdatedAt = DateTimeOffset.UtcNow;
        return ResponseModel.Success("Rule deactivated successfully.");
    }

    public async Task<ResponseModel> ActivateRuleAsync(Guid systemId, Guid ruleId)
    {
        await EnsureRulesLoadedAsync();
        var existing = _rules!.FirstOrDefault(x => x.Id == ruleId && x.DeletedAt == null);
        if (existing == null) return ResponseModel.Failure("Rule not found");

        existing.IsActive = true;
        existing.UpdatedAt = DateTimeOffset.UtcNow;
        return ResponseModel.Success("Rule activated successfully.");
    }

    public async Task<ResponseModel> DeleteRuleAsync(Guid systemId, Guid ruleId)
    {
        await EnsureRulesLoadedAsync();
        var existing = _rules!.FirstOrDefault(x => x.Id == ruleId && x.DeletedAt == null);
        if (existing == null) return ResponseModel.Failure("Rule not found");

        existing.DeletedAt = DateTimeOffset.UtcNow;
        return ResponseModel.Success("Rule deleted successfully.");
    }

    public async Task<ResponseModel> CreateRewardAsync(CreateRewardModel request)
    {
        await EnsureRewardsLoadedAsync();
        var newReward = new Reward
        {
            Id = Guid.NewGuid(),
            SystemId = request.SystemId,
            ItemId = request.ItemId,
            ItemName = request.ItemName,
            ItemCategory = request.ItemCategory,
            RewardType = request.RewardType,
            StockCount = request.StockCount,
            PointCost = request.PointCost,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow,
            IsActive = true
        };
        _rewards!.Add(newReward);
        return ResponseModel.Success("Reward created successfully.");
    }

    public async Task<ResponseModel<PaginatedResponse<Reward>>> GetRewardsAsync(GetRewardsModel model)
    {
        await EnsureRewardsLoadedAsync();
        var activeRewards = _rewards!.Where(r => r.DeletedAt == null).ToList();
        var pagedResult = new PagedResult<Reward>(activeRewards, 1, 10, 1);
        var paginatedResponse = new PaginatedResponse<Reward>(pagedResult);
        return ResponseModel<PaginatedResponse<Reward>>.Success(paginatedResponse, "Rewards fetched successfully");
    }

    public async Task<ResponseModel<RewardDetailsModel>> GetRewardDetailsAsync(Guid systemId, Guid rewardId)
    {
        await EnsureRewardsLoadedAsync();
        var reward = _rewards!.FirstOrDefault(x => x.Id == rewardId && x.DeletedAt == null);
        if (reward == null) return ResponseModel<RewardDetailsModel>.Failure("Reward not found");

        var rewardDetails = new RewardDetailsModel
        {
            Id = reward.Id,
            Description = reward.Description,
            CreatedAt = reward.CreatedAt,
            IsActive = reward.IsActive,
            PointCost = reward.PointCost,
            RewardType = reward.RewardType,
            ItemName = reward.ItemName,
            ItemId = reward.ItemId,
            ItemCategory = reward.ItemCategory,
            StockCount = reward.StockCount
        };
        return ResponseModel<RewardDetailsModel>.Success(rewardDetails, "Reward details fetched successfully");
    }

    public async Task<ResponseModel> UpdateRewardAsync(Guid systemId, Guid rewardId, UpdateRewardModel model)
    {
        await EnsureRewardsLoadedAsync();
        var existing = _rewards!.FirstOrDefault(x => x.Id == rewardId && x.DeletedAt == null);
        if (existing == null) return ResponseModel.Failure("Reward not found");

        existing.StockCount = model.StockCount;
        existing.PointCost = model.PointCost;
        existing.UpdatedAt = DateTimeOffset.UtcNow;
        return ResponseModel.Success("Reward updated successfully.");
    }

    public async Task<ResponseModel> DeleteRewardAsync(Guid systemId, Guid rewardId)
    {
        await EnsureRewardsLoadedAsync();
        var existing = _rewards!.FirstOrDefault(x => x.Id == rewardId && x.DeletedAt == null);
        if (existing == null) return ResponseModel.Failure("Reward not found");

        existing.DeletedAt = DateTimeOffset.UtcNow;
        return ResponseModel.Success("Reward deleted successfully.");
    }

    public async Task<ResponseModel> ActivateRewardAsync(Guid systemId, Guid rewardId)
    {
        await EnsureRewardsLoadedAsync();
        var existing = _rewards!.FirstOrDefault(x => x.Id == rewardId && x.DeletedAt == null);
        if (existing == null) return ResponseModel.Failure("Reward not found");

        existing.IsActive = true;
        existing.UpdatedAt = DateTimeOffset.UtcNow;
        return ResponseModel.Success("Reward activated successfully.");
    }

    public async Task<ResponseModel> DeactivateRewardAsync(Guid systemId, Guid rewardId)
    {
        await EnsureRewardsLoadedAsync();
        var existing = _rewards!.FirstOrDefault(x => x.Id == rewardId && x.DeletedAt == null);
        if (existing == null) return ResponseModel.Failure("Reward not found");

        existing.IsActive = false;
        existing.UpdatedAt = DateTimeOffset.UtcNow;
        return ResponseModel.Success("Reward deactivated successfully.");
    }

    public async Task<ResponseModel> CreateSystemAsync(CreateSystemModel request)
    {
        await EnsureSystemsLoadedAsync();
        var newSystem = new Features.Systems.Models.SystemDto
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            SystemCode = request.SystemCode,
            Description = request.Description,
            IsActive = true,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };
        _systems!.Add(newSystem);
        return ResponseModel.Success("System created successfully.");
    }

    public async Task<ResponseModel<PaginatedResponse<Features.Systems.Models.SystemDto>>> GetSystemsAsync(GetSystemsModel model)
    {
        await EnsureSystemsLoadedAsync();
        var query = _systems!.Where(s => s.DeletedAt == null);
        if (!string.IsNullOrWhiteSpace(model.SearchTerm))
        {
            query = query.Where(s => s.Name.Contains(model.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                                    s.SystemCode.Contains(model.SearchTerm, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(model.Status))
        {
            var isActive = model.Status.Equals("Active", StringComparison.OrdinalIgnoreCase);
            query = query.Where(s => s.IsActive == isActive);
        }

        var list = query.ToList();
        var pagedResult = new PagedResult<Features.Systems.Models.SystemDto>(list, list.Count, model.Page, model.Size);
        var paginatedResponse = new PaginatedResponse<Features.Systems.Models.SystemDto>(pagedResult);
        return ResponseModel<PaginatedResponse<Features.Systems.Models.SystemDto>>.Success(paginatedResponse, "Systems fetched successfully");
    }

    public async Task<ResponseModel<SystemDetailsModel>> GetSystemDetailsAsync(Guid systemId)
    {
        await EnsureSystemsLoadedAsync();
        var system = _systems!.FirstOrDefault(x => x.Id == systemId && x.DeletedAt == null);
        if (system == null) return ResponseModel<SystemDetailsModel>.Failure("System not found");

        var details = new SystemDetailsModel
        {
            Id = system.Id,
            Name = system.Name,
            SystemCode = system.SystemCode,
            Description = system.Description,
            IsActive = system.IsActive,
            CreatedAt = system.CreatedAt
        };
        return ResponseModel<SystemDetailsModel>.Success(details, "System details fetched successfully");
    }

    public async Task<ResponseModel> UpdateSystemAsync(Guid systemId, UpdateSystemModel model)
    {
        await EnsureSystemsLoadedAsync();
        var existing = _systems!.FirstOrDefault(x => x.Id == systemId && x.DeletedAt == null);
        if (existing == null) return ResponseModel.Failure("System not found");

        existing.Name = model.Name;
        existing.Description = model.Description;
        existing.UpdatedAt = DateTimeOffset.UtcNow;
        return ResponseModel.Success("System updated successfully.");
    }

    public async Task<ResponseModel> DeleteSystemAsync(Guid systemId)
    {
        await EnsureSystemsLoadedAsync();
        var existing = _systems!.FirstOrDefault(x => x.Id == systemId && x.DeletedAt == null);
        if (existing == null) return ResponseModel.Failure("System not found");

        existing.DeletedAt = DateTimeOffset.UtcNow;
        return ResponseModel.Success("System deleted successfully.");
    }

    public async Task<ResponseModel> ActivateSystemAsync(Guid systemId)
    {
        await EnsureSystemsLoadedAsync();
        var existing = _systems!.FirstOrDefault(x => x.Id == systemId && x.DeletedAt == null);
        if (existing == null) return ResponseModel.Failure("System not found");

        existing.IsActive = true;
        existing.UpdatedAt = DateTimeOffset.UtcNow;
        return ResponseModel.Success("System activated successfully.");
    }

    public async Task<ResponseModel> DeactivateSystemAsync(Guid systemId)
    {
        await EnsureSystemsLoadedAsync();
        var existing = _systems!.FirstOrDefault(x => x.Id == systemId && x.DeletedAt == null);
        if (existing == null) return ResponseModel.Failure("System not found");

        existing.IsActive = false;
        existing.UpdatedAt = DateTimeOffset.UtcNow;
        return ResponseModel.Success("System deactivated successfully.");
    }

    public async Task<ResponseModel> CreateAccountAsync(CreateAccountModel request)
    {
        await EnsureAccountsLoadedAsync();
        var newAccount = new Account
        {
            Id = Guid.NewGuid(),
            ExternalUserId = request.ExternalUserId,
            SystemId = request.SystemId,
            TotalPoints = 0,
            LifetimePoints = 0,
            IsActive = true,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };
        _accounts!.Add(newAccount);
        return ResponseModel.Success("Account created successfully.");
    }

    public async Task<ResponseModel<PaginatedResponse<Account>>> GetAccountsAsync(GetAccountsModel model)
    {
        await EnsureAccountsLoadedAsync();
        var query = _accounts!.Where(a => a.DeletedAt == null && a.SystemId == model.SystemId);

        if (!string.IsNullOrWhiteSpace(model.SearchTerm))
        {
            query = query.Where(a => a.ExternalUserId.Contains(model.SearchTerm, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(model.Status))
        {
            var isActive = model.Status.Equals("Active", StringComparison.OrdinalIgnoreCase);
            query = query.Where(a => a.IsActive == isActive);
        }

        var list = query.ToList();
        var pagedResult = new PagedResult<Account>(list, list.Count, model.Page, model.Size);
        var paginatedResponse = new PaginatedResponse<Account>(pagedResult);
        return ResponseModel<PaginatedResponse<Account>>.Success(paginatedResponse, "Accounts fetched successfully");
    }

    public async Task<ResponseModel<AccountDetailsModel>> GetAccountDetailsAsync(Guid systemId, Guid accountId)
    {
        await EnsureAccountsLoadedAsync();
        var account = _accounts!.FirstOrDefault(x => x.Id == accountId && x.DeletedAt == null);
        if (account == null) return ResponseModel<AccountDetailsModel>.Failure("Account not found");

        var details = new AccountDetailsModel
        {
            Id = account.Id,
            ExternalUserId = account.ExternalUserId,
            TotalPoints = account.TotalPoints,
            LifetimePoints = account.LifetimePoints,
            IsActive = account.IsActive,
            CreatedAt = account.CreatedAt
        };
        return ResponseModel<AccountDetailsModel>.Success(details, "Account details fetched successfully");
    }

    public async Task<ResponseModel> DeleteAccountAsync(Guid systemId, Guid accountId)
    {
        await EnsureAccountsLoadedAsync();
        var existing = _accounts!.FirstOrDefault(x => x.Id == accountId && x.DeletedAt == null);
        if (existing == null) return ResponseModel.Failure("Account not found");

        existing.DeletedAt = DateTimeOffset.UtcNow;
        return ResponseModel.Success("Account deleted successfully.");
    }

    public async Task<ResponseModel> ActivateAccountAsync(Guid systemId, Guid accountId)
    {
        await EnsureAccountsLoadedAsync();
        var existing = _accounts!.FirstOrDefault(x => x.Id == accountId && x.DeletedAt == null);
        if (existing == null) return ResponseModel.Failure("Account not found");

        existing.IsActive = true;
        existing.UpdatedAt = DateTimeOffset.UtcNow;
        return ResponseModel.Success("Account activated successfully.");
    }

    public async Task<ResponseModel> DeactivateAccountAsync(Guid systemId, Guid accountId)
    {
        await EnsureAccountsLoadedAsync();
        var existing = _accounts!.FirstOrDefault(x => x.Id == accountId && x.DeletedAt == null);
        if (existing == null) return ResponseModel.Failure("Account not found");

        existing.IsActive = false;
        existing.UpdatedAt = DateTimeOffset.UtcNow;
        return ResponseModel.Success("Account deactivated successfully.");
    }

    public async Task<ResponseModel<PaginatedResponse<RedemptionDto>>> GetRedemptionsAsync(GetRedemptionsModel model)
    {
        await EnsureRedemptionsLoadedAsync();
        var query = _redemptions!.AsQueryable();

        if (model.SystemId.HasValue)
        {
            query = query.Where(r => r.SystemId == model.SystemId.Value);
        }

        if (model.AccountId.HasValue)
        {
            query = query.Where(r => r.AccountId == model.AccountId.Value);
        }

        if (!string.IsNullOrWhiteSpace(model.Status))
        {
            query = query.Where(r => r.Status.Equals(model.Status, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(model.SearchTerm))
        {
            query = query.Where(r => r.ExternalUserId != null && r.ExternalUserId.Contains(model.SearchTerm, StringComparison.OrdinalIgnoreCase));
        }

        var list = query.Select(r => new RedemptionDto
        {
            Id = r.Id,
            PointsSpent = r.PointsSpent,
            Status = r.Status,
            RewardType = r.RewardType,
            ExternalUserId = r.ExternalUserId,
            CreatedAt = r.CreatedAt
        }).ToList();

        var pagedResult = new PagedResult<RedemptionDto>(list, list.Count, model.Page, model.Size);
        var paginatedResponse = new PaginatedResponse<RedemptionDto>(pagedResult);
        return ResponseModel<PaginatedResponse<RedemptionDto>>.Success(paginatedResponse, "Redemptions fetched successfully");
    }

    public async Task<ResponseModel<RedemptionDetailsModel>> GetRedemptionDetailsAsync(Guid systemId, Guid redemptionId)
    {
        await EnsureRedemptionsLoadedAsync();
        var redemption = _redemptions!.FirstOrDefault(r => r.Id == redemptionId);
        if (redemption == null) return ResponseModel<RedemptionDetailsModel>.Failure("Redemption not found");

        return ResponseModel<RedemptionDetailsModel>.Success(redemption, "Redemption details fetched successfully");
    }

    public async Task<ResponseModel> ApproveRedemptionAsync(Guid systemId, Guid redemptionId)
    {
        await EnsureRedemptionsLoadedAsync();
        var redemption = _redemptions!.FirstOrDefault(r => r.Id == redemptionId);
        if (redemption == null) return ResponseModel.Failure("Redemption not found");

        redemption.Status = "Approved";
        redemption.StatusHistory.Add(new RedemptionStatusHistoryDto
        {
            Id = Guid.NewGuid(),
            OldStatus = "Pending",
            NewStatus = "Approved",
            ChangedBy = "Admin",
            ChangeReason = "Approved via Mock API",
            CreatedAt = DateTimeOffset.UtcNow
        });

        return ResponseModel.Success("Redemption approved successfully.");
    }

    public async Task<ResponseModel> RejectRedemptionAsync(Guid systemId, Guid redemptionId)
    {
        await EnsureRedemptionsLoadedAsync();
        var redemption = _redemptions!.FirstOrDefault(r => r.Id == redemptionId);
        if (redemption == null) return ResponseModel.Failure("Redemption not found");

        redemption.Status = "Rejected";
        redemption.StatusHistory.Add(new RedemptionStatusHistoryDto
        {
            Id = Guid.NewGuid(),
            OldStatus = "Pending",
            NewStatus = "Rejected",
            ChangedBy = "Admin",
            ChangeReason = "Rejected via Mock API",
            CreatedAt = DateTimeOffset.UtcNow
        });

        return ResponseModel.Success("Redemption rejected successfully.");
    }
}