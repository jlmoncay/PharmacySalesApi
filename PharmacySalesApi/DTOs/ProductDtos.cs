namespace PharmacySalesApi.DTOs;

public sealed record ProductResponse(
    string Code,
    string Name,
    decimal UnitPrice,
    int Stock);