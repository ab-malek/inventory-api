namespace GroceryInventoryApi.Services;

public interface IInventoryService
{
    int GetStock(string barcode);
    void AddStock(string barcode, int quantity);
    void ReduceStock(string barcode, int quantity);
    void RemoveStockRecord(string barcode);
}
