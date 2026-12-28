using InventoryManagement.Application.Abstractions.Persistence;
using InventoryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using InventoryManagement.Application.Products.Exceptions;
using Microsoft.Data.SqlClient;

namespace InventoryManagement.Infrastructure.Persistence.Repositories;

public class ProductRepository(InventoryDbContext dbContext)
    : IProductRepository
{
    public async Task<Product?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Products
            .FirstOrDefaultAsync(
                product => product.Id == id,
                cancellationToken);
    }

    public async Task<bool> ExistsBySkuAsync(
        string sku,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Products
            .AnyAsync(
                product => product.Sku == sku,
                cancellationToken);
    }
    public async Task AddAsync(
        Product product,
        CancellationToken cancellationToken = default)
    {
        dbContext.Products.Add(product);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqlException sqlException
                  && (sqlException.Number is 2601 or 2627)
                  && sqlException.Message.Contains(
                      "IX_Products_Sku",
                      StringComparison.Ordinal))
        {
            throw new ProductAlreadyExistsException(product.Sku);
        }
    }

    public async Task SaveChangesAsync(
    CancellationToken cancellationToken = default)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}