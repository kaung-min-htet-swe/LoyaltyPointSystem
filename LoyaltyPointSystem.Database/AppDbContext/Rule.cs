using System;
using System.Collections.Generic;

namespace LoyaltyPointSystem.Database.AppDbContext;

public partial class Rule
{
    public Guid Id { get; set; }

    public Guid SystemId { get; set; }

    public string EventKey { get; set; } = null!;

    public string CalcType { get; set; } = null!;

    public decimal RuleValue { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset? ExpiresAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public DateTimeOffset? DeletedAt { get; set; }

    public virtual System System { get; set; } = null!;
}
