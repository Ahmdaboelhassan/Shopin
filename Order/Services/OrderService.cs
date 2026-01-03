using Grpc.Net.Client;

using Order.Mappers;
using Order.Dtos;
using Order.Data;
using Microsoft.EntityFrameworkCore;
using Order.Models;
using System.Collections.Generic;
using InventoryProtoBuf;



namespace Order.Services;

public interface IOrderService
{
    Task<int> CreateOrder(CreateOrderRequest request);
    Task<CreateOrderRequest> GetOrder(int id);
    Task<List<CreateOrderRequest>> GetAllOrder();
}

public class OrderService : IOrderService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _conif;

    public OrderService(AppDbContext context, IConfiguration conif)
    {
        _context = context;
        _conif = conif;
    }

    public async Task<int> CreateOrder(CreateOrderRequest request)
    {
        var inventoryServiceAdress = _conif.GetSection("Services")["InventoryService"];

        if (string.IsNullOrEmpty(inventoryServiceAdress))
            throw new Exception("Inventory Service is not configured.");

        if (!request.OrderDetals.Any())
        {
            throw new InvalidOperationException("Please Provide A Details");
        }

        var channel = GrpcChannel.ForAddress(inventoryServiceAdress);
        var client = new InventoryProtoService.InventoryProtoServiceClient(channel);

        try
        {
            var reply = client.GetStock(new ProductStockRequest()
            {
                ProductId = request.OrderDetals.First().ProductId,
                StockQuantity = request.OrderDetals.First().Qty
            });

            if (!reply.IsSucceeded)
            {
                Console.WriteLine(" QTY Not Availbale");
                return 0;
            }

            var orderEntity = request.ToEntity();
            _context.Orders.Add(orderEntity);
            await _context.SaveChangesAsync();

            return orderEntity.Id;
        }
        catch (Exception ex)
        {
            Console.WriteLine($" --> Couldnot call GRPC Server {ex.Message}");
            return 0;
        }
    }

    public async Task<CreateOrderRequest> GetOrder(int id)
    {
        var order = await _context.Orders
            .Include(d => d.OrderDetals)
            .FirstOrDefaultAsync(c => c.Id == id);

        return order.ToRequest();
    }

    public async Task<List<CreateOrderRequest>> GetAllOrder()
    {
        var orders = await _context.Orders
            .Include(d => d.OrderDetals)
            .Select(o => o.ToRequest())
            .ToListAsync();

        return orders;
    }
}




