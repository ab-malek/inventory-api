using System.ComponentModel.DataAnnotations;

namespace GroceryInventoryApi.Dtos.Checkout;

public sealed class AddOrderItemRequest
{
    [Required]
    [MaxLength(50)]
    public string Barcode { get; init; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Quantity { get; init; }
}
