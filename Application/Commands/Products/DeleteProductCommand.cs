using MediatR;

namespace Inventario.Application.Commands.Products;

public record DeleteProductCommand(
    Guid Id,
    string DeletedBy,
    string? Reason = null
) : IRequest;