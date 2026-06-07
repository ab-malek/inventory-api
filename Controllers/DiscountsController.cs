using GroceryInventoryApi.Dtos.Discounts;
using GroceryInventoryApi.Mappers;
using GroceryInventoryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GroceryInventoryApi.Controllers;

[ApiController]
[Route("api/discounts")]
public sealed class DiscountsController : ControllerBase
{
    private readonly IGroceryStoreSystem _system;

    public DiscountsController(IGroceryStoreSystem system)
    {
        _system = system;
    }

    [HttpGet]
    public ActionResult<IReadOnlyCollection<DiscountResponse>> GetDiscounts()
    {
        return Ok(_system.GetActiveDiscounts().Select(discount => discount.ToResponse()).ToList());
    }

    [HttpPost("category-percentage")]
    public ActionResult<DiscountResponse> AddCategoryPercentageDiscount(CreateCategoryPercentageDiscountRequest request)
    {
        var discount = _system.AddCategoryPercentageDiscount(request.Category, request.Percentage, request.Name);
        return CreatedAtAction(nameof(GetDiscounts), discount.ToResponse());
    }

    [HttpPost("item-amount")]
    public ActionResult<DiscountResponse> AddItemAmountDiscount(CreateItemAmountDiscountRequest request)
    {
        var discount = _system.AddItemAmountDiscount(request.Barcode, request.Amount, request.Name);
        return CreatedAtAction(nameof(GetDiscounts), discount.ToResponse());
    }
}
