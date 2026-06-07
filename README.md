
# Grocery Inventory API

ASP.NET Core Web API backend for a grocery inventory and checkout system.

## Run

```powershell
dotnet run --project GroceryInventoryApi.csproj --urls http://localhost:5028
```

OpenAPI is available in development at:

```text
http://localhost:5028/openapi/v1.json
```

## Main Endpoints

### Catalog

```http
GET /api/catalog
GET /api/catalog/{barcode}
POST /api/catalog
PUT /api/catalog/{barcode}
DELETE /api/catalog/{barcode}
```

### Inventory

```http
GET /api/inventory/{barcode}
POST /api/inventory/{barcode}/shipments
```

### Discounts

```http
GET /api/discounts
POST /api/discounts/category-percentage
POST /api/discounts/item-amount
```

### Checkout

```http
POST /api/checkouts
GET /api/checkouts/{orderId}
POST /api/checkouts/{orderId}/items
POST /api/checkouts/{orderId}/payments
```

## Architecture

The API preserves the object-oriented design from the original grocery store system:

- Facade: `GroceryStoreSystem`
- Services: catalog, inventory, discount, checkout
- Strategy pattern: discount calculation strategies
- Criteria pattern: item/category discount applicability
- DTOs and mappers: stable HTTP contract separate from domain objects
- Middleware: centralized exception-to-ProblemDetails responses

## Production Notes

The current backend uses in-memory storage to keep the first API implementation focused. Before a real production deployment, add persistent storage such as SQL Server, PostgreSQL, or SQLite through EF Core, then replace the in-memory service implementations with repository-backed implementations.
