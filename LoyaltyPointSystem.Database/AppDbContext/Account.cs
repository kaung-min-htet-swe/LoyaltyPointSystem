using System;
using System.Collections.Generic;

namespace LoyaltyPointSystem.Database.AppDbContext;

public partial class Account
{
    public Guid Id { get; set; }

    public string ExternalUserId { get; set; } = null!;

    public int TotalPoints { get; set; }

    public int LifetimePoints { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public DateTimeOffset? DeletedAt { get; set; }

    public Guid? SystemId { get; set; }

    public virtual ICollection<Redemption> Redemptions { get; set; } = new List<Redemption>();

    public virtual System? System { get; set; }
}
