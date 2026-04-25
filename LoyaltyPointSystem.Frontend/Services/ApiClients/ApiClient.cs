using System.Net.Http.Json;
using LoyaltyPointSystem.Frontend.Features.Rewards.Models;
using LoyaltyPointSystem.Frontend.Features.Rules.Models;
using LoyaltyPointSystem.Frontend.Features.Systems.Models;
using LoyaltyPointSystem.Frontend.Features.Accounts.Models;
using LoyaltyPointSystem.Frontend.Features.Redemptions.Models;
using LoyaltyPointSystem.Shared.Pagination;

namespace LoyaltyPointSystem.Frontend.Services.ApiClients;

public class ApiClient : IApiClient
{
    private readonly HttpClient _http;

    public ApiClient(HttpClient http)
    {
        _http = http;
    }

    // Rules
    public async Task<ResponseModel> CreateRuleAsync(CreateRuleModel rule)
    {
        try
        {
            var request = new
            {
                SystemCode = rule.SystemId.ToString(),
                EventKey = rule.EventKey,
                CalcType = rule.CalcType.ToString(),
                RuleValue = rule.RuleValue,
                ExpiresAt = rule.ExpiresAt
            };

            var response = await _http.PostAsJsonAsync($"api/v1/systems/{rule.SystemId}/rules", request);

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("Rule created successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to create rule: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error creating rule: {ex.Message}");
        }
    }

    public async Task<ResponseModel<PaginatedResponse<Rule>>> GetRulesAsync(GetRulesModel model)
    {
        try
        {
            var query = $"?systemId={model.SystemId}&searchTerm={Uri.EscapeDataString(model.SearchTerm)}&page={model.CurrentPage}&size={model.PageSize}";
            if (model.Status != null)
            {
                var isActive = model.Status.Equals("active", StringComparison.OrdinalIgnoreCase);
                query += $"&isActive={isActive}";
            }

            var response = await _http.GetAsync($"api/v1/systems/{model.SystemId}/rules{query}");

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<Rule>>();
                return ResponseModel<PaginatedResponse<Rule>>.Success(result!, "Rules fetched successfully");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel<PaginatedResponse<Rule>>.Failure($"Failed to fetch rules: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel<PaginatedResponse<Rule>>.Failure($"Error fetching rules: {ex.Message}");
        }
    }

    public async Task<ResponseModel<RuleDetailsModel>> GetRuleDetailsAsync(Guid systemId, Guid ruleId)
    {
        try
        {
            var response = await _http.GetAsync($"api/v1/systems/{systemId}/rules/{ruleId}");

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<RuleDetailsModel>();
                return ResponseModel<RuleDetailsModel>.Success(result!, "Rule details fetched successfully");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel<RuleDetailsModel>.Failure($"Failed to fetch rule details: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel<RuleDetailsModel>.Failure($"Error fetching rule details: {ex.Message}");
        }
    }

    public async Task<ResponseModel> UpdateRuleAsync(Guid systemId, Guid ruleId, UpdateRuleModel rule)
    {
        try
        {
            var request = new
            {
                RuleId = ruleId,
                ExpiryDate = rule.ExpiryDate
            };

            var response = await _http.PatchAsJsonAsync($"api/v1/systems/{systemId}/rules/{ruleId}", request);

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("Rule updated successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to update rule: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error updating rule: {ex.Message}");
        }
    }

    public async Task<ResponseModel> DeactivateRuleAsync(Guid systemId, Guid ruleId)
    {
        try
        {
            var response = await _http.PatchAsync($"api/v1/systems/{systemId}/rules/{ruleId}/deactivate", null);

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("Rule deactivated successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to deactivate rule: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error deactivating rule: {ex.Message}");
        }
    }

    public async Task<ResponseModel> ActivateRuleAsync(Guid systemId, Guid ruleId)
    {
        try
        {
            var response = await _http.PatchAsync($"api/v1/systems/{systemId}/rules/{ruleId}/activate", null);

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("Rule activated successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to activate rule: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error activating rule: {ex.Message}");
        }
    }

    public async Task<ResponseModel> DeleteRuleAsync(Guid systemId, Guid ruleId)
    {
        try
        {
            var response = await _http.DeleteAsync($"api/v1/systems/{systemId}/rules/{ruleId}");

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("Rule deleted successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to delete rule: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error deleting rule: {ex.Message}");
        }
    }

    // Rewards
    public async Task<ResponseModel> CreateRewardAsync(CreateRewardModel request)
    {
        try
        {
            var backendRequest = new
            {
                SystemId = request.SystemId,
                ItemId = request.ItemId,
                ItemName = request.ItemName,
                ItemCategory = request.ItemCategory,
                RewardType = request.RewardType,
                StockCount = request.StockCount,
                PointCost = request.PointCost
            };

            var response = await _http.PostAsJsonAsync($"api/v1/systems/{request.SystemId}/rewards", backendRequest);

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("Reward created successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to create reward: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error creating reward: {ex.Message}");
        }
    }

    public async Task<ResponseModel<PaginatedResponse<Reward>>> GetRewardsAsync(GetRewardsModel model)
    {
        try
        {
            var query = $"?systemId={model.SystemId}&searchTerm={Uri.EscapeDataString(model.SearchTerm)}&page={model.CurrentPage}&size={model.PageSize}";
            if (model.Status != null)
            {
                var active = model.Status.Equals("active", StringComparison.OrdinalIgnoreCase);
                query += $"&active={active}";
            }

            var response = await _http.GetAsync($"api/v1/systems/{model.SystemId}/rewards{query}");

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<Reward>>();
                return ResponseModel<PaginatedResponse<Reward>>.Success(result!, "Rewards fetched successfully");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel<PaginatedResponse<Reward>>.Failure($"Failed to fetch rewards: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel<PaginatedResponse<Reward>>.Failure($"Error fetching rewards: {ex.Message}");
        }
    }

    public async Task<ResponseModel<RewardDetailsModel>> GetRewardDetailsAsync(Guid systemId, Guid rewardId)
    {
        try
        {
            var response = await _http.GetAsync($"api/v1/systems/{systemId}/rewards/{rewardId}");

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<RewardDetailsModel>();
                return ResponseModel<RewardDetailsModel>.Success(result!, "Reward details fetched successfully");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel<RewardDetailsModel>.Failure($"Failed to fetch reward details: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel<RewardDetailsModel>.Failure($"Error fetching reward details: {ex.Message}");
        }
    }

    public async Task<ResponseModel> UpdateRewardAsync(Guid systemId, Guid rewardId, UpdateRewardModel model)
    {
        try
        {
            var request = new
            {
                RewardId = rewardId,
                StockCount = model.StockCount,
                PointCost = model.PointCost
            };

            var response = await _http.PutAsJsonAsync($"api/v1/systems/{systemId}/rewards/{rewardId}", request);

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("Reward updated successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to update reward: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error updating reward: {ex.Message}");
        }
    }

    public async Task<ResponseModel> DeleteRewardAsync(Guid systemId, Guid rewardId)
    {
        try
        {
            var response = await _http.DeleteAsync($"api/v1/systems/{systemId}/rewards/{rewardId}");

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("Reward deleted successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to delete reward: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error deleting reward: {ex.Message}");
        }
    }

    public async Task<ResponseModel> ActivateRewardAsync(Guid systemId, Guid rewardId)
    {
        try
        {
            var response = await _http.PatchAsync($"api/v1/systems/{systemId}/rewards/{rewardId}/activate", null);

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("Reward activated successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to activate reward: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error activating reward: {ex.Message}");
        }
    }

    public async Task<ResponseModel> DeactivateRewardAsync(Guid systemId, Guid rewardId)
    {
        try
        {
            var response = await _http.PatchAsync($"api/v1/systems/{systemId}/rewards/{rewardId}/deactivate", null);

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("Reward deactivated successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to deactivate reward: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error deactivating reward: {ex.Message}");
        }
    }

    // Systems
    public async Task<ResponseModel> CreateSystemAsync(CreateSystemModel request)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/v1/systems", request);

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("System created successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to create system: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error creating system: {ex.Message}");
        }
    }

    public async Task<ResponseModel<PaginatedResponse<SystemDto>>> GetSystemsAsync(GetSystemsModel model)
    {
        try
        {
            var query = $"?currentPage={model.Page}&pageSize={model.Size}";
            if (!string.IsNullOrWhiteSpace(model.SearchTerm))
            {
                query += $"&searchTerm={Uri.EscapeDataString(model.SearchTerm)}";
            }

            var response = await _http.GetAsync($"api/v1/systems{query}");

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<SystemDto>>();
                return ResponseModel<PaginatedResponse<SystemDto>>.Success(result!, "Systems fetched successfully");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel<PaginatedResponse<SystemDto>>.Failure($"Failed to fetch systems: {errorContent}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return ResponseModel<PaginatedResponse<SystemDto>>.Failure($"Error fetching systems: {ex.Message}");
        }
    }

    public async Task<ResponseModel<SystemDetailsModel>> GetSystemDetailsAsync(Guid systemId)
    {
        try
        {
            var response = await _http.GetAsync($"api/v1/systems/{systemId}");

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<SystemDetailsModel>();
                return ResponseModel<SystemDetailsModel>.Success(result!, "System details fetched successfully");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel<SystemDetailsModel>.Failure($"Failed to fetch system details: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel<SystemDetailsModel>.Failure($"Error fetching system details: {ex.Message}");
        }
    }

    public async Task<ResponseModel> UpdateSystemAsync(Guid systemId, UpdateSystemModel model)
    {
        try
        {
            var request = new
            {
                SystemId = systemId,
                Name = model.Name,
                Description = model.Description
            };

            var response = await _http.PatchAsJsonAsync($"api/v1/systems/{systemId}", request);

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("System updated successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to update system: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error updating system: {ex.Message}");
        }
    }

    public async Task<ResponseModel> DeleteSystemAsync(Guid systemId)
    {
        try
        {
            var response = await _http.DeleteAsync($"api/v1/systems/{systemId}");

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("System deleted successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to delete system: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error deleting system: {ex.Message}");
        }
    }

    public async Task<ResponseModel> ActivateSystemAsync(Guid systemId)
    {
        try
        {
            var response = await _http.PatchAsync($"api/v1/systems/{systemId}/activate", null);

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("System activated successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to activate system: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error activating system: {ex.Message}");
        }
    }

    public async Task<ResponseModel> DeactivateSystemAsync(Guid systemId)
    {
        try
        {
            var response = await _http.PatchAsync($"api/v1/systems/{systemId}/deactivate", null);

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("System deactivated successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to deactivate system: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error deactivating system: {ex.Message}");
        }
    }

    // Accounts
    public async Task<ResponseModel> CreateAccountAsync(CreateAccountModel request)
    {
        try
        {
            var response = await _http.PostAsJsonAsync($"api/v1/systems/{request.SystemId}/accounts", request);

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("Account created successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to create account: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error creating account: {ex.Message}");
        }
    }

    public async Task<ResponseModel<PaginatedResponse<Account>>> GetAccountsAsync(GetAccountsModel model)
    {
        try
        {
            var query = $"?page={model.Page}&size={model.Size}";
            if (!string.IsNullOrWhiteSpace(model.SearchTerm))
            {
                query += $"&searchTerm={Uri.EscapeDataString(model.SearchTerm)}";
            }

            var response = await _http.GetAsync($"api/v1/systems/{model.SystemId}/accounts{query}");

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<Account>>();
                return ResponseModel<PaginatedResponse<Account>>.Success(result!, "Accounts fetched successfully");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel<PaginatedResponse<Account>>.Failure($"Failed to fetch accounts: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel<PaginatedResponse<Account>>.Failure($"Error fetching accounts: {ex.Message}");
        }
    }

    public async Task<ResponseModel<AccountDetailsModel>> GetAccountDetailsAsync(Guid systemId, Guid accountId)
    {
        try
        {
            var response = await _http.GetAsync($"api/v1/systems/{systemId}/accounts/{accountId}");

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<AccountDetailsModel>();
                return ResponseModel<AccountDetailsModel>.Success(result!, "Account details fetched successfully");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel<AccountDetailsModel>.Failure($"Failed to fetch account details: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel<AccountDetailsModel>.Failure($"Error fetching account details: {ex.Message}");
        }
    }

    public async Task<ResponseModel> DeleteAccountAsync(Guid systemId, Guid accountId)
    {
        try
        {
            var response = await _http.DeleteAsync($"api/v1/systems/{systemId}/accounts/{accountId}");

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("Account deleted successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to delete account: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error deleting account: {ex.Message}");
        }
    }

    public async Task<ResponseModel> ActivateAccountAsync(Guid systemId, Guid accountId)
    {
        try
        {
            var response = await _http.PatchAsync($"api/v1/systems/{systemId}/accounts/{accountId}/activate", null);

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("Account activated successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to activate account: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error activating account: {ex.Message}");
        }
    }

    public async Task<ResponseModel> DeactivateAccountAsync(Guid systemId, Guid accountId)
    {
        try
        {
            var response = await _http.PatchAsync($"api/v1/systems/{systemId}/accounts/{accountId}/deactivate", null);

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("Account deactivated successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to deactivate account: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error deactivating account: {ex.Message}");
        }
    }

    // Redemptions
    public async Task<ResponseModel<PaginatedResponse<RedemptionDto>>> GetRedemptionsAsync(GetRedemptionsModel model)
    {
        try
        {
            var query = $"?page={model.Page}&size={model.Size}";
            if (model.SystemId.HasValue)
            {
                query += $"&systemId={model.SystemId}";
            }
            if (model.AccountId.HasValue)
            {
                query += $"&accountId={model.AccountId}";
            }
            if (!string.IsNullOrWhiteSpace(model.Status))
            {
                query += $"&status={Uri.EscapeDataString(model.Status)}";
            }
            if (!string.IsNullOrWhiteSpace(model.SearchTerm))
            {
                query += $"&searchTerm={Uri.EscapeDataString(model.SearchTerm)}";
            }

            var systemId = model.SystemId ?? Guid.Empty;
            var response = await _http.GetAsync($"api/v1/systems/{systemId}/redemptions{query}");

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<RedemptionDto>>();
                return ResponseModel<PaginatedResponse<RedemptionDto>>.Success(result!, "Redemptions fetched successfully");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel<PaginatedResponse<RedemptionDto>>.Failure($"Failed to fetch redemptions: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel<PaginatedResponse<RedemptionDto>>.Failure($"Error fetching redemptions: {ex.Message}");
        }
    }

    public async Task<ResponseModel<RedemptionDetailsModel>> GetRedemptionDetailsAsync(Guid systemId, Guid redemptionId)
    {
        try
        {
            var response = await _http.GetAsync($"api/v1/systems/{systemId}/redemptions/{redemptionId}");

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<RedemptionDetailsModel>();
                return ResponseModel<RedemptionDetailsModel>.Success(result!, "Redemption details fetched successfully");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel<RedemptionDetailsModel>.Failure($"Failed to fetch redemption details: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel<RedemptionDetailsModel>.Failure($"Error fetching redemption details: {ex.Message}");
        }
    }

    public async Task<ResponseModel> ApproveRedemptionAsync(Guid systemId, Guid redemptionId)
    {
        try
        {
            var response = await _http.PatchAsync($"api/v1/systems/{systemId}/redemptions/{redemptionId}/status/approve", null);

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("Redemption approved successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to approve redemption: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error approving redemption: {ex.Message}");
        }
    }

    public async Task<ResponseModel> RejectRedemptionAsync(Guid systemId, Guid redemptionId)
    {
        try
        {
            var response = await _http.PatchAsync($"api/v1/systems/{systemId}/redemptions/{redemptionId}/status/reject", null);

            if (response.IsSuccessStatusCode)
            {
                return ResponseModel.Success("Redemption rejected successfully.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return ResponseModel.Failure($"Failed to reject redemption: {errorContent}");
        }
        catch (Exception ex)
        {
            return ResponseModel.Failure($"Error rejecting redemption: {ex.Message}");
        }
    }
}
