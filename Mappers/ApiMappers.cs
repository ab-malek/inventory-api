using GroceryInventoryApi.Discounts;
using GroceryInventoryApi.Dtos.Checkout;
using GroceryInventoryApi.Dtos.Discounts;
using GroceryInventoryApi.Dtos.Items;
using GroceryInventoryApi.Models;

namespace GroceryInventoryApi.Mappers;

public static class ApiMappers
{
    public static ItemResponse ToResponse(this Item item, int stock)
    {
        return new ItemResponse(item.Name, item.Barcode, item.Category, item.Price, stock);
    }

    public static DiscountResponse ToResponse(this DiscountCampaign discount)
    {
        return new DiscountResponse(discount.DiscountId, discount.Name);
    }

    public static OrderResponse ToResponse(this Order order)
    {
        var items = order.Items.Select(orderItem =>
        {
            var discount = order.GetAppliedDiscount(orderItem);
            var lineTotal = discount is null
                ? orderItem.CalculatePrice()
                : orderItem.CalculatePriceWithDiscount(discount);

            return new OrderItemResponse(
                orderItem.Item.Barcode,
                orderItem.Item.Name,
                orderItem.Item.Category,
                orderItem.Quantity,
                orderItem.Item.Price,
                orderItem.CalculatePrice(),
                discount?.Name,
                lineTotal);
        }).ToList();

        return new OrderResponse(
            order.OrderId,
            order.Status.ToString(),
            items,
            order.CalculateSubtotal(),
            order.CalculateTotal(),
            order.PaymentAmount,
            order.CalculateChange());
    }

    public static ReceiptResponse ToResponse(this Receipt receipt)
    {
        return new ReceiptResponse(receipt.ReceiptId, receipt.IssueDate, receipt.Order.ToResponse());
    }
}
