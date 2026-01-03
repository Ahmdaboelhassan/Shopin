using Order.Dtos;
using Order.Mappers;
using Order.Models;

namespace Order.Mappers;

public static class OrderMapper
{
    public static Models.Order ToEntity(this CreateOrderRequest request)
    {
        if (request == null) return null;

        return new Models.Order
        {
            Id = request.Id,
            OrderDate = request.OrderDate,
            ShippingDate = request.ShippingDate,
            OrderTotal = request.OrderTotal,
            OrderStatus = request.OrderStatus,
            PaymentStatus = request.PaymentStatus,
            TrackingNumber = request.TrackingNumber,
            Carrier = request.Carrier,
            PaymentDate = request.PaymentDate,
            PaymentDueDate = request.PaymentDueDate,
            PhoneNumber = request.PhoneNumber,
            City = request.City,
            StreetAdress = request.StreetAdress,
            State = request.State,
            PostalCode = request.PostalCode,
            Name = request.Name,
            OrderDetals = request.OrderDetals
                .Select(d => d.ToEntity())
                .ToList()
        };
    }

    public static OrderDetail ToEntity(this CreateOrderDetailRequest request)
    {
        if (request == null) 
            return null;

        return new OrderDetail
        {
            Id = request.Id,
            ProductId = request.ProductId,  
            Qty = request.Qty,
            Price = request.Price,
            OrderId = request.OrderId
        };
    }

    public static CreateOrderRequest ToRequest(this Models.Order entity)
    {
        if (entity == null) 
            return null;

        return new CreateOrderRequest
        {
            Id = entity.Id,
            OrderDate = entity.OrderDate,
            ShippingDate = entity.ShippingDate,
            OrderTotal = entity.OrderTotal,
            OrderStatus = entity.OrderStatus,
            PaymentStatus = entity.PaymentStatus,
            TrackingNumber = entity.TrackingNumber,
            Carrier = entity.Carrier,
            PaymentDate = entity.PaymentDate,
            PaymentDueDate = entity.PaymentDueDate,
            PhoneNumber = entity.PhoneNumber,
            City = entity.City,
            StreetAdress = entity.StreetAdress,
            State = entity.State,
            PostalCode = entity.PostalCode,
            Name = entity.Name,
            OrderDetals = entity.OrderDetals
                .Select(d => d.ToRequest())
                .ToList()
        };
    }

    public static CreateOrderDetailRequest ToRequest(this OrderDetail entity)
    {
        if (entity == null) 
            return null;

        return new CreateOrderDetailRequest
        {
            Id = entity.Id,
            ProductId = entity.ProductId,
            Qty = entity.Qty,
            Price = entity.Price,
            OrderId = entity.OrderId
        };
    }
}

