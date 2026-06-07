namespace GroceryInventoryApi.Discounts;

public interface IDiscountCalculationStrategy
{
    decimal CalculateDiscountedPrice(decimal originalPrice);
}
