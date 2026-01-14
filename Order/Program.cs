using Microsoft.EntityFrameworkCore;
using Order.Data;
using Order.Dtos;
using Order.Services;

var builder = WebApplication.CreateBuilder(args);

string conString = builder.Configuration.GetConnectionString("Defaults");

if (string.IsNullOrEmpty(conString))
    throw new InvalidOperationException("Connection string 'Defaults' not found.");

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(conString));
builder.Services.AddScoped<IOrderService, Order.Services.OrderService>();
builder.Services.AddScoped<INotificationService, Order.Services.NotificationService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

app.MapPost("CreateOrder", async (CreateOrderRequest request ,IOrderService orderService, INotificationService notificationService ) =>
{
    var result = await orderService.CreateOrder(request);

    if (result == 0)
        return result;

    try {
        Console.WriteLine("Controller Send Messages");
        await notificationService.SendNotifiction("Order Create Succeffully");
    }
    catch
    {
        Console.WriteLine("Error Sending Messages");
    }
    return result;
});

app.MapGet("GetOrder", async (int id, IOrderService orderService) =>
{
    return await orderService.GetOrder(id);
});

app.MapGet("GetAllOrders", async (IOrderService orderService) =>
{
    return await orderService.GetAllOrder();
});

app.MapGet("Check", () =>
{
    return Results.Ok("App Runninng ....");
});

app.MapGet("DataBase", async (AppDbContext context) =>
{
    var result =  context.Database.EnsureCreated();

    return Results.Ok(result);
});


Console.WriteLine("App Running V3.....");

app.Run();
