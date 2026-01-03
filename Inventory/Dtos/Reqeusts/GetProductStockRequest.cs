namespace Inventory.Dtos.Reqeusts;

public class GetProductStockRequest
{
    public int ProductId { get; set; }
    public double Qty  { get; set; }
}
