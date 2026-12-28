using InventoryManagement.Application.Abstractions.Persistence;
using InventoryManagement.Application.Products;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Application.Products.Exceptions;
using InventoryManagement.Domain.Exceptions;
using Xunit;

namespace InventoryManagement.UnitTests.Products;

public class ProductServiceTests
{
    [Fact]
    public async Task CreateAsync_WithValidData_AddsAndSavesProduct()
    {
        // Arrange
        var repository = new FakeProductRepository();
        var service = new ProductService(repository);

        // Act
        var product = await service.CreateAsync(
            "LAPTOP-001",
            "Gaming Laptop",
            "A powerful gaming laptop.",
            1499.99m);

        // Assert
        Assert.Equal("LAPTOP-001", product.Sku);
        Assert.Equal("Gaming Laptop", product.Name);
        Assert.Contains(product, repository.Products);
        Assert.Equal(1, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task CreateAsync_WithExistingSku_ThrowsInvalidOperationException()
    {
        // Arrange
        var repository = new FakeProductRepository();

        repository.Seed(new Product(
            "LAPTOP-001",
            "Existing Laptop",
            null,
            999.99m));

        var service = new ProductService(repository);

        // Act
        var action = () => service.CreateAsync(
            "LAPTOP-001",
            "Another Laptop",
            null,
            1499.99m);

        // Assert
        await Assert.ThrowsAsync<ProductAlreadyExistsException>(action);
        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task CreateAsync_WithNegativePrice_ThrowsDomainException()
    {
        // Arrange
        var repository = new FakeProductRepository();
        var service = new ProductService(repository);

        // Act
        var action = () => service.CreateAsync(
            "LAPTOP-001",
            "Gaming Laptop",
            null,
            -100m);

        // Assert
        await Assert.ThrowsAsync<DomainException>(action);
        Assert.Empty(repository.Products);
        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task UpdateAsync_ExistingProduct_UpdatesProduct()
    {
        // Arrange
        var product = new Product(
            "LAPTOP-001",
            "Gaming Laptop",
            "Old description",
            1499.99m);

        var repository = new FakeProductRepository();
        repository.Seed(product);

        var service = new ProductService(repository);

        // Act
        var updatedProduct = await service.UpdateAsync(
            product.Id,
            "Updated Gaming Laptop",
            "New description",
            1299.99m);

        // Assert
        Assert.Equal("Updated Gaming Laptop", updatedProduct.Name);
        Assert.Equal("New description", updatedProduct.Description);
        Assert.Equal(1299.99m, updatedProduct.Price);
        Assert.Equal(1, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task UpdateAsync_NonexistentProduct_ThrowsProductNotFoundException()
    {
        // Arrange
        var repository = new FakeProductRepository();
        var service = new ProductService(repository);

        var productId = Guid.NewGuid();

        // Act
        var exception = await Assert.ThrowsAsync<ProductNotFoundException>(
            () => service.UpdateAsync(
                productId,
                "Gaming Laptop",
                "Description",
                1299.99m));

        // Assert
        Assert.Contains(productId.ToString(), exception.Message);
        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task UpdateAsync_NegativePrice_ThrowsDomainException()
    {
        // Arrange
        var product = new Product(
            "LAPTOP-001",
            "Gaming Laptop",
            "Old description",
            1499.99m);

        var repository = new FakeProductRepository();
        repository.Seed(product);

        var service = new ProductService(repository);

        // Act & Assert
        await Assert.ThrowsAsync<DomainException>(
            () => service.UpdateAsync(
                product.Id,
                "Updated Laptop",
                "Updated description",
                -100m));

        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task GetPagedAsync_ValidParameters_ReturnsPagedProducts()
    {
        var repository = new FakeProductRepository();

        repository.Seed(new Product("SKU-001", "Keyboard", null, 50m));
        repository.Seed(new Product("SKU-002", "Laptop", null, 1500m));
        repository.Seed(new Product("SKU-003", "Mouse", null, 30m));

        var service = new ProductService(repository);

        var (items, totalCount) = await service.GetPagedAsync(2, 2, false);

        Assert.Equal(3, totalCount);
        Assert.Single(items);
        Assert.Equal("Mouse", items[0].Name);
    }

    [Fact]
    public async Task GetPagedAsync_InvalidPage_ThrowsInvalidPaginationException()
    {
        var service = new ProductService(new FakeProductRepository());

        await Assert.ThrowsAsync<InvalidPaginationException>(
            () => service.GetPagedAsync(0, 20, false));
    }

    [Fact]
    public async Task GetPagedAsync_InvalidPageSize_ThrowsInvalidPaginationException()
    {
        var product = new Product(
           "LAPTOP-001",
           "Gaming Laptop",
           "Old description",
           1499.99m);

        var repository = new FakeProductRepository();
        repository.Seed(product);

        var service = new ProductService(repository);

        await Assert.ThrowsAsync<InvalidPaginationException>(
            () => service.GetPagedAsync(1, 101, false)
        );
    }

    [Fact]
    public async Task GetPagedAsync_IncludeInactiveFalse_ExcludesInactiveProducts()
    {
        var product = new Product(
           "LAPTOP-001",
           "Gaming Laptop",
           "Old description",
           1499.99m);

        var repository = new FakeProductRepository();
        repository.Seed(product);

        var service = new ProductService(repository);

        product.Deactivate();
        var product2 = new Product(
          "LAPTOP-002",
          "Gaming Laptop",
          "Old description",
          1499.99m);
        repository.Seed(product2);

        var (items, totalCount) = await service.GetPagedAsync(1, 20, false);

        Assert.Equal(1, totalCount);
        Assert.Single(items);
        Assert.Equal(product2, items[0]);
    }

    [Fact]
    public async Task GetPagedAsync_IncludeInactiveTrue_ReturnsAllProducts()
    {
        var product = new Product(
           "LAPTOP-001",
           "Gaming Laptop",
           "Old description",
           1499.99m);

        var repository = new FakeProductRepository();
        repository.Seed(product);

        var service = new ProductService(repository);

        product.Deactivate();
        var product2 = new Product(
          "LAPTOP-002",
          "Gaming Laptop",
          "Old description",
          1499.99m);
        repository.Seed(product2);

        var (items, totalCount) = await service.GetPagedAsync(1, 20, true);

        Assert.Equal(2, totalCount);
        Assert.Equal(2, items.Count);
    }

    private sealed class FakeProductRepository : IProductRepository
    {
        private readonly List<Product> _products = [];

        public IReadOnlyCollection<Product> Products => _products;

        public int SaveChangesCallCount { get; private set; }

        public Task<Product?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var product = _products.FirstOrDefault(product => product.Id == id);

            return Task.FromResult(product);
        }

        public Task<bool> ExistsBySkuAsync(
            string sku,
            CancellationToken cancellationToken = default)
        {
            var exists = _products.Any(product => product.Sku == sku);

            return Task.FromResult(exists);
        }

        public Task AddAsync(
        Product product,
        CancellationToken cancellationToken = default)
        {
            _products.Add(product);

            SaveChangesCallCount++;

            return Task.CompletedTask;
        }

        public void Seed(Product product)
        {
            _products.Add(product);
        }

        public Task SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            SaveChangesCallCount++;
            return Task.CompletedTask;
        }

        public Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        bool includeInactive,
        CancellationToken cancellationToken = default)
        {
            var query = _products.AsQueryable();

            if (!includeInactive)
            {
                query = query.Where(product => product.IsActive);
            }

            var totalCount = query.Count();

            var items = query
                .OrderBy(product => product.Name)
                .ThenBy(product => product.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Task.FromResult<(IReadOnlyList<Product> Items, int TotalCount)>(
                (items, totalCount));
        }
    }
}