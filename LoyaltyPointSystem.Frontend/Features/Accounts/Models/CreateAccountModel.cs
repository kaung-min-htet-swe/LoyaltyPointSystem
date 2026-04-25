using System;

namespace LoyaltyPointSystem.Frontend.Features.Accounts.Models;

public class CreateAccountModel
{
    public string ExternalUserId { get; set; } = string.Empty;
    public Guid SystemId { get; set; }
}
