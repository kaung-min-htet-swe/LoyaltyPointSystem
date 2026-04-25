using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using LoyaltyPointSystem.Database.AppDbContext;
using LoyaltyPointSystem.Shared.Result;

namespace LoyaltyPointSystem.Backend.Features.Rules.V1;

public class RuleService : IRuleService
{
    private readonly AppDbContext _db;

    public RuleService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<CreateRuleResponse>> CreateRuleAsync(CreateRuleRequest request)
    {
        var systemCode = request.SystemCode;
        var eventKey = request.EventKey;

        var systemEntity = await _db.Systems.FirstOrDefaultAsync(s => s.SystemCode == systemCode);
        if (systemEntity == null)
            return Result<CreateRuleResponse>
                .Failure(RuleErrors.NotFound($"Not found system code {systemCode}"));

        var isRuleExist = await _db.Rules.AnyAsync(CheckSystemIdAndEventKeyAreSame(systemEntity.Id, eventKey));
        if (isRuleExist)
            return Result<CreateRuleResponse>
                .Failure(RuleErrors.Conflict(
                    $"Rule with SystemId: {systemCode} and EventKey: {eventKey} already exists"));

        if (request.CalcType == CalcType.Fixed)
        {
            request.RuleValue = 1;
        }

        var ruleEntity = new Rule
        {
            EventKey = request.EventKey,
            SystemId = systemEntity.Id,
            CalcType = MappingCalcType(request.CalcType),
            RuleValue = request.RuleValue,
            ExpiresAt = request.ExpiresAt,
            IsActive = true,
        };

        await _db.Rules.AddAsync(ruleEntity);
        await _db.SaveChangesAsync();

        return Result<CreateRuleResponse>.Success(new CreateRuleResponse { Id = ruleEntity.Id });
    }

    public async Task<Result<PagedResult<RuleDto>>> GetRulesAsync(GetRulesRequest request)
    {
        var query = _db.Rules.Where(r => r.SystemId == request.SystemId).AsQueryable();

        if (request.EventKey != null) query = query.Where(r => r.EventKey == request.EventKey);
        if (request.SearchTerm != null) query = query.Where((r => r.EventKey.Contains(request.SearchTerm)));
        if (request.IsActive) query = query.Where(r => r.IsActive);

        var count = query.Count();

        var skip = (request.Page - 1) * request.Size;
        var take = request.Size;
        var rules = await query
            .Skip(skip)
            .Take(take)
            .Select(r => new RuleDto
            {
                Id = r.Id,
                EventKey = r.EventKey,
                IsActive = r.IsActive,
                ExpiresAt = r.ExpiresAt
            })
            .ToListAsync();

        return Result<PagedResult<RuleDto>>.Success(new PagedResult<RuleDto>(rules, count, request.Page, request.Size));
    }

    public Task<Result<RuleDetails>> GetRuleByIdAsync(GetRuleByIdRequest request)
    {
        return _db.Rules
            .Where(r => r.Id == request.RuleId)
            .Select(r => new RuleDetails
            {
                Id = r.Id,
                EventKey = r.EventKey,
                SystemId = r.SystemId,
                SystemName = r.System.Name,
                CalcType = r.CalcType,
                RuleValue = r.RuleValue,
                IsActive = r.IsActive,
                ExpiresAt = r.ExpiresAt
            })
            .FirstOrDefaultAsync()
            .ContinueWith(task =>
            {
                var ruleDetails = task.Result;
                if (ruleDetails == null)
                    return Result<RuleDetails>.Failure(
                        RuleErrors.NotFound($"Rule with Id: {request.RuleId} not found"));

                return Result<RuleDetails>.Success(ruleDetails);
            });
    }

    public Task<Result> SetExpirationAsync(SetExpirationRequest request)
    {
        return UpdateRuleAsync(request.RuleId, Processor);

        void Processor(Rule rule) => rule.ExpiresAt = request.ExpiryDate;
    }

    public Task<Result> DeactivateRuleAsync(DeOrActivateRuleRequest request)
    {
        return UpdateRuleAsync(request.RuleId, Processor);

        void Processor(Rule rule) => rule.IsActive = false;
    }

    public Task<Result> ActivateRuleAsync(DeOrActivateRuleRequest request)
    {
        return UpdateRuleAsync(request.RuleId, Processor);

        void Processor(Rule rule) => rule.IsActive = true;
    }

    public async Task<Result> DeleteRuleAsync(DeleteRuleRequest request)
    {
        var ruleEntity = await _db.Rules.AsTracking().FirstOrDefaultAsync(r => r.Id == request.RuleId);
        if (ruleEntity == null)
            return Result.Failure(RuleErrors.NotFound($"Rule with Id: {request.RuleId} not found"));

        ruleEntity.DeletedAt = DateTimeOffset.Now;
        ruleEntity.UpdatedAt = DateTimeOffset.Now;

        await _db.SaveChangesAsync();
        return Result.Success();
    }

    private async Task<Result> UpdateRuleAsync(Guid ruleId, Action<Rule> processor)
    {
        var ruleEntity = await _db.Rules.AsTracking().FirstOrDefaultAsync(r => r.Id == ruleId);
        if (ruleEntity == null)
            return Result.Failure(RuleErrors.NotFound($"Rule with Id: {ruleId} not found"));

        processor(ruleEntity);
        ruleEntity.UpdatedAt = DateTimeOffset.Now;

        await _db.SaveChangesAsync();
        return Result.Success();
    }

    private static string MappingCalcType(CalcType calcType)
    {
        return calcType switch
        {
            CalcType.Ratio => nameof(CalcType.Ratio).ToUpper(),
            _ => nameof(CalcType.Fixed).ToUpper()
        };
    }

    private static Expression<Func<Rule, bool>> CheckSystemIdAndEventKeyAreSame(Guid systemId, string eventKey)
    {
        return r => r.SystemId == systemId && r.EventKey == eventKey;
    }
}