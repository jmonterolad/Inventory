using MediatR;
using Inventario.Application.DTOs;

namespace Inventario.Application.Commands.Inventory;

public record AdjustStockCommand(
    Guid ProductId,
    int QuantityDelta,
    string PerformedBy,
    string? Reason = null
) : IRequest<ProductDto>;