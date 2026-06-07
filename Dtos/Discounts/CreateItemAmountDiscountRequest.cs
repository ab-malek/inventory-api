using System.ComponentModel.DataAnnotations;

namespace GroceryInventoryApi.Dtos.Discounts;

public sealed class CreateItemAmountDiscountRequest
{
    [Required]
    [MaxLength(50)]
    public string Barcode { get; init; } = string.Empty;

    [Range(0.01, 999999)]
    public decimal Amount { get; init; }

    [MaxLength(100)]
    public string? Name { get; init; }
}
