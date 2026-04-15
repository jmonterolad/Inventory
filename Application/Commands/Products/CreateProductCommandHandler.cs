using MediatR;
using Microsoft.EntityFrameworkCore;
using Inventario.Application.DTOs;
using Inventario.Application.Interfaces;
using Inventario.Domain.Entities;
using Inventario.Infrastructure.Persistence;

namespace Inventario.Application.Commands.Products;

public class CreateProductCommandHandler(
    AppDbContext db,
    IAuditService audit)
    : IRequestHandler<CreateProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        bool skuExists = await db.Products
            .AnyAsync(p => p.SKU == request.SKU, cancellationToken);

        if (skuExists)
            throw new InvalidOperationException($"El SKU '{request.SKU}' ya existe.");

        var product = Product.Create(
            request.Name, request.SKU, request.Category,
            request.Price, request.InitialStock,
            request.CreatedBy, request.Description);

        db.Products.Add(product);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            entityName: "Product",
            entityId: product.Id,
            action: "CREATE",
            performedBy: request.CreatedBy,
            newValues: new { product.Name, product.SKU, product.Price, product.StockQuantity },
            cancellationToken: cancellationToken);

        return product.ToDto();
    }
}