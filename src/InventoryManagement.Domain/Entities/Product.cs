namespace InventoryManagement.Domain.Entities;

using InventoryManagement.Domain.Exceptions;

public class Product
{
    public Guid Id { get; private set; }

    public string Sku { get; private set; }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public decimal Price { get; private set; }

    public bool IsActive { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    public Product(string sku, string name, string? description, decimal price)
    {
        Id = Guid.NewGuid();
        Sku = ValidateSku(sku);
        Name = ValidateName(name);
        Description = description?.Trim();
        Price = ValidatePrice(price);
        IsActive = true;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void UpdateDetails(string name, string? description, decimal price)
    {
        Name = ValidateName(name);
        Description = description?.Trim();
        Price = ValidatePrice(price);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Deactivate()
    {
        if (!IsActive)
            return;

        IsActive = false;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private static string ValidateSku(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
            throw new DomainException("SKU cannot be empty.");

        sku = sku.Trim().ToUpperInvariant();

        if (sku.Length > 64)
            throw new DomainException("SKU cannot exceed 64 characters.");

        return sku;
    }

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Product name cannot be empty.");

        name = name.Trim();

        if (name.Length > 200)
            throw new DomainException("Product name cannot exceed 200 characters.");

        return name;
    }

    private static decimal ValidatePrice(decimal price)
    {
        if (price < 0)
            throw new DomainException("Product price cannot be negative.");

        return price;
    }
}