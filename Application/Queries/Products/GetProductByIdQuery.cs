using MediatR;
using Inventario.Application.DTOs;

namespace Inventario.Application.Queries.Products;

public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto?>;