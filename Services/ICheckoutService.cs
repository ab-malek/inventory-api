using GroceryInventoryApi.Models;

namespace GroceryInventoryApi.Services;

public interface ICheckoutService
{
    Order StartOrder();
    Order GetOrder(string orderId);
    Order AddItem(string orderId, Item item, int quantity);
    Receipt ProcessPayment(string orderId, decimal paymentAmount);
}
