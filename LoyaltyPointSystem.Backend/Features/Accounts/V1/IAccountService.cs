using LoyaltyPointSystem.Shared.Result;

namespace LoyaltyPointSystem.Backend.Features.Accounts.V1;

public interface IAccountService
{
    Task<Result<CreateAccountResponse>> CreateAccountAsync(CreateAccountRequest request);
    Task<Result<PagedResult<AccountDto>>> GetAccountsAsync(GetAccountsRequest request);
    Task<Result<AccountDetails>> GetAccountByIdAsync(Guid id);
    Task<Result> ActivateAccountAsync(DeOrActivateAccountRequest request);
    Task<Result> DeactivateAccountAsync(DeOrActivateAccountRequest request);
    Task<Result> DeleteAccountAsync(DeleteAccountRequest request);
}
