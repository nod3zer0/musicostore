using BusinessLayer.DTOs.Order;
using BusinessLayer.Mappers;
using BusinessLayer.QueryObjects.Order;
using DataAccessLayer.Data;
using DataAccessLayer.Enums;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BusinessLayer.Services.Order;

public class OrderService : IOrderService
{
    private readonly MusicoStoreDBContext _db;
    private readonly ILogger<OrderService> _logger;

    public OrderService(MusicoStoreDBContext db, ILogger<OrderService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IReadOnlyList<OrderDTO>> GetAllAsync(OrderFilterDTO filter, CancellationToken ct)
    {
        var query = OrderQueryBuilder.BuildQuery(_db.Orders, filter);

        var orders = await query
            .Include(o => o.User)
            .OrderByDescending(o => o.OrderDate)
            .Select(o => OrderMapper.ToDto(o))
            .ToListAsync(ct);

        return orders;
    }

    public async Task<OrderDetailDTO?> GetDetailAsync(int id, CancellationToken ct)
    {
        return await _db.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Address)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Where(o => o.Id == id && o.IsActive)
            .Select(o => OrderMapper.ToDetailDto(o))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<int> CreateAsync(OrderCreateDTO dto, CancellationToken ct)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(ct);

        try
        {
            // Validate user exists
            var userExists = await _db.Users.AnyAsync(u => u.Id == dto.UserId && u.IsActive, ct);
            if (!userExists)
            {
                throw new InvalidOperationException($"User with ID {dto.UserId} not found or inactive");
            }

            // Validate address if provided
            if (dto.AddressId.HasValue)
            {
                var addressExists = await _db.Addresses.AnyAsync(
                    a => a.Id == dto.AddressId.Value && a.IsActive, ct);
                if (!addressExists)
                {
                    throw new InvalidOperationException($"Address with ID {dto.AddressId} not found or inactive");
                }
            }

            // Fetch products and validate availability
            var productIds = dto.Items.Select(i => i.ProductId).ToList();
            var products = await _db.Products
                .Where(p => productIds.Contains(p.Id) && p.IsActive)
                .ToDictionaryAsync(p => p.Id, ct);

            // Validate all products exist and have sufficient stock
            foreach (var item in dto.Items)
            {
                if (!products.TryGetValue(item.ProductId, out var product))
                {
                    throw new InvalidOperationException($"Product with ID {item.ProductId} not found or inactive");
                }

                if (product.Stock < item.Quantity)
                {
                    throw new InvalidOperationException(
                        $"Insufficient stock for product '{product.Name}'. Available: {product.Stock}, Requested: {item.Quantity}");
                }
            }

            // Calculate total amount
            decimal totalAmount = dto.Items.Sum(item =>
            {
                var product = products[item.ProductId];
                return product.Price * item.Quantity;
            });

            // Create order
            var order = OrderMapper.FromCreateDto(dto, totalAmount);
            _db.Orders.Add(order);
            await _db.SaveChangesAsync(ct);

            // Create order items and update stock
            foreach (var item in dto.Items)
            {
                var product = products[item.ProductId];

                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    PriceAtPurchase = product.Price,
                    Created = DateTime.UtcNow,
                    IsActive = true
                };

                _db.OrderItems.Add(orderItem);

                // Reduce stock
                product.Stock -= item.Quantity;
                product.Updated = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            _logger.LogInformation("Order {OrderId} created successfully for user {UserId}", order.Id, dto.UserId);
            return order.Id;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(ct);
            _logger.LogError(ex, "Failed to create order for user {UserId}", dto.UserId);
            throw;
        }
    }

    public async Task<bool> UpdateStatusAsync(int id, OrderUpdateDTO dto, CancellationToken ct)
    {
        var order = await _db.Orders
            .FirstOrDefaultAsync(o => o.Id == id && o.IsActive, ct);

        if (order == null)
        {
            _logger.LogWarning("Order {OrderId} not found or inactive", id);
            return false;
        }

        // Validate status transition
        if (!IsValidStatusTransition(order.Status, dto.Status))
        {
            _logger.LogWarning("Invalid status transition from {FromStatus} to {ToStatus} for order {OrderId}",
                order.Status, dto.Status, id);
            throw new InvalidOperationException(
                $"Invalid status transition from '{order.Status}' to '{dto.Status}'");
        }

        // Only allow updates for non-completed/cancelled orders
        if (order.Status == OrderStatus.Delivered ||
            order.Status == OrderStatus.Cancelled)
        {
            _logger.LogWarning("Cannot update order {OrderId} with status {Status}", id, order.Status);
            throw new InvalidOperationException(
                $"Cannot update order with status '{order.Status}'");
        }

        var oldStatus = order.Status;
        OrderMapper.ApplyUpdate(order, dto);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Order {OrderId} status updated from {FromStatus} to {ToStatus}",
            id, oldStatus, dto.Status);
        return true;
    }

    private static bool IsValidStatusTransition(OrderStatus currentStatus, OrderStatus newStatus)
    {
        // Define valid status transitions
        var validTransitions = new Dictionary<OrderStatus, List<OrderStatus>>
        {
            { OrderStatus.Pending, new List<OrderStatus>
                { OrderStatus.Processing, OrderStatus.Cancelled } },
            { OrderStatus.Processing, new List<OrderStatus>
                { OrderStatus.Shipped, OrderStatus.Cancelled } },
            { OrderStatus.Shipped, new List<OrderStatus>
                { OrderStatus.Delivered } },
            { OrderStatus.Delivered, new List<OrderStatus>() },
            { OrderStatus.Cancelled, new List<OrderStatus>() }
        };

        return validTransitions.TryGetValue(currentStatus, out var allowedStatuses)
               && allowedStatuses.Contains(newStatus);
    }

    public async Task<bool> CancelOrderAsync(int id, CancellationToken ct)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(ct);

        try
        {
            var order = await _db.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id && o.IsActive, ct);

            if (order == null)
            {
                return false;
            }

            // Restore stock for all items
            foreach (var item in order.OrderItems)
            {
                var product = await _db.Products.FindAsync(new object[] { item.ProductId }, ct);
                if (product != null)
                {
                    product.Stock += item.Quantity;
                    product.Updated = DateTime.UtcNow;
                }
            }

            order.Status = OrderStatus.Cancelled;
            order.IsActive = false;
            order.Updated = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            _logger.LogInformation("Order {OrderId} cancelled successfully", id);
            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(ct);
            _logger.LogError(ex, "Failed to cancel order {OrderId}", id);
            throw;
        }
    }

    public async Task<IReadOnlyList<OrderDTO>> GetUserOrdersAsync(int userId, CancellationToken ct)
    {
        var filter = new OrderFilterDTO { UserId = userId };
        return await GetAllAsync(filter, ct);
    }

    public async Task<decimal> GetUserTotalSpentAsync(int userId, CancellationToken ct)
    {
        // SQLite doesn't support Sum on decimal, so we need to load data first
        var orders = await _db.Orders
            .Where(o => o.UserId == userId && o.IsActive)
            .Select(o => o.TotalAmount)
            .ToListAsync(ct);

        return orders.Sum();
    }
}
