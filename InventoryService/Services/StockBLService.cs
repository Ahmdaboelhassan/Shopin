using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using InventoryService.Data;
using InventoryService.Models;
using Microsoft.EntityFrameworkCore;
using StockService;

namespace InventoryService.Services;

public interface IStockService
{
    Task<ProductStockResponse> GetProductStock(ProductStockRequest request);
    Task SubtractFromStock(SubtractFromStockRequest request);
}

public class StockBLService : IStockService
{
    private readonly AppDbContext _context;

    public StockBLService(AppDbContext context) => _context = context;

    public async Task<ProductStockResponse> GetProductStock(ProductStockRequest request)
    {
        var productQty = await _context.ProductsStocks
            .Where(p => p.ProductId == request.ProductId)
            .SumAsync(a => a.IsInTrns ? a.Qty : (a.Qty * -1));

        return new ProductStockResponse
        {
            IsInStock = productQty > 0
        };

    }

    public async Task SubtractFromStock(SubtractFromStockRequest request)
    {
        var stockEntry = new ProductsStock
        {
            ProductId = request.ProductId,
            Qty = request.StockQuantity,
            IsInTrns = true,
        };

        await _context.ProductsStocks.AddAsync(stockEntry);
        await _context.SaveChangesAsync();
    }


}
