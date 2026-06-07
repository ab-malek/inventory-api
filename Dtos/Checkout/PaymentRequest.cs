using System.ComponentModel.DataAnnotations;

namespace GroceryInventoryApi.Dtos.Checkout;

public sealed class PaymentRequest
{
    [Range(0.01, 999999999)]
    public decimal PaymentAmount { get; init; }
}
