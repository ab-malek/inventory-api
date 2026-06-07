namespace GroceryInventoryApi.Models;

public sealed class Receipt
{
    public Receipt(Order order)
    {
        ReceiptId = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        Order = order;
        IssueDate = DateTimeOffset.UtcNow;
    }

    public string ReceiptId { get; }
    public Order Order { get; }
    public DateTimeOffset IssueDate { get; }
}
