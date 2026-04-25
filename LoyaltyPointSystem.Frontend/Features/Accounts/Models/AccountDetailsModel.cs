using System;

namespace LoyaltyPointSystem.Frontend.Features.Accounts.Models;

public class AccountDetailsModel
{
    public Guid Id { get; set; }
    public string ExternalUserId { get; set; } = string.Empty;
    public int TotalPoints { get; set; }
    public int LifetimePoints { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
