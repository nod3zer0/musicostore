using BusinessLayer.DTOs.Order;
using MusicoStore.Models.Order;

namespace MusicoStore.Mappers;

public static class OrderApiMapper
{
    public static OrderModel ToModel(OrderDTO dto)
    {
        if (dto == null)
            return new OrderModel();

        return new OrderModel
        {
            Id = dto.Id,
            OrderDate = dto.OrderDate,
            TotalAmount = dto.TotalAmount,
            Status = dto.Status,
            UserId = dto.UserId,
            UserEmail = dto.UserEmail,
            Created = dto.Created
        };
    }

    public static List<OrderModel> ToModelList(IEnumerable<OrderDTO> dtos)
    {
        if (dtos == null)
            return new List<OrderModel>();

        return dtos.Select(ToModel).ToList();
    }

    public static OrderDetailModel ToDetailModel(OrderDetailDTO dto)
    {
        if (dto == null)
            return new OrderDetailModel();

        return new OrderDetailModel
        {
            Id = dto.Id,
            OrderDate = dto.OrderDate,
            TotalAmount = dto.TotalAmount,
            Status = dto.Status,
            UserId = dto.UserId,
            UserEmail = dto.UserEmail,
            AddressId = dto.AddressId,
            ShippingAddress = dto.ShippingAddress != null
                ? AddressApiMapper.ToModel(dto.ShippingAddress)
                : null,
            OrderItems = dto.OrderItems.Select(ToItemModel).ToList(),
            Created = dto.Created,
            Updated = dto.Updated
        };
    }

    public static OrderItemModel ToItemModel(OrderItemDTO dto)
    {
        return new OrderItemModel
        {
            Id = dto.Id,
            ProductId = dto.ProductId,
            ProductName = dto.ProductName,
            Quantity = dto.Quantity,
            PriceAtPurchase = dto.PriceAtPurchase,
            Subtotal = dto.Subtotal
        };
    }

    public static OrderCreateDTO ToCreateDto(OrderCreateModel model)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        return new OrderCreateDTO
        {
            UserId = model.UserId,
            AddressId = model.AddressId,
            Items = model.Items.Select(i => new OrderItemCreateDTO
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity
            }).ToList()
        };
    }

    public static OrderUpdateDTO ToUpdateDto(OrderUpdateModel model)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        return new OrderUpdateDTO
        {
            Status = model.Status
        };
    }

    public static OrderFilterDTO ToFilterDto(OrderFilterModel model)
    {
        if (model == null)
            return new OrderFilterDTO();

        return new OrderFilterDTO
        {
            UserId = model.UserId,
            Status = model.Status,
            FromDate = model.FromDate,
            ToDate = model.ToDate,
            MinAmount = model.MinAmount,
            MaxAmount = model.MaxAmount,
            IncludeInactive = model.IncludeInactive
        };
    }
}
