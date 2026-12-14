namespace PharmacySalesApi.DTOs;

public sealed record CreateSaleRequest(
    string? SaleId,
    IReadOnlyList<CreateSaleItemRequest>? Items);

public sealed record CreateSaleItemRequest(
    string? ProductCode,
    int Quantity);

public sealed record SaleResponse(
    string SaleId,
    IReadOnlyList<SaleItemResponse> Items,
    decimal Subtotal,
    decimal Discount,
    decimal Total);

public sealed record SaleItemResponse(
    string ProductCode,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal);