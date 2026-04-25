namespace LoyaltyPointSystem.Frontend.Features.Rules.Models;

public class RuleDetailsModel
{
    public Guid Id { get; set; }
    public Guid SystemId { get; set; }
    public string EventKey { get; set; } = string.Empty;
    public string CalcType { get; set; } = string.Empty;
    public decimal RuleValue { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
}
