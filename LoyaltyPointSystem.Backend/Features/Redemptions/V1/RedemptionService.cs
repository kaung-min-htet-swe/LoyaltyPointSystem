using Microsoft.EntityFrameworkCore;
using LoyaltyPointSystem.Database.AppDbContext;
using LoyaltyPointSystem.Shared.errors;
using LoyaltyPointSystem.Shared.Result;

namespace LoyaltyPointSystem.Backend.Features.Redemptions.V1;

public class RedemptionService : IRedemptionService
{
    private readonly AppDbContext _db;

    public RedemptionService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<CreateRedemptionResponse>> CreateRedemptionAsync(CreateRedemptionRequest request)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var account = await _db.Accounts.AsTracking()
                .FirstOrDefaultAsync(a => a.Id == request.AccountId);
            if (account == null)
                return Result<CreateRedemptionResponse>.Failure(AppError.NotFound("Account.NotFound",
                    $"Account with Id {request.AccountId} not found"));

            var reward = await _db.RewardItems.AsTracking()
                .FirstOrDefaultAsync(r => r.Id == request.RewardId);
            if (reward == null)
                return Result<CreateRedemptionResponse>.Failure(AppError.NotFound("Reward.NotFound",
                    $"Reward with Id {request.RewardId} not found"));

            if (!reward.IsActive)
                return Result<CreateRedemptionResponse>.Failure(AppError.Validation("Reward.Inactive",
                    "Reward is currently inactive"));

            if (reward.StockCount <= 0)
                return Result<CreateRedemptionResponse>.Failure(RedemptionErrors.OutOfStock("Reward is out of stock"));

            if (account.TotalPoints < reward.PointCost)
                return Result<CreateRedemptionResponse>.Failure(RedemptionErrors.InsufficientPoints(
                    $"Insufficient points. Required: {reward.PointCost}, Available: {account.TotalPoints}"));

            account.TotalPoints -= reward.PointCost;
            account.UpdatedAt = DateTimeOffset.Now;

            reward.StockCount -= 1;
            reward.UpdatedAt = DateTimeOffset.Now;

            var redemption = new Redemption
            {
                Id = Guid.NewGuid(),
                SystemId = request.SystemId,
                AccountId = request.AccountId,
                RewardId = request.RewardId,
                PointsSpent = reward.PointCost,
                Status = nameof(RedemptionStatus.Pending),
                RewardType = reward.RewardType,
                ExternalUserId = account.ExternalUserId,
                CreatedAt = DateTimeOffset.Now,
                UpdatedAt = DateTimeOffset.Now
            };

            await _db.Redemptions.AddAsync(redemption);

            // var history = new RedemptionStatusHistory
            // {
            //     Id = Guid.NewGuid(),
            //     RedemptionId = redemption.Id,
            //     SystemId = request.SystemId,
            //     OldStatus = null,
            //     NewStatus = "PENDING",
            //     ChangedBy = "System",
            //     ChangeReason = "Initial redemption creation",
            //     CreatedAt = DateTimeOffset.Now
            // };
            //
            // await _db.RedemptionStatusHistories.AddAsync(history);

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return Result<CreateRedemptionResponse>.Success(new CreateRedemptionResponse { Id = redemption.Id });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Console.WriteLine(ex);
            return Result<CreateRedemptionResponse>.Failure(AppError.SystemError("Redemption.Error",
                "An error occurred while processing the redemption"));
        }
    }

    public async Task<Result<PagedResult<RedemptionDto>>> GetRedemptionsAsync(GetRedemptionsRequest request)
    {
        var query = _db.Redemptions.AsNoTracking().Where(r => r.SystemId == request.SystemId);

        if (request.AccountId.HasValue)
            query = query.Where(r => r.AccountId == request.AccountId.Value);

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = request.Status == "History"
                ? query.Where(r => r.Status != nameof(RedemptionStatus.Pending))
                : query.Where(r => r.Status == request.Status);
        }

        var count = await query.CountAsync();
        var skip = (request.Page - 1) * request.Size;
        var take = request.Size;

        var redemptions = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip(skip)
            .Take(take)
            .Select(r => new RedemptionDto
            {
                Id = r.Id,
                PointsSpent = r.PointsSpent,
                Status = r.Status,
                RewardType = r.RewardType,
                ExternalUserId = r.ExternalUserId,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

        return Result<PagedResult<RedemptionDto>>.Success(
            new PagedResult<RedemptionDto>(redemptions, count, request.Page, request.Size));
    }

    public Task<Result<PagedResult<RedemptionDto>>> GetPendingRedemptionsAsync(GetRedemptionsRequest request)
    {
        request.Status = nameof(RedemptionStatus.Pending);
        return GetRedemptionsAsync(request);
    }

    public Task<Result<PagedResult<RedemptionDto>>> GetRedemptionHistoriesAsync(GetRedemptionsRequest request)
    {
        request.Status = "History";
        return GetRedemptionsAsync(request);
    }

    public async Task<Result<RedemptionDetailsDto>> GetRedemptionByIdAsync(Guid id)
    {
        var redemption = await _db.Redemptions
            .Include(r => r.Reward)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (redemption == null)
            return Result<RedemptionDetailsDto>.Failure(
                RedemptionErrors.NotFound($"Redemption with Id {id} not found"));

        var details = new RedemptionDetailsDto
        {
            Id = redemption.Id,
            SystemId = redemption.SystemId,
            AccountId = redemption.AccountId,
            RewardId = redemption.RewardId,
            PointsSpent = redemption.PointsSpent,
            Status = redemption.Status,
            RewardType = redemption.RewardType,
            ExternalUserId = redemption.ExternalUserId,
            CreatedAt = redemption.CreatedAt,
            RewardItemName = redemption.Reward.ItemName,
        };

        return Result<RedemptionDetailsDto>.Success(details);
    }

    private async Task<Result> UpdateRedemptionStatusAsync(
        Guid redemptionId,
        Func<Redemption, (Result, bool)> processor)
    {
        var redemption = await _db.Redemptions.AsTracking()
            .FirstOrDefaultAsync(r => r.Id == redemptionId);

        if (redemption == null)
            return Result.Failure(RedemptionErrors.NotFound($"Redemption with Id {redemptionId} not found"));

        var (result, ok) = processor(redemption);
        if (!ok) return result;

        // var history = new RedemptionStatusHistory
        // {
        //     Id = Guid.NewGuid(),
        //     RedemptionId = redemption.Id,
        //     SystemId = redemption.SystemId,
        //     OldStatus = oldStatus,
        //     NewStatus = request.NewStatus,
        //     ChangedBy = request.ChangedBy ?? "User",
        //     ChangeReason = request.ChangeReason,
        //     CreatedAt = DateTimeOffset.Now
        // };
        //
        // await _db.RedemptionStatusHistories.AddAsync(history);

        redemption.UpdatedAt = DateTimeOffset.Now;
        await _db.SaveChangesAsync();

        return Result.Success();
    }

    public Task<Result> ApproveRedemptionAsync(UpdateRedemptionStatusRequest request)
    {
        return UpdateRedemptionStatusAsync(request.RedemptionId, redemption =>
        {
            if (redemption.Status != "PENDING")
                return (Result.Failure(RedemptionErrors.InvalidStatus(
                    $"Only PENDING redemptions can be approved. Current status: {redemption.Status}")), false);

            redemption.Status = nameof(RedemptionStatus.Approved);
            return (Result.Success(), true);
        });
    }

    public Task<Result> RejectRedemptionAsync(UpdateRedemptionStatusRequest request)
    {
        return UpdateRedemptionStatusAsync(request.RedemptionId, redemption =>
        {
            if (redemption.Status != "PENDING")
                return (Result.Failure(RedemptionErrors.InvalidStatus(
                    $"Only PENDING redemptions can be approved. Current status: {redemption.Status}")), false);

            redemption.Status = nameof(RedemptionStatus.Rejected);
            return (Result.Success(), true);
        });
    }
}