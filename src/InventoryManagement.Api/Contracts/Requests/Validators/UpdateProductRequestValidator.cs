using FluentValidation;

namespace InventoryManagement.Api.Contracts.Requests.Validators;

public sealed class UpdateProductRequestValidator
    : AbstractValidator<UpdateProductRequest>
{
    public UpdateProductRequestValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(request => request.Description)
            .MaximumLength(2000);

        RuleFor(request => request.Price)
            .GreaterThanOrEqualTo(0m);
    }
}