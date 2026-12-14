using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using PharmacySalesApi.DTOs;
using PharmacySalesApi.Exceptions;
using PharmacySalesApi.Services;

namespace PharmacySalesApi.Controllers;

[ApiController]
[Route("api/sales")]
public sealed class SalesController : ControllerBase
{
    private readonly SaleService _saleService;
    private readonly IValidator<CreateSaleRequest> _validator;

    public SalesController(
        SaleService saleService,
        IValidator<CreateSaleRequest> validator)
    {
        _saleService = saleService;
        _validator = validator;
    }

    [HttpPost]
    public async Task<ActionResult<SaleResponse>> CreateSale(
        CreateSaleRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            var failure = validationResult.Errors[0];

            return BadRequest(
                new ErrorResponse(
                    failure.ErrorCode,
                    failure.ErrorMessage));
        }

        try
        {
            var sale = _saleService.CreateSale(request);

            return Created("/api/sales", sale);
        }
        catch (BusinessException exception)
        {
            return StatusCode(
                exception.StatusCode,
                new ErrorResponse(
                    exception.Code,
                    exception.Message));
        }
    }

    [HttpGet]
    public ActionResult<IReadOnlyCollection<SaleResponse>> GetSales()
    {
        return Ok(_saleService.GetSales());
    }
}