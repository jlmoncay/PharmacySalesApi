using Microsoft.AspNetCore.Mvc;
using PharmacySalesApi.DTOs;
using PharmacySalesApi.Services;

namespace PharmacySalesApi.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly ProductService _productService;

    public ProductsController(ProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public ActionResult<IReadOnlyCollection<ProductResponse>> GetProducts()
    {
        return Ok(_productService.GetProducts());
    }
}