using Inventory.Data;
using Inventory.Dtos.Reposnses.Result;
using Inventory.Dtos.Reqeusts;
using Inventory.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Services;

public interface IInventoryService
{
    Task<Result<int>> AddProduct(CreateProductRequest request);
    Task<Result<bool>> GetStock(GetProductStockRequest request);
    Task<Result<int>> SubtractFromStock(CreateProductStockRequest request);
    Task<Result<int>> AddToStock(CreateProductStockRequest request);
    Task<Result<int>> SubtractRangeFromStock(IEnumerable<CreateProductStockRequest> request);
    Task<Result<int>> AddRangeToStock(IEnumerable<CreateProductStockRequest> request);
}

public class InventoryService : IInventoryService
{
    private readonly AppDbContext _context;

    public InventoryService(AppDbContext context) => _context = context;

    public async Task<Result<int>> AddProduct(CreateProductRequest request)
    {
        var newProduct = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price
        };
        
        _context.Products.Add(newProduct);
        await _context.SaveChangesAsync();

        return ResultFactory.Success(newProduct.Id, "Product added successfully");
    }

    public async Task<Result<int>> AddRangeToStock(IEnumerable<CreateProductStockRequest> request)
    {
        var stockEntries = request.Select(r => new ProductsStock
        {
            ProductId = r.ProductId,
            Qty = r.Qty,
            IsInTrns = true
        }).ToList();


        _context.ProductsStocks.AddRange(stockEntries);
        await _context.SaveChangesAsync();
        return ResultFactory.Success(stockEntries.Count, "Add Stock successfully");
    }
    public async Task<Result<int>> SubtractRangeFromStock(IEnumerable<CreateProductStockRequest> request)
    {
        var stockEntries = request.Select(r => new ProductsStock
        {
            ProductId = r.ProductId,
            Qty = r.Qty,
            IsInTrns = false
        }).ToList();


        _context.ProductsStocks.AddRange(stockEntries);
        await _context.SaveChangesAsync();
        return ResultFactory.Success(stockEntries.Count, "Subtract Stock successfully");
    }
    public async Task<Result<int>> AddToStock(CreateProductStockRequest request)
    {
        var productStock = new ProductsStock
        {
            ProductId = request.ProductId,
            Qty = request.Qty,
            IsInTrns = true
        };

        _context.ProductsStocks.Add(productStock);
        await _context.SaveChangesAsync();
        return ResultFactory.Success(productStock.Id, "Subtract Stock successfully");
    }
    public async Task<Result<int>> SubtractFromStock(CreateProductStockRequest request)
    {
        var productStock = new ProductsStock
        {
            ProductId = request.ProductId,
            Qty = request.Qty,
            IsInTrns = false
        };

        _context.ProductsStocks.Add(productStock);
        await _context.SaveChangesAsync();
        return ResultFactory.Success(productStock.Id, "Subtract Stock successfully");
    }

    public async Task<Result<bool>> GetStock(GetProductStockRequest request)
    {
        var productQty = await _context.ProductsStocks
            .Where(p => p.ProductId == request.ProductId)
            .SumAsync(a => a.IsInTrns ? a.Qty : (a.Qty * -1));

        return ResultFactory.Success(productQty > 0);
    }

}
