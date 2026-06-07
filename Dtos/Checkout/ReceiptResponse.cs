namespace GroceryInventoryApi.Dtos.Checkout;

public sealed record ReceiptResponse(
    string ReceiptId,
    DateTimeOffset IssueDate,
    OrderResponse Order);
