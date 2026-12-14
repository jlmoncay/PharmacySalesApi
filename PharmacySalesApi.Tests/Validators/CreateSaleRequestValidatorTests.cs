using PharmacySalesApi.DTOs;
using PharmacySalesApi.Validators;

namespace PharmacySalesApi.Tests.Validators;

public sealed class CreateSaleRequestValidatorTests
{
    private readonly CreateSaleRequestValidator _validator = new();

    [Fact]
    public void Validate_WhenQuantityIsZero_ReturnsInvalidQuantity()
    {
        var request = new CreateSaleRequest(
            "SALE-008",
            [
                new CreateSaleItemRequest("P001", 0)
            ]);

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(
            result.Errors,
            error => error.ErrorCode == "INVALID_QUANTITY");
    }

    [Fact]
    public void Validate_WhenSaleHasNoItems_ReturnsEmptySale()
    {
        var request = new CreateSaleRequest(
            "SALE-009",
            []);

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(
            result.Errors,
            error => error.ErrorCode == "EMPTY_SALE");
    }
}