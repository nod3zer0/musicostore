using BusinessLayer.DTOs.Order;

namespace BusinessLayer.Services.Order;

public interface IOrderService
{
    Task<IReadOnlyList<OrderDTO>> GetAllAsync(OrderFilterDTO filter, CancellationToken ct);
    Task<OrderDetailDTO?> GetDetailAsync(int id, CancellationToken ct);
    Task<int> CreateAsync(OrderCreateDTO dto, CancellationToken ct);
    Task<bool> UpdateStatusAsync(int id, OrderUpdateDTO dto, CancellationToken ct, bool adminOverride = false);
    Task<bool> CancelOrderAsync(int id, CancellationToken ct);
    Task<bool> SoftDeleteAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<OrderDTO>> GetUserOrdersAsync(int userId, CancellationToken ct);
    Task<decimal> GetUserTotalSpentAsync(int userId, CancellationToken ct);
    Task<bool> UpdateOrderAddressAsync(int orderId, int addressId, CancellationToken ct, bool adminOverride = false);
}
