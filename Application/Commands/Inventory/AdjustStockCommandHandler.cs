using MediatR;
using Microsoft.EntityFrameworkCore;
using Inventario.Application.DTOs;
using Inventario.Application.Interfaces;
using Inventario.Infrastructure.Persistence;

namespace Inventario.Application.Commands.Inventory;

public class AdjustStockCommandHandler(
    AppDbContext db,
    IAuditService audit)
    : IRequestHandler<AdjustStockCommand, ProductDto>
{
    public async Task<ProductDto> Handle(
        AdjustStockCommand request,
        CancellationToken cancellationToken)
    {
        var product = await db.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken)
            ?? throw new KeyNotFoundException($"Producto {request.ProductId} no encontrado.");

        int oldStock = product.StockQuantity;
        product.AdjustStock(request.QuantityDelta, request.PerformedBy);
        await db.SaveChangesAsync(cancellationToken);

        string action = request.QuantityDelta > 0 ? "STOCK_IN" : "STOCK_OUT";

        await audit.LogAsync(
            "Product", product.Id, action,
            request.PerformedBy,
            oldValues: new { StockQuantity = oldStock },
            newValues: new { StockQuantity = product.StockQuantity, Delta = request.QuantityDelta },
            reason: request.Reason,
            cancellationToken: cancellationToken);

        return product.ToDto();
    }
}