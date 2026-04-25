using System;
using System.Collections.Generic;

namespace LoyaltyPointSystem.Database.AppDbContext;

public partial class System
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string SystemCode { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public DateTimeOffset? DeletedAt { get; set; }

    public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();

    public virtual ICollection<RedemptionStatusHistory> RedemptionStatusHistories { get; set; } = new List<RedemptionStatusHistory>();

    public virtual ICollection<Redemption> Redemptions { get; set; } = new List<Redemption>();

    public virtual ICollection<RewardItem> RewardItems { get; set; } = new List<RewardItem>();

    public virtual ICollection<Rule> Rules { get; set; } = new List<Rule>();
}
