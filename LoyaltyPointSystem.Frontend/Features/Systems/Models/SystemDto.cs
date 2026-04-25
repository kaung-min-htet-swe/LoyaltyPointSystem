using System;

namespace LoyaltyPointSystem.Frontend.Features.Systems.Models;

public class SystemDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SystemCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime DeletedAt { get; set; }
}
