using GroceryInventoryApi.Dtos.Items;
using GroceryInventoryApi.Mappers;
using GroceryInventoryApi.Models;
using GroceryInventoryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GroceryInventoryApi.Controllers;

[ApiController]
[Route("api/catalog")]
public sealed class CatalogController : ControllerBase
{
    private readonly IGroceryStoreSystem _system;

    public CatalogController(IGroceryStoreSystem system)
    {
        _system = system;
    }

    [HttpGet]
    public ActionResult<IReadOnlyCollection<ItemResponse>> GetItems()
    {
        var items = _system
            .GetCatalogItems()
            .Select(item => item.ToResponse(_system.GetStock(item.Barcode)))
            .ToList();

        return Ok(items);
    }

    [HttpGet("{barcode}")]
    public ActionResult<ItemResponse> GetItem(string barcode)
    {
        var item = _system.GetItemByBarcode(barcode);
        return Ok(item.ToResponse(_system.GetStock(item.Barcode)));
    }

    [HttpPut("{barcode}")]
    public ActionResult<ItemResponse> AddOrUpdateItem(string barcode, ItemRequest request)
    {
        var item = new Item(request.Name, barcode, request.Category, request.Price);
        _system.AddOrUpdateItem(item);

        return Ok(item.ToResponse(_system.GetStock(item.Barcode)));
    }

    [HttpPost]
    public ActionResult<ItemResponse> AddItem(ItemRequest request)
    {
        var item = new Item(request.Name, request.Barcode, request.Category, request.Price);
        _system.AddOrUpdateItem(item);

        return CreatedAtAction(nameof(GetItem), new { barcode = item.Barcode }, item.ToResponse(_system.GetStock(item.Barcode)));
    }

    [HttpDelete("{barcode}")]
    public IActionResult RemoveItem(string barcode)
    {
        if (!_system.RemoveItem(barcode))
        {
            return NotFound();
        }

        return NoContent();
    }
}
