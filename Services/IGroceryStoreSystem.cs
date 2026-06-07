using GroceryInventoryApi.Discounts;
using GroceryInventoryApi.Models;

namespace GroceryInventoryApi.Services;

public interface IGroceryStoreSystem
{
    IReadOnlyCollection<Item> GetCatalogItems();
    Item GetItemByBarcode(string barcode);
    void AddOrUpdateItem(Item item);
    bool RemoveItem(string barcode);
    int GetStock(string barcode);
    void UpdateInventory(string barcode, int quantity);
    IReadOnlyCollection<DiscountCampaign> GetActiveDiscounts();
    DiscountCampaign AddCategoryPercentageDiscount(string category, decimal percentage, string? name = null);
    DiscountCampaign AddItemAmountDiscount(string barcode, decimal amount, string? name = null);
    Order StartCheckout();
    Order GetCheckoutOrder(string orderId);
    Order AddItemToCheckout(string orderId, string barcode, int quantity);
    Receipt ProcessPayment(string orderId, decimal paymentAmount);
}
