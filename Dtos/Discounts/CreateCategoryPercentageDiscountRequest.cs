using System.ComponentModel.DataAnnotations;

namespace GroceryInventoryApi.Dtos.Discounts;

public sealed class CreateCategoryPercentageDiscountRequest
{
    [Required]
    [MaxLength(50)]
    public string Category { get; init; } = string.Empty;

    [Range(0.01, 100)]
    public decimal Percentage { get; init; }

    [MaxLength(100)]
    public string? Name { get; init; }
}
