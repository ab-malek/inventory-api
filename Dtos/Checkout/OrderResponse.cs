namespace GroceryInventoryApi.Dtos.Checkout;

public sealed record OrderResponse(
    string OrderId,
    string Status,
    IReadOnlyList<OrderItemResponse> Items,
    decimal Subtotal,
    decimal Total,
    decimal PaymentAmount,
    decimal Change);
