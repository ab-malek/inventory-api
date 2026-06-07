using GroceryInventoryApi.Infrastructure;
using GroceryInventoryApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

builder.Services.AddSingleton<ICatalogService, CatalogService>();
builder.Services.AddSingleton<IInventoryService, InventoryService>();
builder.Services.AddSingleton<IDiscountService, DiscountService>();
builder.Services.AddSingleton<ICheckoutService, CheckoutService>();
builder.Services.AddSingleton<IGroceryStoreSystem, GroceryStoreSystem>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

SeedData.Initialize(app.Services.GetRequiredService<IGroceryStoreSystem>());

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
