using Microsoft.EntityFrameworkCore;
using OrderService.Data;

var builder = WebApplication.CreateBuilder(args);

string conString = builder.Configuration.GetConnectionString("Defaults");

if (string.IsNullOrEmpty(conString))
    throw new InvalidOperationException("Connection string 'Defaults' not found.");

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(conString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.Run();
