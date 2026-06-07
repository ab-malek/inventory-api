using GroceryInventoryApi.Discounts;
using GroceryInventoryApi.Exceptions;

namespace GroceryInventoryApi.Services;

public sealed class DiscountService : IDiscountService
{
    private readonly ICatalogService _catalogService;
    private readonly List<DiscountCampaign> _activeDiscounts = new();
    private readonly object _syncRoot = new();

    public DiscountService(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    public IReadOnlyCollection<DiscountCampaign> GetActiveDiscounts()
    {
        lock (_syncRoot)
        {
            return _activeDiscounts.ToList();
        }
    }

    public DiscountCampaign AddCategoryPercentageDiscount(string category, decimal percentage, string? name = null)
    {
        var discount = new DiscountCampaign(
            CreateDiscountId(),
            string.IsNullOrWhiteSpace(name) ? $"{percentage:0.##}% off {category}" : name,
            new CategoryBasedCriteria(category),
            new PercentageBasedStrategy(percentage));

        AddDiscount(discount);
        return discount;
    }

    public DiscountCampaign AddItemAmountDiscount(string barcode, decimal amount, string? name = null)
    {
        var item = _catalogService.FindItem(barcode)
            ?? throw new NotFoundException($"Item with barcode '{barcode}' was not found.");

        var discount = new DiscountCampaign(
            CreateDiscountId(),
            string.IsNullOrWhiteSpace(name) ? $"{amount:C} off {item.Name}" : name,
            new ItemBasedCriteria(barcode),
            new AmountBasedStrategy(amount));

        AddDiscount(discount);
        return discount;
    }

    private void AddDiscount(DiscountCampaign discount)
    {
        lock (_syncRoot)
        {
            _activeDiscounts.Add(discount);
        }
    }

    private static string CreateDiscountId()
    {
        return Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
    }
}
