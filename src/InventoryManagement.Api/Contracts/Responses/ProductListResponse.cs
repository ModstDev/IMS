namespace InventoryManagement.Api.Contracts.Responses;

public sealed record ProductListResponse(
    IReadOnlyList<ProductResponse> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);