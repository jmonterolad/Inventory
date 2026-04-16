using MediatR;
using Inventario.Application.DTOs;

namespace Inventario.Application.Queries.Products;

public record GetProductsQuery(
    string? Category = null,
    string? SearchTerm = null,
    bool IncludeDeleted = false,
    int Page = 1,
    int PageSize = 20
) : IRequest<PagedResult<ProductDto>>;