using System.ComponentModel.DataAnnotations;

namespace GroceryInventoryApi.Dtos.Items;

public sealed class ItemRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Barcode { get; init; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Category { get; init; } = string.Empty;

    [Range(0.01, 999999)]
    public decimal Price { get; init; }
}
