using System.ComponentModel.DataAnnotations;

namespace Order.Dtos;

public class CreateOrderRequest
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime ShippingDate { get; set; }
    public double OrderTotal { get; set; }
    public string? OrderStatus { get; set; }
    public string? PaymentStatus { get; set; }
    public string? TrackingNumber { get; set; }
    public string? Carrier { get; set; }
    public DateTime PaymentDate { get; set; }
    public DateTime PaymentDueDate { get; set; }
    public string PhoneNumber { get; set; }
    public string City { get; set; }
    public string StreetAdress { get; set; }
    public string State { get; set; }
    public string PostalCode { get; set; }
    public string Name { get; set; }
    public ICollection<CreateOrderDetailRequest> OrderDetals { get; set; } = new HashSet<CreateOrderDetailRequest>();
}

public class CreateOrderDetailRequest
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public double Qty { get; set; }
    public decimal Price { get; set; }
    public int OrderId { get; set; }
}

