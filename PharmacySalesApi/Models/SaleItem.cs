namespace PharmacySalesApi.Models;

public sealed class SaleItem
{
    public required string ProductCode { get; init; }
    public required string ProductName { get; init; }
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal LineTotal { get; init; }
}