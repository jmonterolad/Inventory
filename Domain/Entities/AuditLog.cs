namespace Inventario.Domain.Entities;

public class AuditLog
{
    public Guid Id { get; private set; }
    public string EntityName { get; private set; } = default!;
    public Guid EntityId { get; private set; }
    public string Action { get; private set; } = default!;
    public string PerformedBy { get; private set; } = default!;
    public DateTime PerformedAt { get; private set; }
    public string? OldValues { get; private set; }
    public string? NewValues { get; private set; }
    public string? ChangeReason { get; private set; }

    private AuditLog() { }

    public static AuditLog Create(
        string entityName, Guid entityId, string action,
        string performedBy, string? oldValues = null,
        string? newValues = null, string? reason = null)
    {
        return new AuditLog
        {
            Id = Guid.NewGuid(),
            EntityName = entityName,
            EntityId = entityId,
            Action = action,
            PerformedBy = performedBy,
            PerformedAt = DateTime.UtcNow,
            OldValues = oldValues,
            NewValues = newValues,
            ChangeReason = reason
        };
    }
}