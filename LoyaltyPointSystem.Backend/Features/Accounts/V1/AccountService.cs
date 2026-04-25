using LoyaltyPointSystem.Database.AppDbContext;
using LoyaltyPointSystem.Shared.Result;
using Microsoft.EntityFrameworkCore;

namespace LoyaltyPointSystem.Backend.Features.Accounts.V1;

public class AccountService : IAccountService
{
    private readonly AppDbContext _db;

    public AccountService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<CreateAccountResponse>> CreateAccountAsync(CreateAccountRequest request)
    {
        var isAccountExist = await _db.Accounts.AnyAsync(a => a.ExternalUserId == request.ExternalUserId);
        if (isAccountExist)
            return Result<CreateAccountResponse>.Failure(
                AccountErrors.Conflict($"Account with ExternalUserId {request.ExternalUserId} already exists"));

        var accountEntity = new Account
        {
            Id = Guid.NewGuid(),
            ExternalUserId = request.ExternalUserId,
            SystemId = request.SystemId,
            TotalPoints = 0,
            LifetimePoints = 0,
            IsActive = true,
            CreatedAt = DateTimeOffset.Now
        };

        await _db.Accounts.AddAsync(accountEntity);
        await _db.SaveChangesAsync();

        return Result<CreateAccountResponse>.Success(new CreateAccountResponse { Id = accountEntity.Id });
    }

    public async Task<Result<PagedResult<AccountDto>>> GetAccountsAsync(GetAccountsRequest request)
    {
        var query = _db.Accounts.AsNoTracking().Where(a => a.SystemId == request.SystemId);

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            query = query.Where(a => a.ExternalUserId.Contains(request.SearchTerm));

        var count = await query.CountAsync();
        var skip = (request.Page - 1) * request.Size;
        var take = request.Size;

        var accounts = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip(skip)
            .Take(take)
            .Select(a => new AccountDto
            {
                Id = a.Id,
                ExternalUserId = a.ExternalUserId,
                TotalPoints = a.TotalPoints,
                IsActive = a.IsActive,
                CreatedAt = a.CreatedAt
            })
            .ToListAsync();

        return Result<PagedResult<AccountDto>>.Success(new PagedResult<AccountDto>(accounts, count, request.Page,
            request.Size));
    }

    public async Task<Result<AccountDetails>> GetAccountByIdAsync(Guid id)
    {
        var account = await _db.Accounts
            .AsNoTracking()
            .Where(a => a.Id == id && a.DeletedAt == null)
            .Select(a => new AccountDetails
            {
                Id = a.Id,
                ExternalUserId = a.ExternalUserId,
                TotalPoints = a.TotalPoints,
                LifetimePoints = a.LifetimePoints,
                IsActive = a.IsActive,
                SystemId = a.SystemId,
                CreatedAt = a.CreatedAt
            })
            .FirstOrDefaultAsync();

        return account == null
            ? Result<AccountDetails>.Failure(AccountErrors.NotFound($"Account with Id: {id} not found"))
            : Result<AccountDetails>.Success(account);
    }

    public Task<Result> ActivateAccountAsync(DeOrActivateAccountRequest request)
    {
        return UpdateAccountInternalAsync(request.AccountId, a => a.IsActive = true);
    }

    public Task<Result> DeactivateAccountAsync(DeOrActivateAccountRequest request)
    {
        return UpdateAccountInternalAsync(request.AccountId, a => a.IsActive = false);
    }

    public Task<Result> DeleteAccountAsync(DeleteAccountRequest request)
    {
        return UpdateAccountInternalAsync(request.AccountId, a => a.DeletedAt = DateTimeOffset.Now);
    }

    private async Task<Result> UpdateAccountInternalAsync(Guid id, Action<Account> processor)
    {
        var accountEntity = await _db.Accounts.AsTracking().FirstOrDefaultAsync(a => a.Id == id && a.DeletedAt == null);
        if (accountEntity == null)
            return Result.Failure(AccountErrors.NotFound($"Account with Id: {id} not found"));

        processor(accountEntity);
        accountEntity.UpdatedAt = DateTimeOffset.Now;

        await _db.SaveChangesAsync();
        return Result.Success();
    }
}