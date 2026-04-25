namespace LoyaltyPointSystem.Frontend.Features.Rules.Models;

public enum CalcType
{
    Ratio,
    Fixed
}

public class CreateRuleModel
{
    public Guid SystemId { get; set; }
    public string EventKey { get; set; } = string.Empty;
    public CalcType CalcType { get; set; }
    public decimal RuleValue { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }
}