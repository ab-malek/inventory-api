namespace GroceryInventoryApi.Dtos.Checkout;

public sealed record OrderItemResponse(
    string Barcode,
    string Name,
    string Category,
    int Quantity,
    decimal UnitPrice,
    decimal BasePrice,
    string? DiscountName,
    decimal LineTotal);
