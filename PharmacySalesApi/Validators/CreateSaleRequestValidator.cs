using FluentValidation;
using PharmacySalesApi.DTOs;

namespace PharmacySalesApi.Validators;

public sealed class CreateSaleRequestValidator : AbstractValidator<CreateSaleRequest>
{
    public CreateSaleRequestValidator()
    {
        RuleFor(x => x.SaleId)
            .Must(value => !string.IsNullOrWhiteSpace(value))
            .WithErrorCode("INVALID_SALE_ID")
            .WithMessage("SaleId is required.");

        RuleFor(x => x.Items)
            .NotNull()
            .NotEmpty()
            .WithErrorCode("EMPTY_SALE")
            .WithMessage("A sale must contain at least one product.");

        RuleForEach(x => x.Items!)
            .SetValidator(new CreateSaleItemRequestValidator());
    }
}

public sealed class CreateSaleItemRequestValidator
    : AbstractValidator<CreateSaleItemRequest>
{
    public CreateSaleItemRequestValidator()
    {
        RuleFor(x => x.ProductCode)
            .Must(value => !string.IsNullOrWhiteSpace(value))
            .WithErrorCode("INVALID_PRODUCT_CODE")
            .WithMessage("ProductCode is required.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithErrorCode("INVALID_QUANTITY")
            .WithMessage("Quantity must be greater than zero.");
    }
}