using GroceryInventoryApi.Discounts;
using GroceryInventoryApi.Exceptions;
using GroceryInventoryApi.Models;

namespace GroceryInventoryApi.Services;

public sealed class CheckoutService : ICheckoutService
{
    private readonly IDiscountService _discountService;
    private readonly IInventoryService _inventoryService;
    private readonly Dictionary<string, Order> _orders = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _syncRoot = new();

    public CheckoutService(IDiscountService discountService, IInventoryService inventoryService)
    {
        _discountService = discountService;
        _inventoryService = inventoryService;
    }

    public Order StartOrder()
    {
        var order = new Order();

        lock (_syncRoot)
        {
            _orders[order.OrderId] = order;
        }

        return order;
    }

    public Order GetOrder(string orderId)
    {
        lock (_syncRoot)
        {
            return _orders.GetValueOrDefault(orderId)
                ?? throw new NotFoundException($"Checkout order '{orderId}' was not found.");
        }
    }

    public Order AddItem(string orderId, Item item, int quantity)
    {
        lock (_syncRoot)
        {
            var order = GetOrderUnsafe(orderId);
            var availableAfterCart = _inventoryService.GetStock(item.Barcode) - order.GetQuantityForBarcode(item.Barcode);

            if (quantity > availableAfterCart)
            {
                throw new ConflictException($"Insufficient inventory. Available for this order: {availableAfterCart}.");
            }

            var orderItem = new OrderItem(item, quantity);
            order.AddItem(orderItem);
            ApplyBestDiscount(order, orderItem);
            return order;
        }
    }

    public Receipt ProcessPayment(string orderId, decimal paymentAmount)
    {
        lock (_syncRoot)
        {
            var order = GetOrderUnsafe(orderId);

            if (!order.Items.Any())
            {
                throw new BadRequestException("Cannot finish an empty order.");
            }

            order.SetPayment(paymentAmount);

            if (order.CalculateChange() < 0)
            {
                throw new BadRequestException("Payment is less than the order total.");
            }

            foreach (var orderItem in order.Items)
            {
                _inventoryService.ReduceStock(orderItem.Item.Barcode, orderItem.Quantity);
            }

            order.Complete();
            return new Receipt(order);
        }
    }

    private Order GetOrderUnsafe(string orderId)
    {
        return _orders.GetValueOrDefault(orderId)
            ?? throw new NotFoundException($"Checkout order '{orderId}' was not found.");
    }

    private void ApplyBestDiscount(Order order, OrderItem orderItem)
    {
        var basePrice = orderItem.CalculatePrice();
        DiscountCampaign? bestDiscount = null;
        var bestPrice = basePrice;

        foreach (var discount in _discountService.GetActiveDiscounts().Where(discount => discount.IsApplicable(orderItem.Item)))
        {
            var discountedPrice = orderItem.CalculatePriceWithDiscount(discount);

            if (discountedPrice < bestPrice)
            {
                bestPrice = discountedPrice;
                bestDiscount = discount;
            }
        }

        if (bestDiscount is not null)
        {
            order.ApplyDiscount(orderItem, bestDiscount);
        }
    }
}
