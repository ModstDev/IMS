namespace InventoryManagement.Application.Products.Exceptions;

public sealed class InvalidPaginationException(string message)
    : Exception(message)
{
}