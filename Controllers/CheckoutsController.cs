using GroceryInventoryApi.Dtos.Checkout;
using GroceryInventoryApi.Mappers;
using GroceryInventoryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GroceryInventoryApi.Controllers;

[ApiController]
[Route("api/checkouts")]
public sealed class CheckoutsController : ControllerBase
{
    private readonly IGroceryStoreSystem _system;

    public CheckoutsController(IGroceryStoreSystem system)
    {
        _system = system;
    }

    [HttpPost]
    public ActionResult<OrderResponse> StartCheckout()
    {
        var order = _system.StartCheckout();
        return CreatedAtAction(nameof(GetCheckoutOrder), new { orderId = order.OrderId }, order.ToResponse());
    }

    [HttpGet("{orderId}")]
    public ActionResult<OrderResponse> GetCheckoutOrder(string orderId)
    {
        return Ok(_system.GetCheckoutOrder(orderId).ToResponse());
    }

    [HttpPost("{orderId}/items")]
    public ActionResult<OrderResponse> AddItem(string orderId, AddOrderItemRequest request)
    {
        var order = _system.AddItemToCheckout(orderId, request.Barcode, request.Quantity);
        return Ok(order.ToResponse());
    }

    [HttpPost("{orderId}/payments")]
    public ActionResult<ReceiptResponse> ProcessPayment(string orderId, PaymentRequest request)
    {
        var receipt = _system.ProcessPayment(orderId, request.PaymentAmount);
        return Ok(receipt.ToResponse());
    }
}
