using Inventory.Data;
using Inventory.Endpoints;
using Inventory.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

string conString = builder.Configuration.GetConnectionString("Defaults");

if (string.IsNullOrEmpty(conString))
    throw new InvalidOperationException("Connection string 'Defaults' not found.");

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(conString));
builder.Services.AddScoped<IInventoryService, Inventory.Services.InventoryService>();
builder.Services.AddGrpc();

var app = builder.Build();
app.UseRouting();
app.MapInventoryEndPoints();
app.Run();
