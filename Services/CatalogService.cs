using GroceryInventoryApi.Exceptions;
using GroceryInventoryApi.Models;

namespace GroceryInventoryApi.Services;

public sealed class CatalogService : ICatalogService
{
    private readonly Dictionary<string, Item> _items = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _syncRoot = new();

    public IReadOnlyCollection<Item> GetItems()
    {
        lock (_syncRoot)
        {
            return _items.Values.OrderBy(item => item.Name).ToList();
        }
    }

    public Item GetItem(string barcode)
    {
        return FindItem(barcode) ?? throw new NotFoundException($"Item with barcode '{barcode}' was not found.");
    }

    public Item? FindItem(string barcode)
    {
        lock (_syncRoot)
        {
            return _items.GetValueOrDefault(barcode);
        }
    }

    public void AddOrUpdateItem(Item item)
    {
        lock (_syncRoot)
        {
            _items[item.Barcode] = item;
        }
    }

    public bool RemoveItem(string barcode)
    {
        lock (_syncRoot)
        {
            return _items.Remove(barcode);
        }
    }
}
