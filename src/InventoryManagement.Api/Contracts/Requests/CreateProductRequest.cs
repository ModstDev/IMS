namespace InventoryManagement.Api.Contracts.Requests;

public sealed record CreateProductRequest(
    string Sku,
    string Name,
    string? Description,
    decimal Price);