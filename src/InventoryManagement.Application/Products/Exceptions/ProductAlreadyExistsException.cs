namespace InventoryManagement.Application.Products.Exceptions;

public sealed class ProductAlreadyExistsException(string sku)
    : Exception($"A product with SKU '{sku}' already exists.");