using GroceryInventoryApi.Dtos.Inventory;
using GroceryInventoryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GroceryInventoryApi.Controllers;

[ApiController]
[Route("api/inventory")]
public sealed class InventoryController : ControllerBase
{
    private readonly IGroceryStoreSystem _system;

    public InventoryController(IGroceryStoreSystem system)
    {
        _system = system;
    }

    [HttpGet("{barcode}")]
    public ActionResult<StockResponse> GetStock(string barcode)
    {
        return Ok(new StockResponse(barcode, _system.GetStock(barcode)));
    }

    [HttpPost("{barcode}/shipments")]
    public ActionResult<StockResponse> AddShipmentStock(string barcode, AddStockRequest request)
    {
        _system.UpdateInventory(barcode, request.Quantity);
        return Ok(new StockResponse(barcode, _system.GetStock(barcode)));
    }
}
