using System;
using System.Collections.Generic;

namespace LoyaltyPointSystem.Database.AppDbContext;

public partial class RedemptionStatusHistory
{
    public Guid Id { get; set; }

    public Guid RedemptionId { get; set; }

    public Guid SystemId { get; set; }

    public string? OldStatus { get; set; }

    public string NewStatus { get; set; } = null!;

    public string? ChangedBy { get; set; }

    public string? ChangeReason { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public virtual Redemption Redemption { get; set; } = null!;

    public virtual System System { get; set; } = null!;
}
