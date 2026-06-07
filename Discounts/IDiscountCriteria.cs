using GroceryInventoryApi.Models;

namespace GroceryInventoryApi.Discounts;

public interface IDiscountCriteria
{
    bool IsApplicable(Item item);
}
