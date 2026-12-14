using PharmacySalesApi.DTOs;
using PharmacySalesApi.Infrastructure;

namespace PharmacySalesApi.Services;

public sealed class ProductService
{
    private readonly InMemoryStore _store;

    public ProductService(InMemoryStore store)
    {
        _store = store;
    }

    public IReadOnlyCollection<ProductResponse> GetProducts()
    {
        lock (_store.SyncRoot)
        {
            return _store.GetProducts()
                .Select(product => new ProductResponse(
                    product.Code,
                    product.Name,
                    product.UnitPrice,
                    product.Stock))
                .ToList();
        }
    }
}