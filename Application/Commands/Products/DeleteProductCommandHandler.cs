using MediatR;
using Microsoft.EntityFrameworkCore;
using Inventario.Application.Interfaces;
using Inventario.Infrastructure.Persistence;

namespace Inventario.Application.Commands.Products;

public class DeleteProductCommandHandler(
    AppDbContext db,
    IAuditService audit)
    : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(
        DeleteProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await db.Products
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Producto {request.Id} no encontrado.");

        var oldValues = new { product.Name, product.SKU, product.StockQuantity };

        product.Delete(request.DeletedBy);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            "Product", product.Id, "DELETE",
            request.DeletedBy,
            oldValues: oldValues,
            reason: request.Reason,
            cancellationToken: cancellationToken);
    }
}