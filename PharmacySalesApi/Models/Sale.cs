namespace PharmacySalesApi.Models;

public sealed class Sale
{
    public required string Id { get; init; }
    public required IReadOnlyList<SaleItem> Items { get; init; }
    public decimal Subtotal { get; init; }
    public decimal Discount { get; init; }
    public decimal Total { get; init; }
}