using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Abstractions.Persistence;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsBySkuAsync(
        string sku,
        CancellationToken cancellationToken = default);

    void Add(Product product);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}