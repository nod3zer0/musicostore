using BusinessLayer.DTOs.Order;
using DataAccessLayer.Enums;
using DataAccessLayer.Models;

namespace BusinessLayer.Mappers;

public static class OrderMapper
{
    public static OrderDTO ToDto(Order order)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        return new OrderDTO
        {
            Id = order.Id,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            UserId = order.UserId,
            UserEmail = order.User?.Email,
            AddressId = order.AddressId,
            Created = order.Created,
            Updated = order.Updated,
            IsActive = order.IsActive
        };
    }

    public static OrderDetailDTO ToDetailDto(Order order)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        return new OrderDetailDTO
        {
            Id = order.Id,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            DiscountAmount = order.DiscountAmount,
            Status = order.Status,
            UserId = order.UserId,
            UserEmail = order.User?.Email,
            AddressId = order.AddressId,
            ShippingAddress = order.Address != null ? AddressMapper.ToDto(order.Address) : null,
            OrderItems = order.OrderItems?
                .Where(oi => oi.IsActive)
                .Select(oi => new OrderItemDTO
                {
                    Id = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product?.Name ?? "Unknown",
                    Quantity = oi.Quantity,
                    PriceAtPurchase = oi.PriceAtPurchase
                })
                .ToList() ?? [],
            Created = order.Created,
            Updated = order.Updated,
            IsActive = order.IsActive
        };
    }

    public static Order FromCreateDto(OrderCreateDTO dto, decimal totalAmount)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        return new Order
        {
            OrderDate = DateTime.UtcNow,
            TotalAmount = totalAmount,
            Status = OrderStatus.Pending,
            UserId = dto.UserId,
            AddressId = dto.AddressId,
            AppliedCouponCodeId = dto.AppliedCouponCodeId,
            DiscountAmount = dto.DiscountAmount,
            Created = DateTime.UtcNow,
            IsActive = true
        };
    }

    public static void ApplyUpdate(Order order, OrderUpdateDTO dto)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        order.Status = dto.Status;
        order.Updated = DateTime.UtcNow;
    }
}
