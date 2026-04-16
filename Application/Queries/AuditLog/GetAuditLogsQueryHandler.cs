using MediatR;
using Microsoft.EntityFrameworkCore;
using Inventario.Application.DTOs;
using Inventario.Infrastructure.Persistence;

namespace Inventario.Application.Queries.AuditLog;

public class GetAuditLogsQueryHandler(AppDbContext db)
    : IRequestHandler<GetAuditLogsQuery, PagedResult<AuditLogDto>>
{
    public async Task<PagedResult<AuditLogDto>> Handle(
        GetAuditLogsQuery request,
        CancellationToken cancellationToken)
    {
        var query = db.AuditLogs.AsNoTracking();

        if (request.EntityId.HasValue)
            query = query.Where(a => a.EntityId == request.EntityId.Value);

        if (!string.IsNullOrWhiteSpace(request.Action))
            query = query.Where(a => a.Action == request.Action);

        if (!string.IsNullOrWhiteSpace(request.PerformedBy))
            query = query.Where(a => a.PerformedBy.Contains(request.PerformedBy));

        if (request.FromDate.HasValue)
            query = query.Where(a => a.PerformedAt >= request.FromDate.Value);

        if (request.ToDate.HasValue)
            query = query.Where(a => a.PerformedAt <= request.ToDate.Value);

        int total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(a => a.PerformedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(a => new AuditLogDto(
                a.Id, a.EntityName, a.EntityId, a.Action,
                a.PerformedBy, a.PerformedAt,
                a.OldValues, a.NewValues, a.ChangeReason))
            .ToListAsync(cancellationToken);

        return new PagedResult<AuditLogDto>(items, total, request.Page, request.PageSize);
    }
}