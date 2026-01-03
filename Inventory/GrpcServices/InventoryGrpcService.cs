using Grpc.Core;
using Inventory.Dtos.Reqeusts;
using Inventory.Services;
using InventoryProtoBuf;

namespace Inventory.GrpcServices;

public class InventoryGrpcService : InventoryProtoService.InventoryProtoServiceBase
{
    private readonly IInventoryService _stockService;

    public InventoryGrpcService(IInventoryService stockService)
    {
        _stockService = stockService;
    }

    public async override Task<Result> GetStock(ProductStockRequest request, ServerCallContext context)
    { 
        var result =  await _stockService.GetStock(new GetProductStockRequest
        {
            ProductId = request.ProductId,
            Qty = request.StockQuantity
        });

        return new Result { IsSucceeded = result.IsSuccess };
    }
    public async override Task<Result> SubtractRangeFromStock(SubtractFromStockRequest request, ServerCallContext context)
    {
        var reqeustData = request.Items.Select(i => new CreateProductStockRequest
        {
            ProductId = i.ProductId,
            Qty = i.StockQuantity,
        });
        
        var result = await _stockService.SubtractRangeFromStock(reqeustData);

        return new Result { IsSucceeded = result.IsSuccess };
    }

}
