using MediatR;
using Microsoft.EntityFrameworkCore;
using Inventario.Application.DTOs;
using Inventario.Infrastructure.Persistence;

namespace Inventario.Application.Queries.Products;

public class GetProductByIdQueryHandler(AppDbContext db)
    : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    public async Task<ProductDto?> Handle(
        GetProductByIdQuery request,
        CancellationToken cancellationToken)
    {
        var product = await db.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        return product?.ToDto();
    }
}