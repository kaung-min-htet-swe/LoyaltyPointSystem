using System;

namespace LoyaltyPointSystem.Frontend.Features.Accounts.Models;

public class Account
{
    public Guid Id { get; set; }
    public string ExternalUserId { get; set; } = string.Empty;
    public Guid SystemId { get; set; }
    public int TotalPoints { get; set; }
    public int LifetimePoints { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
}
