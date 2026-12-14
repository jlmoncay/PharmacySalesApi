using PharmacySalesApi.DTOs;
using PharmacySalesApi.Exceptions;
using PharmacySalesApi.Infrastructure;
using PharmacySalesApi.Models;

namespace PharmacySalesApi.Services;

public sealed class SaleService
{
    private readonly InMemoryStore _store;

    public SaleService(InMemoryStore store)
    {
        _store = store;
    }

    public SaleResponse CreateSale(CreateSaleRequest request)
    {
        lock (_store.SyncRoot)
        {
            var saleId = request.SaleId!.Trim();

            if (_store.ContainsSale(saleId))
            {
                throw new BusinessException(
                    "SALE_ALREADY_EXISTS",
                    $"Sale '{saleId}' has already been registered.",
                    StatusCodes.Status409Conflict);
            }

            var groupedItems = request.Items!
                .GroupBy(
                    item => item.ProductCode!.Trim(),
                    StringComparer.OrdinalIgnoreCase)
                .Select(group => new
                {
                    ProductCode = group.Key,
                    Quantity = group.Sum(item => item.Quantity)
                })
                .ToList();

            var saleItems = new List<SaleItem>();

            foreach (var item in groupedItems)
            {
                if (!_store.TryGetProduct(item.ProductCode, out var product))
                {
                    throw new BusinessException(
                        "PRODUCT_NOT_FOUND",
                        $"Product '{item.ProductCode}' was not found.",
                        StatusCodes.Status404NotFound);
                }

                if (product!.Stock < item.Quantity)
                {
                    throw new BusinessException(
                        "INSUFFICIENT_STOCK",
                        $"Insufficient stock for product '{product.Code}'.",
                        StatusCodes.Status409Conflict);
                }

                var lineTotal = Math.Round(
                    product.UnitPrice * item.Quantity,
                    2,
                    MidpointRounding.AwayFromZero);

                saleItems.Add(new SaleItem
                {
                    ProductCode = product.Code,
                    ProductName = product.Name,
                    Quantity = item.Quantity,
                    UnitPrice = product.UnitPrice,
                    LineTotal = lineTotal
                });
            }

            var subtotal = Math.Round(
                saleItems.Sum(item => item.LineTotal),
                2,
                MidpointRounding.AwayFromZero);

            var discount = subtotal >= 20m
                ? Math.Round(
                    subtotal * 0.10m,
                    2,
                    MidpointRounding.AwayFromZero)
                : 0m;

            var total = Math.Round(
                subtotal - discount,
                2,
                MidpointRounding.AwayFromZero);

            foreach (var item in saleItems)
            {
                _store.UpdateStock(
                    item.ProductCode,
                    item.Quantity);
            }

            var sale = new Sale
            {
                Id = saleId,
                Items = saleItems,
                Subtotal = subtotal,
                Discount = discount,
                Total = total
            };

            _store.AddSale(sale);

            return ToResponse(sale);
        }
    }

    public IReadOnlyCollection<SaleResponse> GetSales()
    {
        lock (_store.SyncRoot)
        {
            return _store.GetSales()
                .Select(ToResponse)
                .ToList();
        }
    }

    private static SaleResponse ToResponse(Sale sale)
    {
        return new SaleResponse(
            sale.Id,
            sale.Items
                .Select(item => new SaleItemResponse(
                    item.ProductCode,
                    item.ProductName,
                    item.Quantity,
                    item.UnitPrice,
                    item.LineTotal))
                .ToList(),
            sale.Subtotal,
            sale.Discount,
            sale.Total);
    }
}