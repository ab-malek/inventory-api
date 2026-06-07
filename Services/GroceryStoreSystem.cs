using GroceryInventoryApi.Discounts;
using GroceryInventoryApi.Exceptions;
using GroceryInventoryApi.Models;

namespace GroceryInventoryApi.Services;

public sealed class GroceryStoreSystem : IGroceryStoreSystem
{
    private readonly ICatalogService _catalogService;
    private readonly IInventoryService _inventoryService;
    private readonly IDiscountService _discountService;
    private readonly ICheckoutService _checkoutService;

    public GroceryStoreSystem(
        ICatalogService catalogService,
        IInventoryService inventoryService,
        IDiscountService discountService,
        ICheckoutService checkoutService)
    {
        _catalogService = catalogService;
        _inventoryService = inventoryService;
        _discountService = discountService;
        _checkoutService = checkoutService;
    }

    public IReadOnlyCollection<Item> GetCatalogItems()
    {
        return _catalogService.GetItems();
    }

    public Item GetItemByBarcode(string barcode)
    {
        return _catalogService.GetItem(barcode);
    }

    public void AddOrUpdateItem(Item item)
    {
        _catalogService.AddOrUpdateItem(item);
    }

    public bool RemoveItem(string barcode)
    {
        var removed = _catalogService.RemoveItem(barcode);

        if (removed)
        {
            _inventoryService.RemoveStockRecord(barcode);
        }

        return removed;
    }

    public int GetStock(string barcode)
    {
        _catalogService.GetItem(barcode);
        return _inventoryService.GetStock(barcode);
    }

    public void UpdateInventory(string barcode, int quantity)
    {
        if (_catalogService.FindItem(barcode) is null)
        {
            throw new NotFoundException($"Item with barcode '{barcode}' was not found.");
        }

        _inventoryService.AddStock(barcode, quantity);
    }

    public IReadOnlyCollection<DiscountCampaign> GetActiveDiscounts()
    {
        return _discountService.GetActiveDiscounts();
    }

    public DiscountCampaign AddCategoryPercentageDiscount(string category, decimal percentage, string? name = null)
    {
        return _discountService.AddCategoryPercentageDiscount(category, percentage, name);
    }

    public DiscountCampaign AddItemAmountDiscount(string barcode, decimal amount, string? name = null)
    {
        return _discountService.AddItemAmountDiscount(barcode, amount, name);
    }

    public Order StartCheckout()
    {
        return _checkoutService.StartOrder();
    }

    public Order GetCheckoutOrder(string orderId)
    {
        return _checkoutService.GetOrder(orderId);
    }

    public Order AddItemToCheckout(string orderId, string barcode, int quantity)
    {
        var item = _catalogService.GetItem(barcode);
        return _checkoutService.AddItem(orderId, item, quantity);
    }

    public Receipt ProcessPayment(string orderId, decimal paymentAmount)
    {
        return _checkoutService.ProcessPayment(orderId, paymentAmount);
    }
}
