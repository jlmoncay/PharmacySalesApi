# Pharmacy Sales API

REST API developed in C# with ASP.NET Core for managing pharmacy products, sales, discounts and inventory.

## Requirements

- .NET SDK 10.0.x
- No database or external services required.

## Running the application

Clone the repository and run:

```bash
dotnet restore
dotnet build
dotnet run --project PharmacySalesApi
```

The API exposes Swagger UI at:

```text
http://localhost:<port>/swagger
```

The port is assigned by the ASP.NET Core development configuration.

## API Endpoints

### Products

`GET /api/products`

Returns the available products with their current price and stock.

### Sales

`POST /api/sales`

Registers a sale.

Example request:

```json
{
  "saleId": "SALE-001",
  "items": [
    {
      "productCode": "P001",
      "quantity": 4
    },
    {
      "productCode": "P002",
      "quantity": 3
    }
  ]
}
```

The API calculates the subtotal, applies a 10% discount when the subtotal is at least $20, calculates the final total, and updates the inventory.

Repeated product lines are accumulated before stock validation.

`GET /api/sales`

Returns the sales registered during the current application execution.

## Validation and error handling

Structural request validation is handled with FluentValidation.

Business rules are handled by the service layer, including:

- Product existence.
- Positive quantities.
- Sufficient stock.
- Non-empty sales.
- Unique sale identifiers.
- Accumulation of repeated products.
- 10% discount for subtotals of $20 or more.
- Atomic inventory updates.

Errors are returned using the following structure:

```json
{
  "code": "INSUFFICIENT_STOCK",
  "message": "Insufficient stock for product 'P001'."
}
```

Relevant HTTP statuses include:

- `400 Bad Request` for invalid request data.
- `404 Not Found` for nonexistent products.
- `409 Conflict` for duplicate sales or insufficient stock.

## Technical decisions

### In-memory storage

The exercise explicitly allows in-memory storage, so no database was introduced.

`InMemoryStore` is registered as a Singleton and keeps the current products and sales in memory. The inventory is reset when the application restarts.

### Separation of responsibilities

The solution follows:

```text
Controller → Service → InMemoryStore
```

- Controllers handle HTTP requests and responses.
- Services contain business rules.
- `InMemoryStore` manages the in-memory application state.

### Concurrency

Because multiple requests can access the same in-memory state concurrently, a shared `lock` protects reads and writes through `SyncRoot`.

The complete sale operation is performed atomically: validation and calculations are completed before modifying inventory or registering the sale.

### Monetary values

`decimal` is used for monetary calculations, with values rounded to two decimal places using `MidpointRounding.AwayFromZero`.

### .NET version

The project targets `.NET 10`, an LTS release suitable for a new ASP.NET Core API. The SDK used during development was `10.0.115`.

### Scope

The exercise does not require authentication, a database, a frontend, Docker or product-management endpoints, so they were intentionally omitted to keep the implementation focused on the requested functionality.

## Tests

The solution includes an independent test project:

```text
PharmacySalesApi.Tests
```

Run the tests with:

```bash
dotnet test
```

The current test suite contains 9 automated tests covering successful sales, discounts, repeated products, nonexistent products, insufficient stock, duplicate sale identifiers, atomicity and request validation.

## Project structure

```text
PharmacySalesApi/
├── Controllers/
├── DTOs/
├── Exceptions/
├── Infrastructure/
├── Models/
├── Services/
├── Validators/
└── Program.cs

PharmacySalesApi.Tests/
├── Services/
└── Validators/
```

## Pending functionality

No pending functionality. All requirements described in the exercise are implemented.

## AI assistance

ChatGPT (OpenAI) was used as development support during the exercise, mainly for discussing architectural alternatives, reviewing implementation decisions, generating initial code suggestions, and reviewing tests and documentation.

All final technical decisions, implementation choices and validation of the resulting behavior were reviewed and performed by the candidate.