using Microsoft.EntityFrameworkCore;
using LoyaltyPointSystem.Database.AppDbContext;
using LoyaltyPointSystem.Shared.Pagination;
using LoyaltyPointSystem.Shared.Result;

namespace LoyaltyPointSystem.Backend.Features.Rewards.V1;

public class RewardService : IRewardService
{
    private readonly AppDbContext _db;

    public RewardService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<CreateRewardResponse>> CreateRewardAsync(CreateRewardRequest request)
    {
        var isSystemExist = await _db.Systems.AnyAsync(s => s.Id == request.SystemId);
        if (!isSystemExist)
            return Result<CreateRewardResponse>.Failure(
                RewardErrors.NotFound($"System not found"));

        var isRewardExist = await _db.RewardItems.AnyAsync(r => r.ItemId == request.ItemId);
        if (isRewardExist)
            return Result<CreateRewardResponse>.Failure(
                RewardErrors.Conflict($"Reward with ItemId: {request.ItemId} already exists"));

        var entity = new RewardItem
        {
            ItemId = request.ItemId,
            ItemName = request.ItemName,
            ItemCategory = request.ItemCategory,
            RewardType = request.RewardType,
            StockCount = request.StockCount,
            PointCost = request.PointCost,
            IsActive = true,
            SystemId = request.SystemId,
        };

        await _db.RewardItems.AddAsync(entity);
        await _db.SaveChangesAsync();

        return Result<CreateRewardResponse>.Success(new CreateRewardResponse { Id = entity.Id });
    }

    public async Task<Result<PagedResult<RewardDto>>> GetRewardsAsync(GetRewardsRequest request)
    {
        var query = _db.RewardItems.Where(r => r.SystemId == request.SystemId);

        if (request.RewardType != null) query = query.Where(r => r.RewardType == request.RewardType);
        if (request.ItemCategory != null) query = query.Where(r => r.ItemCategory == request.ItemCategory);
        if (request.Active.HasValue) query = query.Where(r => request.Active.Value);

        if (request.SearchTerm != null)
            query = query.Where(r => r.ItemName.Contains(request.SearchTerm));

        var count = await query.CountAsync();

        var skip = (request.Page - 1) * request.Size;
        var take = request.Size;
        var rewards = await query
            .Skip(skip)
            .Take(take)
            .Select(r => new RewardDto
            {
                Id = r.Id,
                RewardType = r.RewardType,
                IsActive = r.IsActive,
                Description = r.Description ?? "",
                PointCost = r.PointCost,
                StockCount = r.StockCount,
            })
            .ToListAsync();

        return Result<PagedResult<RewardDto>>.Success(new PagedResult<RewardDto>(rewards, count, request.Page,
            request.Size));
    }

    public async Task<Result<RewardDetails>> GetRewardByIdAsync(GetRewardByIdRequest request)
    {
        var rewardDetails = await _db.RewardItems
            .Where(r => r.Id == request.RewardId)
            .Select(r => new RewardDetails
            {
                Id = r.Id,
                ItemId = r.ItemId,
                ItemName = r.ItemName,
                ItemCategory = r.ItemCategory,
                RewardType = r.RewardType,
                StockCount = r.StockCount,
                PointCost = r.PointCost,
                IsActive = r.IsActive,
                Description = r.Description ?? "",
                CreatedAt = r.CreatedAt,
            })
            .FirstOrDefaultAsync();

        if (rewardDetails == null)
            return Result<RewardDetails>.Failure(
                RewardErrors.NotFound($"Reward with Id: {request.RewardId} not found"));

        return Result<RewardDetails>.Success(rewardDetails);
    }

    public Task<Result> UpdateRewardAsync(UpdateRewardRequest request)
    {
        return UpdateRewardAsync(request.RewardId, Processor);

        void Processor(RewardItem entity)
        {
            entity.StockCount = request.StockCount;
            entity.PointCost = request.PointCost;
            entity.UpdatedAt = DateTimeOffset.Now;
        }
    }

    public async Task<Result> DeleteRewardAsync(DeleteRewardRequest request)
    {
        var entity = await _db.RewardItems.AsTracking().FirstOrDefaultAsync(r => r.Id == request.RewardId);
        if (entity == null)
            return Result.Failure(RewardErrors.NotFound($"Reward with Id: {request.RewardId} not found"));

        entity.DeletedAt = DateTimeOffset.Now;
        entity.UpdatedAt = DateTimeOffset.Now;

        await _db.SaveChangesAsync();
        return Result.Success();
    }

    public Task<Result> ActivateRewardAsync(DeOrActivateRewardRequest request)
    {
        return UpdateRewardAsync(request.RewardId, Processor);

        void Processor(RewardItem entity)
        {
            entity.IsActive = true;
        }
    }

    public Task<Result> DeactivateRewardAsync(DeOrActivateRewardRequest request)
    {
        return UpdateRewardAsync(request.RewardId, Processor);

        void Processor(RewardItem entity)
        {
            entity.IsActive = false;
        }
    }

    private async Task<Result> UpdateRewardAsync(Guid rewardId, Action<RewardItem> processor)
    {
        var entity = await _db.RewardItems.AsTracking().FirstOrDefaultAsync(r => r.Id == rewardId);
        if (entity == null)
            return Result.Failure(RewardErrors.NotFound($"Reward with Id: {rewardId} not found"));

        processor(entity);
        entity.UpdatedAt = DateTimeOffset.Now;

        await _db.SaveChangesAsync();

        return Result.Success();
    }
}