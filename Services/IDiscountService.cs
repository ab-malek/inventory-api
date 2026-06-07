using GroceryInventoryApi.Discounts;

namespace GroceryInventoryApi.Services;

public interface IDiscountService
{
    IReadOnlyCollection<DiscountCampaign> GetActiveDiscounts();
    DiscountCampaign AddCategoryPercentageDiscount(string category, decimal percentage, string? name = null);
    DiscountCampaign AddItemAmountDiscount(string barcode, decimal amount, string? name = null);
}
