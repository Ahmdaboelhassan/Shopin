using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Models;

public class ProductsStock
{
    [Key]
    public int Id { get; set; }
    public int ProductId { get; set; }
    public double Qty { get; set; }
    public decimal Price{ get; set; }
    public bool IsInTrns { get; set; }

    [ForeignKey(nameof(ProductId))]
    public Product Product { get; set; }
}
