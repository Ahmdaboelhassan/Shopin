using Inventory.Dtos.Reqeusts;
using Inventory.GrpcServices;
using Inventory.Services;

namespace Inventory.Endpoints;

public static class InventoryEndPoints
{
    public static void MapInventoryEndPoints(this IEndpointRouteBuilder app)
    {
        // Grpc Services
        app.MapGrpcService<InventoryGrpcService>();


        // RestApi Endpoints 

        app.MapPost("/api/AddProduct", async (CreateProductRequest request, IInventoryService inventoryService) =>
        {
            return await inventoryService.AddProduct(request);
        });

        app.MapPost("/api/AddStock", async (CreateProductStockRequest request, IInventoryService inventoryService) =>
        {
            return await inventoryService.AddToStock(request);
        });

        app.MapPost("/api/AddRangeToStock", async (IEnumerable<CreateProductStockRequest> request, IInventoryService inventoryService) =>
        {
            return await inventoryService.AddRangeToStock(request);
        });
    }

}
