using System;
using System.Collections.Generic;

namespace LoyaltyPointSystem.Database.AppDbContext;

public partial class RewardItem
{
    public Guid Id { get; set; }

    public string ItemId { get; set; } = null!;

    public string ItemName { get; set; } = null!;

    public string ItemCategory { get; set; } = null!;

    public string RewardType { get; set; } = null!;

    public int StockCount { get; set; }

    public int PointCost { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public DateTimeOffset? DeletedAt { get; set; }

    public bool IsActive { get; set; }

    public string? Description { get; set; }

    public Guid? SystemId { get; set; }

    public virtual ICollection<Redemption> Redemptions { get; set; } = new List<Redemption>();

    public virtual System? System { get; set; }
}
