using BusinessLayer.DTOs.OrderItem;

namespace BusinessLayer.Services.OrderItem;

public interface IOrderItemService
{
    Task<IReadOnlyList<OrderItemDTO>> GetAllAsync(CancellationToken ct = default);
    Task<OrderItemDetailDTO?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<OrderItemDTO>> GetByOrderIdAsync(int orderId, CancellationToken ct = default);
    Task<int> CreateAsync(OrderItemCreateDTO dto, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, OrderItemUpdateDTO dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
