using System.Text.Json;
using Inventario.Application.Interfaces;
using Inventario.Domain.Entities;
using Inventario.Infrastructure.Persistence;

namespace Inventario.Infrastructure.Services;

public class AuditService(AppDbContext db) : IAuditService
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task LogAsync(
        string entityName, Guid entityId, string action,
        string performedBy, object? oldValues = null,
        object? newValues = null, string? reason = null,
        CancellationToken cancellationToken = default)
    {
        var log = AuditLog.Create(
            entityName, entityId, action, performedBy,
            oldValues is null ? null : JsonSerializer.Serialize(oldValues, JsonOpts),
            newValues is null ? null : JsonSerializer.Serialize(newValues, JsonOpts),
            reason);

        db.AuditLogs.Add(log);
        await db.SaveChangesAsync(cancellationToken);
    }
}