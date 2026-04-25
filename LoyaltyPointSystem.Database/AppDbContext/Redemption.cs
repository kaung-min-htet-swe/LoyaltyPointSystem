using System;
using System.Collections.Generic;

namespace LoyaltyPointSystem.Database.AppDbContext;

public partial class Redemption
{
    public Guid Id { get; set; }

    public Guid SystemId { get; set; }

    public Guid AccountId { get; set; }

    public Guid RewardId { get; set; }

    public int PointsSpent { get; set; }

    public string Status { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public DateTimeOffset? DeletedAt { get; set; }

    public string? RewardType { get; set; }

    public string? ExternalUserId { get; set; }

    public virtual Account Account { get; set; } = null!;

    public virtual ICollection<RedemptionStatusHistory> RedemptionStatusHistories { get; set; } = new List<RedemptionStatusHistory>();

    public virtual RewardItem Reward { get; set; } = null!;

    public virtual System System { get; set; } = null!;
}
