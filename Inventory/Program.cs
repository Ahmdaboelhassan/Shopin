using Inventory.Data;
using Inventory.Endpoints;
using Inventory.Services;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

string conString = builder.Configuration.GetConnectionString("Defaults");

if (string.IsNullOrEmpty(conString))
    throw new InvalidOperationException("Connection string 'Defaults' not found.");

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(conString));
builder.Services.AddScoped<IInventoryService, Inventory.Services.InventoryService>();
builder.Services.AddGrpc();
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(8080, o =>
        o.Protocols = HttpProtocols.Http1);

    options.ListenAnyIP(6060, o =>
        o.Protocols = HttpProtocols.Http2);
});

var app = builder.Build();
app.UseRouting();
Console.WriteLine("App Running V2 ...");
app.MapGet("Database", (AppDbContext data) =>
{
    var ret = data.Database.EnsureCreated();

    return ret;    
});


app.MapInventoryEndPoints();
app.Run();
