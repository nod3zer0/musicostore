using BusinessLayer.DTOs.OrderItem;
using DataAccessLayer.Models;

namespace BusinessLayer.Mappers;

public static class OrderItemMapper
{
    public static OrderItemDTO ToDTO(this OrderItem entity)
    {
        return new OrderItemDTO
        {
            Id = entity.Id,
            Quantity = entity.Quantity,
            PriceAtPurchase = entity.PriceAtPurchase,
            ProductId = entity.ProductId,
            ProductName = entity.Product?.Name,
            OrderId = entity.OrderId,
            Created = entity.Created,
            Updated = entity.Updated,
            IsActive = entity.IsActive
        };
    }

    public static OrderItemDetailDTO ToDetailDTO(this OrderItem entity)
    {
        return new OrderItemDetailDTO
        {
            Id = entity.Id,
            Quantity = entity.Quantity,
            PriceAtPurchase = entity.PriceAtPurchase,
            ProductId = entity.ProductId,
            Product = entity.Product != null ? new OrderItemProductInfo
            {
                Id = entity.Product.Id,
                Name = entity.Product.Name,
                Description = entity.Product.Description,
                Price = entity.Product.Price
            } : null,
            OrderId = entity.OrderId,
            Order = entity.Order != null ? new OrderItemOrderInfo
            {
                Id = entity.Order.Id,
                OrderDate = entity.Order.OrderDate,
                Status = entity.Order.Status.ToString()
            } : null,
            Created = entity.Created,
            Updated = entity.Updated,
            IsActive = entity.IsActive
        };
    }

    public static OrderItem ToEntity(this OrderItemCreateDTO dto)
    {
        return new OrderItem
        {
            Quantity = dto.Quantity,
            PriceAtPurchase = dto.PriceAtPurchase,
            ProductId = dto.ProductId,
            OrderId = dto.OrderId,
            Created = DateTime.Now,
            IsActive = true
        };
    }

    public static void UpdateEntity(this OrderItem entity, OrderItemUpdateDTO dto)
    {
        entity.Quantity = dto.Quantity;
        entity.PriceAtPurchase = dto.PriceAtPurchase;
        entity.ProductId = dto.ProductId;
        entity.OrderId = dto.OrderId;
        entity.Updated = DateTime.Now;
    }
}
