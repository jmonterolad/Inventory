namespace Inventario.Application.Interfaces;

public interface IAuditService
{
    Task LogAsync(
        string entityName, Guid entityId, string action,
        string performedBy, object? oldValues = null,
        object? newValues = null, string? reason = null,
        CancellationToken cancellationToken = default);
}