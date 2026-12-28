using InventoryManagement.Api.Contracts.Requests;
using InventoryManagement.Api.Contracts.Responses;
using InventoryManagement.Application.Products;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using System.Reflection.Metadata.Ecma335;

namespace InventoryManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(
    ProductService productService,
    IValidator<CreateProductRequest> validator,
    IValidator<UpdateProductRequest> updateValidator)
    : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create(
    [FromBody] CreateProductRequest request,
    CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(
            request,
            cancellationToken);

        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).ToArray());

            return ValidationProblem(new ValidationProblemDetails(errors));
        }

        var product = await productService.CreateAsync(
            request.Sku,
            request.Name,
            request.Description,
            request.Price,
            cancellationToken);

        var response = new ProductResponse(
            product.Id,
            product.Sku,
            product.Name,
            product.Description,
            product.Price,
            product.IsActive,
            product.CreatedAt);

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var product = await productService.GetByIdAsync(
            id,
            cancellationToken);

        if (product is null)
        {
            return NotFound();
        }

        var response = new ProductResponse(
            product.Id,
            product.Sku,
            product.Name,
            product.Description,
            product.Price,
            product.IsActive,
            product.CreatedAt);

        return Ok(response);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProductResponse>> Update(
    Guid id,
    [FromBody] UpdateProductRequest request,
    CancellationToken cancellationToken)
    {
        var validationResult = await updateValidator.ValidateAsync(
            request,
            cancellationToken);

        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).ToArray());

            return ValidationProblem(new ValidationProblemDetails(errors));
        }

        var product = await productService.UpdateAsync(
            id,
            request.Name,
            request.Description,
            request.Price,
            cancellationToken);

        var response = new ProductResponse(
            product.Id,
            product.Sku,
            product.Name,
            product.Description,
            product.Price,
            product.IsActive,
            product.CreatedAt);

        return Ok(response);
    }

    [HttpPatch("{id:guid}/deactivate")]
    public async Task<ActionResult<ProductResponse>> Deactivate(
    Guid id,
    CancellationToken cancellationToken)
    {
        var product = await productService.DeactivateAsync(
            id,
            cancellationToken);

        var response = new ProductResponse(
            product.Id,
            product.Sku,
            product.Name,
            product.Description,
            product.Price,
            product.IsActive,
            product.CreatedAt);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<ProductListResponse>> GetAll(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 20,
    [FromQuery] bool includeInactive = false,
    CancellationToken cancellationToken = default)
    {
        var (products, totalCount) = await productService.GetPagedAsync(
            page,
            pageSize,
            includeInactive,
            cancellationToken);

        var items = products
            .Select(product => new ProductResponse(
                product.Id,
                product.Sku,
                product.Name,
                product.Description,
                product.Price,
                product.IsActive,
                product.CreatedAt))
            .ToList();

        var totalPages = (int)Math.Ceiling(
            (double)totalCount / pageSize);

        var response = new ProductListResponse(
            items,
            page,
            pageSize,
            totalCount,
            totalPages);

        return Ok(response);
    }
}