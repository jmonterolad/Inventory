using MediatR;
using Microsoft.AspNetCore.Mvc;
using Inventario.Application.Queries.AuditLog;

namespace Inventario.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuditController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetLogs(
        [FromQuery] Guid? entityId,
        [FromQuery] string? action,
        [FromQuery] string? performedBy,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var result = await mediator.Send(
            new GetAuditLogsQuery(entityId, action, performedBy, from, to, page, pageSize));
        return Ok(result);
    }
}