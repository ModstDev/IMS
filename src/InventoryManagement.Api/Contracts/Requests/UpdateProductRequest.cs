namespace InventoryManagement.Api.Contracts.Requests;

public sealed record UpdateProductRequest(
    string Name,
    string? Description,
    decimal Price);