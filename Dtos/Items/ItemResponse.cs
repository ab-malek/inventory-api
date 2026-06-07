namespace GroceryInventoryApi.Dtos.Items;

public sealed record ItemResponse(
    string Name,
    string Barcode,
    string Category,
    decimal Price,
    int Stock);
