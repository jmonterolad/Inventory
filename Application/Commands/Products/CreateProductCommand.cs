using MediatR;
using Inventario.Application.DTOs;

namespace Inventario.Application.Commands.Products;

public record CreateProductCommand(
    string Name,
    string SKU,
    string Category,
    decimal Price,
    int InitialStock,
    string? Description,
    string CreatedBy
) : IRequest<ProductDto>;