using MediatR;
using Inventario.Application.DTOs;

namespace Inventario.Application.Queries.AuditLog;

public record GetAuditLogsQuery(
    Guid? EntityId = null,
    string? Action = null,
    string? PerformedBy = null,
    DateTime? FromDate = null,
    DateTime? ToDate = null,
    int Page = 1,
    int PageSize = 50
) : IRequest<PagedResult<AuditLogDto>>;