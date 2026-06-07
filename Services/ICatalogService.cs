using GroceryInventoryApi.Models;

namespace GroceryInventoryApi.Services;

public interface ICatalogService
{
    IReadOnlyCollection<Item> GetItems();
    Item GetItem(string barcode);
    Item? FindItem(string barcode);
    void AddOrUpdateItem(Item item);
    bool RemoveItem(string barcode);
}
