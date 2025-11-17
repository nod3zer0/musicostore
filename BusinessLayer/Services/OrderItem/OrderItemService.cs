using BusinessLayer.DTOs.OrderItem;
using BusinessLayer.Mappers;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BusinessLayer.Services.OrderItem;

public class OrderItemService : IOrderItemService
{
    private readonly MusicoStoreDBContext _db;
    private readonly ILogger<OrderItemService> _logger;

    public OrderItemService(MusicoStoreDBContext db, ILogger<OrderItemService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IReadOnlyList<OrderItemDTO>> GetAllAsync(CancellationToken ct = default)
    {
        _logger.LogInformation("Getting all order items");

        var orderItems = await _db.OrderItems
            .AsNoTracking()
            .Include(oi => oi.Product)
            .Include(oi => oi.Order)
            .Where(oi => oi.IsActive)
            .Select(oi => oi.ToDTO())
            .ToListAsync(ct);

        return orderItems;
    }

    public async Task<OrderItemDetailDTO?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        _logger.LogInformation("Getting order item with ID {OrderItemId}", id);

        var orderItem = await _db.OrderItems
            .AsNoTracking()
            .Include(oi => oi.Product)
            .Include(oi => oi.Order)
            .Where(oi => oi.Id == id && oi.IsActive)
            .FirstOrDefaultAsync(ct);

        if (orderItem == null)
        {
            _logger.LogWarning("Order item with ID {OrderItemId} not found", id);
            return null;
        }

        return orderItem.ToDetailDTO();
    }

    public async Task<IReadOnlyList<OrderItemDTO>> GetByOrderIdAsync(int orderId, CancellationToken ct = default)
    {
        _logger.LogInformation("Getting order items for order ID {OrderId}", orderId);

        var orderItems = await _db.OrderItems
            .AsNoTracking()
            .Include(oi => oi.Product)
            .Where(oi => oi.OrderId == orderId && oi.IsActive)
            .Select(oi => oi.ToDTO())
            .ToListAsync(ct);

        return orderItems;
    }

    public async Task<int> CreateAsync(OrderItemCreateDTO dto, CancellationToken ct = default)
    {
        _logger.LogInformation("Creating new order item for order ID {OrderId}", dto.OrderId);

        // Validate that the product exists
        var productExists = await _db.Products
            .AnyAsync(p => p.Id == dto.ProductId && p.IsActive, ct);

        if (!productExists)
        {
            _logger.LogWarning("Product with ID {ProductId} not found or inactive", dto.ProductId);
            throw new InvalidOperationException($"Product with ID {dto.ProductId} not found or inactive");
        }

        // Validate that the order exists
        var orderExists = await _db.Orders
            .AnyAsync(o => o.Id == dto.OrderId && o.IsActive, ct);

        if (!orderExists)
        {
            _logger.LogWarning("Order with ID {OrderId} not found or inactive", dto.OrderId);
            throw new InvalidOperationException($"Order with ID {dto.OrderId} not found or inactive");
        }

        var orderItem = dto.ToEntity();
        _db.OrderItems.Add(orderItem);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Order item created with ID {OrderItemId}", orderItem.Id);
        return orderItem.Id;
    }

    public async Task<bool> UpdateAsync(int id, OrderItemUpdateDTO dto, CancellationToken ct = default)
    {
        _logger.LogInformation("Updating order item with ID {OrderItemId}", id);

        var orderItem = await _db.OrderItems.FindAsync(new object[] { id }, ct);

        if (orderItem == null || !orderItem.IsActive)
        {
            _logger.LogWarning("Order item with ID {OrderItemId} not found or inactive", id);
            return false;
        }

        // Validate that the product exists
        var productExists = await _db.Products
            .AnyAsync(p => p.Id == dto.ProductId && p.IsActive, ct);

        if (!productExists)
        {
            _logger.LogWarning("Product with ID {ProductId} not found or inactive", dto.ProductId);
            throw new InvalidOperationException($"Product with ID {dto.ProductId} not found or inactive");
        }

        // Validate that the order exists
        var orderExists = await _db.Orders
            .AnyAsync(o => o.Id == dto.OrderId && o.IsActive, ct);

        if (!orderExists)
        {
            _logger.LogWarning("Order with ID {OrderId} not found or inactive", dto.OrderId);
            throw new InvalidOperationException($"Order with ID {dto.OrderId} not found or inactive");
        }

        orderItem.UpdateEntity(dto);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Order item with ID {OrderItemId} updated successfully", id);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        _logger.LogInformation("Soft deleting order item with ID {OrderItemId}", id);

        var orderItem = await _db.OrderItems.FindAsync(new object[] { id }, ct);

        if (orderItem == null || !orderItem.IsActive)
        {
            _logger.LogWarning("Order item with ID {OrderItemId} not found or already inactive", id);
            return false;
        }

        orderItem.IsActive = false;
        orderItem.Updated = DateTime.Now;
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Order item with ID {OrderItemId} soft deleted successfully", id);
        return true;
    }
}
