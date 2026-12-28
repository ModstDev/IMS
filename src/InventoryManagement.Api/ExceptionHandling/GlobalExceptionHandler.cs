using InventoryManagement.Application.Products.Exceptions;
using InventoryManagement.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Api.ExceptionHandling;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title, detail) = exception switch
        {
            DomainException =>
                (400, "Domain rule violation", exception.Message),

            InvalidPaginationException =>
                (400, "Invalid pagination parameters", exception.Message),

            ProductNotFoundException =>
                (404, "Product not found", exception.Message),

            ProductAlreadyExistsException =>
                (409, "Product conflict", exception.Message),

            _ =>
                (500, "Internal Server Error",
                    "An unexpected error occurred.")
        };

        if (statusCode >= 500)
        {
            logger.LogError(exception, "An unexpected exception occurred.");
        }
        else
        {
            logger.LogWarning(exception, "A request could not be completed.");
        }

        httpContext.Response.StatusCode = statusCode;

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail
        };

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            cancellationToken);

        return true;
    }
}