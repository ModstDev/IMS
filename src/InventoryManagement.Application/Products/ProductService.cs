using InventoryManagement.Application.Abstractions.Persistence;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Products;

public class ProductService(IProductRepository productRepository)
{
    public Task<Product?> GetByIdAsync(
    Guid id,
    CancellationToken cancellationToken = default)
    {
        return productRepository.GetByIdAsync(id, cancellationToken);
    }
    public async Task<Product> CreateAsync(
        string sku,
        string name,
        string? description,
        decimal price,
        CancellationToken cancellationToken = default)
    {
        var product = new Product(sku, name, description, price);

        var skuExists = await productRepository.ExistsBySkuAsync(
            product.Sku,
            cancellationToken);

        if (skuExists)
        {
            throw new InvalidOperationException(
                $"A product with SKU '{product.Sku}' already exists.");
        }

        productRepository.Add(product);

        await productRepository.SaveChangesAsync(cancellationToken);

        return product;
    }
}