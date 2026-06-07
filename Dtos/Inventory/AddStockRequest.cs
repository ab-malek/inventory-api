using System.ComponentModel.DataAnnotations;

namespace GroceryInventoryApi.Dtos.Inventory;

public sealed class AddStockRequest
{
    [Range(1, int.MaxValue)]
    public int Quantity { get; init; }
}
