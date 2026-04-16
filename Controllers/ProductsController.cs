using MediatR;
using Microsoft.AspNetCore.Mvc;
using Inventario.Application.Commands.Products;
using Inventario.Application.Commands.Inventory;
using Inventario.Application.Queries.Products;
using Inventario.Application.Queries.AuditLog;

namespace Inventario.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IMediator mediator) : ControllerBase
{
    // ── QUERIES ──────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? category,
        [FromQuery] string? search,
        [FromQuery] bool includeDeleted = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var result = await mediator.Send(
            new GetProductsQuery(category, search, includeDeleted, page, pageSize));
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var product = await mediator.Send(new GetProductByIdQuery(id));
        return product is null ? NotFound() : Ok(product);
    }

    [HttpGet("{id:guid}/audit")]
    public async Task<IActionResult> GetAuditHistory(Guid id)
    {
        var logs = await mediator.Send(new GetAuditLogsQuery(EntityId: id));
        return Ok(logs);
    }

    // ── COMMANDS ─────────────────────────────────────────────

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command)
    {
        var product = await mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPost("{id:guid}/stock")]
    public async Task<IActionResult> AdjustStock(
        Guid id, [FromBody] AdjustStockRequest req)
    {
        var product = await mediator.Send(
            new AdjustStockCommand(id, req.QuantityDelta, req.PerformedBy, req.Reason));
        return Ok(product);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id, [FromQuery] string deletedBy,
        [FromQuery] string? reason = null)
    {
        await mediator.Send(new DeleteProductCommand(id, deletedBy, reason));
        return NoContent();
    }
}

public record AdjustStockRequest(
    int QuantityDelta,
    string PerformedBy,
    string? Reason = null);