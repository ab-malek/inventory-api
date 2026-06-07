using GroceryInventoryApi.Exceptions;

namespace GroceryInventoryApi.Services;

public sealed class InventoryService : IInventoryService
{
    private readonly Dictionary<string, int> _stock = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _syncRoot = new();

    public int GetStock(string barcode)
    {
        lock (_syncRoot)
        {
            return _stock.GetValueOrDefault(barcode);
        }
    }

    public void AddStock(string barcode, int quantity)
    {
        lock (_syncRoot)
        {
            _stock[barcode] = GetStockUnsafe(barcode) + quantity;
        }
    }

    public void ReduceStock(string barcode, int quantity)
    {
        lock (_syncRoot)
        {
            var currentStock = GetStockUnsafe(barcode);

            if (quantity > currentStock)
            {
                throw new ConflictException($"Insufficient inventory for barcode '{barcode}'. Available: {currentStock}.");
            }

            _stock[barcode] = currentStock - quantity;
        }
    }

    public void RemoveStockRecord(string barcode)
    {
        lock (_syncRoot)
        {
            _stock.Remove(barcode);
        }
    }

    private int GetStockUnsafe(string barcode)
    {
        return _stock.GetValueOrDefault(barcode);
    }
}
