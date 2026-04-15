namespace Inventario.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = default!;
    public string SKU { get; private set; } = default!;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public string Category { get; private set; } = default!;

    // — Soft Delete —
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }
    public string? DeletedBy { get; private set; }

    // — Auditoría base —
    public DateTime CreatedAt { get; private set; }
    public string CreatedBy { get; private set; } = default!;
    public DateTime? LastModifiedAt { get; private set; }
    public string? LastModifiedBy { get; private set; }

    private Product() { }

    public static Product Create(
        string name, string sku, string category,
        decimal price, int stock, string createdBy,
        string? description = null)
    {
        return new Product
        {
            Id = Guid.NewGuid(),
            Name = name,
            SKU = sku,
            Category = category,
            Price = price,
            StockQuantity = stock,
            Description = description,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = createdBy
        };
    }

    public void Update(string name, string category,
        decimal price, string? description, string modifiedBy)
    {
        Name = name;
        Category = category;
        Price = price;
        Description = description;
        LastModifiedAt = DateTime.UtcNow;
        LastModifiedBy = modifiedBy;
    }

    public void AdjustStock(int quantity, string modifiedBy)
    {
        if (StockQuantity + quantity < 0)
            throw new InvalidOperationException("Stock insuficiente");

        StockQuantity += quantity;
        LastModifiedAt = DateTime.UtcNow;
        LastModifiedBy = modifiedBy;
    }

    public void Delete(string deletedBy)
    {
        if (IsDeleted)
            throw new InvalidOperationException("El producto ya fue eliminado");

        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
        DeletedBy = deletedBy;
    }
}