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
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("CreateOrder", (CreateOrderRequest request ,IOrderService orderService) =>
{
    return orderService.CreateOrder(request);
});

app.MapGet("GetOrder", (int id, IOrderService orderService) =>
{
    return orderService.GetOrder(id);
});

app.MapGet("GetAllOrders", (IOrderService orderService) =>
{
    return orderService.GetAllOrder();
});

app.Run();
