using GroceryInventoryApi.Models;
using GroceryInventoryApi.Services;

namespace GroceryInventoryApi.Infrastructure;

public static class SeedData
{
    public static void Initialize(IGroceryStoreSystem system)
    {
        system.AddOrUpdateItem(new Item("Apple", "1001", "Produce", 0.75m));
        system.AddOrUpdateItem(new Item("Milk", "2001", "Dairy", 3.49m));
        system.AddOrUpdateItem(new Item("Bread", "3001", "Bakery", 2.99m));
        system.AddOrUpdateItem(new Item("Rice Bag", "4001", "Pantry", 12.50m));

        system.UpdateInventory("1001", 100);
        system.UpdateInventory("2001", 30);
        system.UpdateInventory("3001", 40);
        system.UpdateInventory("4001", 15);

        system.AddCategoryPercentageDiscount("Produce", 10, "10% off Produce");
        system.AddItemAmountDiscount("2001", 0.50m, "$0.50 off Milk");
    }
}
