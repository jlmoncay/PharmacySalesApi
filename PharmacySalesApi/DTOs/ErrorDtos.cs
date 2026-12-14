namespace PharmacySalesApi.DTOs;

public sealed record ErrorResponse(
    string Code,
    string Message);