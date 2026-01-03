namespace Inventory.Dtos.Reqeusts;

public class CreateProductStockRequest
{
    public int ProductId { get; set; }
    public double Qty { get; set; }
}
