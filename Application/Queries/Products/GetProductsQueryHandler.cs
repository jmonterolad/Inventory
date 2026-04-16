using MediatR;
using Microsoft.EntityFrameworkCore;
using Inventario.Application.DTOs;
using Inventario.Infrastructure.Persistence;

namespace Inventario.Application.Queries.Products;

public class GetProductsQueryHandler(AppDbContext db)
    : IRequestHandler<GetProductsQuery, PagedResult<ProductDto>>
{
    public async Task<PagedResult<ProductDto>> Handle(
        GetProductsQuery request,
        CancellationToken cancellationToken)
    {
        // AsNoTracking: las Queries nunca necesitan rastrear cambios
        var query = db.Products.AsNoTracking();

        // IgnoreQueryFilters permite ver productos borrados si se pide explícitamente
        if (request.IncludeDeleted)
            query = query.IgnoreQueryFilters();

        if (!string.IsNullOrWhiteSpace(request.Category))
            query = query.Where(p => p.Category == request.Category);

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            query = query.Where(p =>
                p.Name.Contains(request.SearchTerm) ||
                p.SKU.Contains(request.SearchTerm));

        int total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(p => p.Category).ThenBy(p => p.Name)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => p.ToDto())
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductDto>(items, total, request.Page, request.PageSize);
    }
}