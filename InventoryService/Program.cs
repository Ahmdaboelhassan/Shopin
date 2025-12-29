using InventoryService.Data;
using InventoryService.GrpcServices;
using InventoryService.Services;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

string conString = builder.Configuration.GetConnectionString("Defaults");

if (string.IsNullOrEmpty(conString))
    throw new InvalidOperationException("Connection string 'Defaults' not found.");

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(conString));
builder.Services.AddScoped<IStockService, StockBLService>();
builder.Services.AddControllers();
builder.Services.AddGrpc();

var app = builder.Build();
app.UseRouting();
app.MapGrpcService<StockGrpcService>();

app.Run();
