using PharmacySalesApi.Models;

namespace PharmacySalesApi.Infrastructure;

public sealed class InMemoryStore
{
    private readonly Dictionary<string, Product> _products;
    private readonly Dictionary<string, Sale> _sales;

    public object SyncRoot { get; } = new();

    public InMemoryStore()
    {
        _products = new Dictionary<string, Product>(StringComparer.OrdinalIgnoreCase)
        {
            ["P001"] = new Product
            {
                Code = "P001",
                Name = "Paracetamol",
                UnitPrice = 2.50m,
                Stock = 20
            },
            ["P002"] = new Product
            {
                Code = "P002",
                Name = "Ibuprofeno",
                UnitPrice = 4.00m,
                Stock = 10
            },
            ["P003"] = new Product
            {
                Code = "P003",
                Name = "Vitamina C",
                UnitPrice = 5.00m,
                Stock = 5
            }
        };

        _sales = new Dictionary<string, Sale>(StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyCollection<Product> GetProducts() => _products.Values;

    public IReadOnlyCollection<Sale> GetSales() => _sales.Values;

    public bool TryGetProduct(string code, out Product? product) =>
        _products.TryGetValue(code, out product);

    public bool ContainsSale(string saleId) =>
        _sales.ContainsKey(saleId);

    public void UpdateStock(string productCode, int quantity)
    {
        _products[productCode].Stock -= quantity;
    }

    public void AddSale(Sale sale)
    {
        _sales.Add(sale.Id, sale);
    }
}