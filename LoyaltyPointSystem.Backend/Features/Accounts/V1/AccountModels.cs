using LoyaltyPointSystem.Shared.Pagination;

namespace LoyaltyPointSystem.Backend.Features.Accounts.V1;

public class AccountDto
{
    public Guid Id { get; set; }
    public string ExternalUserId { get; set; } = string.Empty;
    public int TotalPoints { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class AccountDetails : AccountDto
{
    public int LifetimePoints { get; set; }
    public Guid? SystemId { get; set; }
}

public class CreateAccountRequest
{
    public string ExternalUserId { get; set; } = string.Empty;
    public Guid SystemId { get; set; }
}

public class CreateAccountResponse
{
    public Guid Id { get; set; }
}

public class GetAccountsRequest : PaginationRequest
{
    public Guid SystemId { get; set; }
    public string? SearchTerm { get; set; }
}

public class DeOrActivateAccountRequest
{
    public required Guid AccountId { get; set; }
}

public class DeleteAccountRequest
{
    public required Guid AccountId { get; set; }
}
