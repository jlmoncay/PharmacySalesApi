using PharmacySalesApi.DTOs;
using PharmacySalesApi.Exceptions;
using PharmacySalesApi.Infrastructure;
using PharmacySalesApi.Services;

namespace PharmacySalesApi.Tests.Services;

public sealed class SaleServiceTests
{
    private static SaleService CreateService(out InMemoryStore store)
    {
        store = new InMemoryStore();
        return new SaleService(store);
    }

    [Fact]
    public void CreateSale_WithValidItems_CreatesSaleAndUpdatesStock()
    {
        var service = CreateService(out var store);

        var request = new CreateSaleRequest(
            "SALE-001",
            [
                new CreateSaleItemRequest("P001", 4),
                new CreateSaleItemRequest("P002", 3)
            ]);

        var result = service.CreateSale(request);

        Assert.Equal("SALE-001", result.SaleId);
        Assert.Equal(22.00m, result.Subtotal);
        Assert.Equal(2.20m, result.Discount);
        Assert.Equal(19.80m, result.Total);

        Assert.Equal(16, store.GetProducts().Single(p => p.Code == "P001").Stock);
        Assert.Equal(7, store.GetProducts().Single(p => p.Code == "P002").Stock);
    }

    [Fact]
    public void CreateSale_WhenSubtotalReachesTwenty_AppliesTenPercentDiscount()
    {
        var service = CreateService(out _);

        var request = new CreateSaleRequest(
            "SALE-002",
            [
                new CreateSaleItemRequest("P001", 8)
            ]);

        var result = service.CreateSale(request);

        Assert.Equal(20.00m, result.Subtotal);
        Assert.Equal(2.00m, result.Discount);
        Assert.Equal(18.00m, result.Total);
    }

    [Fact]
    public void CreateSale_WithRepeatedProductLines_AccumulatesQuantitiesBeforeValidation()
    {
        var service = CreateService(out var store);

        var request = new CreateSaleRequest(
            "SALE-003",
            [
                new CreateSaleItemRequest("P001", 3),
                new CreateSaleItemRequest("P001", 4)
            ]);

        var result = service.CreateSale(request);

        var item = Assert.Single(result.Items);

        Assert.Equal("P001", item.ProductCode);
        Assert.Equal(7, item.Quantity);
        Assert.Equal(13, store.GetProducts().Single(p => p.Code == "P001").Stock);
    }

    [Fact]
    public void CreateSale_WhenProductDoesNotExist_ThrowsProductNotFound()
    {
        var service = CreateService(out var store);

        var request = new CreateSaleRequest(
            "SALE-004",
            [
                new CreateSaleItemRequest("P999", 1)
            ]);

        var exception = Assert.Throws<BusinessException>(
            () => service.CreateSale(request));

        Assert.Equal("PRODUCT_NOT_FOUND", exception.Code);
        Assert.Equal(404, exception.StatusCode);
        Assert.Empty(store.GetSales());
    }

    [Fact]
    public void CreateSale_WhenStockIsInsufficient_ThrowsInsufficientStock()
    {
        var service = CreateService(out var store);

        var request = new CreateSaleRequest(
            "SALE-005",
            [
                new CreateSaleItemRequest("P002", 11)
            ]);

        var exception = Assert.Throws<BusinessException>(
            () => service.CreateSale(request));

        Assert.Equal("INSUFFICIENT_STOCK", exception.Code);
        Assert.Equal(409, exception.StatusCode);
        Assert.Equal(10, store.GetProducts().Single(p => p.Code == "P002").Stock);
        Assert.Empty(store.GetSales());
    }

    [Fact]
    public void CreateSale_WhenSaleIdAlreadyExists_ThrowsSaleAlreadyExists()
    {
        var service = CreateService(out _);

        var request = new CreateSaleRequest(
            "SALE-006",
            [
                new CreateSaleItemRequest("P003", 1)
            ]);

        service.CreateSale(request);

        var exception = Assert.Throws<BusinessException>(
            () => service.CreateSale(request));

        Assert.Equal("SALE_ALREADY_EXISTS", exception.Code);
        Assert.Equal(409, exception.StatusCode);
    }

    [Fact]
    public void CreateSale_WhenAnyItemIsInvalid_DoesNotModifyInventory()
    {
        var service = CreateService(out var store);

        var request = new CreateSaleRequest(
            "SALE-007",
            [
                new CreateSaleItemRequest("P001", 1),
                new CreateSaleItemRequest("P002", 999)
            ]);

        Assert.Throws<BusinessException>(
            () => service.CreateSale(request));

        Assert.Equal(20, store.GetProducts().Single(p => p.Code == "P001").Stock);
        Assert.Equal(10, store.GetProducts().Single(p => p.Code == "P002").Stock);
        Assert.Empty(store.GetSales());
    }

    [Fact]
    public void CreateSale_WhenAccumulatedQuantityExceedsStock_ThrowsInsufficientStock()
    {
        var service = CreateService(out var store);

        var request = new CreateSaleRequest(
            "SALE-010",
            [
                new CreateSaleItemRequest("P001", 15),
            new CreateSaleItemRequest("P001", 6)
            ]);

        var exception = Assert.Throws<BusinessException>(
            () => service.CreateSale(request));

        Assert.Equal("INSUFFICIENT_STOCK", exception.Code);
        Assert.Equal(20, store.GetProducts().Single(p => p.Code == "P001").Stock);
        Assert.Empty(store.GetSales());
    }
}