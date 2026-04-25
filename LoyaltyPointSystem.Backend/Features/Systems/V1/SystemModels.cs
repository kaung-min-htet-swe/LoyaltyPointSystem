using LoyaltyPointSystem.Shared.Pagination;

namespace LoyaltyPointSystem.Backend.Features.Systems.V1;

public class SystemDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SystemCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}

public class CreateSystemRequest
{
    public string Name { get; set; } = string.Empty;
    public string SystemCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class CreateSystemResponse
{
    public Guid Id { get; set; }
}

public class GetSystemsRequest : PaginationRequest
{
    public string? SearchTerm { get; set; }
}

public class UpdateSystemRequest
{
    public Guid SystemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class DeOrActivateSystemRequest
{
    public required Guid SystemId { get; set; }
}

public class DeleteSystemRequest
{
    public required Guid SystemId { get; set; }
}