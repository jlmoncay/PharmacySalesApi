namespace PharmacySalesApi.Models;

public sealed class Product
{
    public required string Code { get; init; }
    public required string Name { get; init; }
    public decimal UnitPrice { get; init; }
    public int Stock { get; set; }
}