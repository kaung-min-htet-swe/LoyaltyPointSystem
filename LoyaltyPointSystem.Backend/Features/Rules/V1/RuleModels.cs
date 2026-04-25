using LoyaltyPointSystem.Shared.Pagination;

namespace LoyaltyPointSystem.Backend.Features.Rules.V1;

public enum CalcType
{
    Ratio,
    Fixed
}

public class RuleDto
{
    public Guid Id { get; set; }
    public string EventKey { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }
}

public class RuleDetails
{
    public Guid Id { get; set; }
    public Guid SystemId { get; set; }
    public string SystemName { get; set; } = string.Empty;
    public string EventKey { get; set; } = string.Empty;
    public string CalcType { get; set; } = string.Empty;
    public decimal RuleValue { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }
}

public class CreateRuleRequest
{
    public string SystemCode { get; set; } = string.Empty;
    public string EventKey { get; set; } = string.Empty;
    public CalcType CalcType { get; set; }
    public decimal RuleValue { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }
}

public class CreateRuleResponse
{
    public Guid Id { get; set; }
}

public class GetRulesRequest : PaginationRequest
{
    public Guid SystemId { get; set; }
    public string? EventKey { get; set; }
    public string? SearchTerm { get; set; }
    public bool IsActive { get; set; }
}

public class GetRuleByIdRequest
{
    public required Guid RuleId { get; set; }
}

public class SetExpirationRequest
{
    public Guid RuleId { get; set; }
    public DateTimeOffset ExpiryDate { get; set; }
}

public class DeOrActivateRuleRequest
{
    public required Guid RuleId { get; set; }
}

public class DeleteRuleRequest
{
    public required Guid RuleId { get; set; }
}