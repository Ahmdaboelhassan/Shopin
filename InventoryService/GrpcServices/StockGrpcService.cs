using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using InventoryService.Data;
using InventoryService.Services;
using StockService;


namespace InventoryService.GrpcServices;

public class StockGrpcService  : StockGrpc.StockGrpcBase
{
    private readonly IStockService _stockService;

    public StockGrpcService(IStockService stockService)
    {
        _stockService = stockService;
    }

    public override async Task<ProductStockResponse> GetProductStock(ProductStockRequest request, ServerCallContext context)
    {
        return await _stockService.GetProductStock(request); 
    }

    public override async Task<Empty> SubtractFromStock(SubtractFromStockRequest request, ServerCallContext context)
    {
        await _stockService.SubtractFromStock(request);
        return new Empty();
    }

}
