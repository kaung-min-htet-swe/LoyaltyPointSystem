using Microsoft.EntityFrameworkCore;
using LoyaltyPointSystem.Database.AppDbContext;
using LoyaltyPointSystem.Shared.Result;

namespace LoyaltyPointSystem.Backend.Features.Systems.V1;

public class SystemService : ISystemService
{
    private readonly AppDbContext _db;

    public SystemService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<CreateSystemResponse>> CreateSystemAsync(CreateSystemRequest request)
    {
        var isSystemExist = await _db.Systems.AnyAsync(s => s.SystemCode == request.SystemCode);
        if (isSystemExist)
            return Result<CreateSystemResponse>.Failure(SystemErrors.Conflict($"System with code {request.SystemCode} already exists"));

        var systemEntity = new LoyaltyPointSystem.Database.AppDbContext.System()
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            SystemCode = request.SystemCode,
            Description = request.Description,
            IsActive = true,
            CreatedAt = DateTimeOffset.Now,
            UpdatedAt = DateTimeOffset.Now
        };

        await _db.Systems.AddAsync(systemEntity);
        await _db.SaveChangesAsync();

        return Result<CreateSystemResponse>.Success(new CreateSystemResponse { Id = systemEntity.Id });
    }

    public async Task<Result<PagedResult<SystemDto>>> GetSystemsAsync(GetSystemsRequest request)
    {
        var query = _db.Systems.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            query = query.Where(s => s.Name.Contains(request.SearchTerm) || s.SystemCode.Contains(request.SearchTerm));
        }

        var count = await query.CountAsync();
        var skip = (request.Page - 1) * request.Size;
        var take = request.Size;

        var systems = await query
            .OrderByDescending(s => s.CreatedAt)
            .Skip(skip)
            .Take(take)
            .Select(s => new SystemDto
            {
                Id = s.Id,
                Name = s.Name,
                SystemCode = s.SystemCode,
                Description = s.Description ?? string.Empty,
                CreatedAt = s.CreatedAt
            })
            .ToListAsync();

        return Result<PagedResult<SystemDto>>.Success(new PagedResult<SystemDto>(systems, count, request.Page, request.Size));
    }

    public async Task<Result<SystemDto>> GetSystemByIdAsync(Guid id)
    {
        var system = await _db.Systems
            .Select(s => new SystemDto
            {
                Id = s.Id,
                Name = s.Name,
                SystemCode = s.SystemCode,
                Description = s.Description ?? string.Empty,
                CreatedAt = s.CreatedAt
            })
            .FirstOrDefaultAsync();

        return system == null
            ? Result<SystemDto>.Failure(SystemErrors.NotFound($"System with Id: {id} not found"))
            : Result<SystemDto>.Success(system);
    }

    public Task<Result> UpdateSystemAsync(UpdateSystemRequest request)
    {
        return UpdateSystemInternalAsync(request.SystemId, s =>
        {
            s.Name = request.Name;
            s.Description = request.Description;
        });
    }

    public Task<Result> ActivateSystemAsync(DeOrActivateSystemRequest request)
    {
        return UpdateSystemInternalAsync(request.SystemId, s => s.IsActive = true);
    }

    public Task<Result> DeactivateSystemAsync(DeOrActivateSystemRequest request)
    {
        return UpdateSystemInternalAsync(request.SystemId, s => s.IsActive = false);
    }

    public Task<Result> DeleteSystemAsync(DeleteSystemRequest request)
    {
        return UpdateSystemInternalAsync(request.SystemId, s => s.DeletedAt = DateTimeOffset.Now);
    }

    private async Task<Result> UpdateSystemInternalAsync(Guid id, Action<LoyaltyPointSystem.Database.AppDbContext.System> processor)
    {
        var systemEntity = await _db.Systems.AsTracking().FirstOrDefaultAsync(s => s.Id == id);
        if (systemEntity == null)
            return Result.Failure(SystemErrors.NotFound($"System with Id: {id} not found"));

        processor(systemEntity);
        systemEntity.UpdatedAt = DateTimeOffset.Now;

        await _db.SaveChangesAsync();
        return Result.Success();
    }
}
