using InventoryManagement.Application.Abstractions.Persistence;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Application.Products.Exceptions;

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
            throw new ProductAlreadyExistsException(product.Sku);
        }

        await productRepository.AddAsync(product, cancellationToken);

        return product;
    }

    public async Task<Product> UpdateAsync(
    Guid id,
    string name,
    string? description,
    decimal price,
    CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (product is null)
        {
            throw new ProductNotFoundException(id);
        }

        product.UpdateDetails(name, description, price);

        await productRepository.SaveChangesAsync(cancellationToken);

        return product;
    }

    public async Task<Product> DeactivateAsync(
    Guid id,
    CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(
            id,
            cancellationToken);
        
        if (product is null)
        {
            throw new ProductNotFoundException(id);
        }

        product.Deactivate();

        await productRepository.SaveChangesAsync(cancellationToken);

        return product;
    }
}