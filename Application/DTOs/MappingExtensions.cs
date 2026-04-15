using Inventario.Domain.Entities;

namespace Inventario.Application.DTOs;

public static class MappingExtensions
{
    public static ProductDto ToDto(this Product p) => new(
        p.Id, p.Name, p.SKU, p.Description,
        p.Price, p.StockQuantity, p.Category,
        p.CreatedAt, p.CreatedBy,
        p.LastModifiedAt, p.LastModifiedBy);
}