using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Exceptions;

namespace InventoryManagement.UnitTests.Products;

public class ProductTests
{
    [Fact]
    public void CreateProduct_WithValidData_ShouldCreateProduct()
    {
        // Arrange
        var sku = "lap-001";
        var name = "Gaming Laptop";
        var description = "High-performance laptop";
        var price = 1200m;

        // Act
        var product = new Product(sku, name, description, price);

        // Assert
        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal("LAP-001", product.Sku);
        Assert.Equal(name, product.Name);
        Assert.Equal(description, product.Description);
        Assert.Equal(price, product.Price);
        Assert.True(product.IsActive);
        Assert.NotEqual(default, product.CreatedAt);
        Assert.Null(product.UpdatedAt);
    }

    [Fact]
    public void CreateProduct_WithEmptySku_ShouldThrowException()
    {
        // Arrange & Act
        var exception = Assert.Throws<DomainException>(() =>
            new Product("", "Gaming Laptop", null, 1200m));

        // Assert
        Assert.Contains("sku", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CreateProduct_WithEmptyName_ShouldThrowException()
    {
        // Arrange & Act
        Assert.Throws<DomainException>(() =>
            new Product("LAP-001", "", null, 1200m));
    }

    [Fact]
    public void CreateProduct_WithNegativePrice_ShouldThrowException()
    {
        // Arrange & Act
        Assert.Throws<DomainException>(() =>
            new Product("LAP-001", "Gaming Laptop", null, -100m));
    }

    [Fact]
    public void UpdateDetails_WithValidData_ShouldUpdateProduct()
    {
        // Arrange
        var product = new Product(
            "LAP-001",
            "Gaming Laptop",
            "Old description",
            1200m);

        // Act
        product.UpdateDetails(
            "Updated Laptop",
            "New description",
            1500m);

        // Assert
        Assert.Equal("Updated Laptop", product.Name);
        Assert.Equal("New description", product.Description);
        Assert.Equal(1500m, product.Price);
        Assert.NotNull(product.UpdatedAt);
    }

    [Fact]
    public void UpdateDetails_WithNegativePrice_ShouldThrowException()
    {
        // Arrange
        var product = new Product(
            "LAP-001",
            "Gaming Laptop",
            null,
            1200m);

        // Act & Assert
        Assert.Throws<DomainException>(() =>
            product.UpdateDetails("Updated Laptop", null, -500m));
    }

    [Fact]
    public void Deactivate_ActiveProduct_ShouldDeactivateProduct()
    {
        // Arrange
        var product = new Product(
            "LAP-001",
            "Gaming Laptop",
            null,
            1200m);

        // Act
        product.Deactivate();

        // Assert
        Assert.False(product.IsActive);
        Assert.NotNull(product.UpdatedAt);
    }

    [Fact]
    public void Deactivate_AlreadyInactiveProduct_ShouldRemainInactive()
    {
        // Arrange
        var product = new Product(
            "LAP-001",
            "Gaming Laptop",
            null,
            1200m);

        product.Deactivate();

        var originalUpdatedAt = product.UpdatedAt;

        // Act
        product.Deactivate();

        // Assert
        Assert.False(product.IsActive);
        Assert.Equal(originalUpdatedAt, product.UpdatedAt);
    }
}