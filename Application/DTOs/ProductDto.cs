namespace Inventario.Application.DTOs;

public record ProductDto(
    Guid Id,
    string Name,
    string SKU,
    string? Description,
    decimal Price,
    int StockQuantity,
    string Category,
    DateTime CreatedAt,
    string CreatedBy,
    DateTime? LastModifiedAt,
    string? LastModifiedBy
);

public record AuditLogDto(
    Guid Id,
    string EntityName,
    Guid EntityId,
    string Action,
    string PerformedBy,
    DateTime PerformedAt,
    string? OldValues,
    string? NewValues,
    string? ChangeReason
);

public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize)
{
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;
};