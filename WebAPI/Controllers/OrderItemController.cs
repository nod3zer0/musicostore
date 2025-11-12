using System;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MusicoStore.Controllers
{
    [ApiController]
    [Route("orderitem")]
    public class OrderItemController : Controller
    {
        private readonly MusicoStoreDBContext _dbContext;

        public OrderItemController(MusicoStoreDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrderItems()
        {
            var orderItems = await _dbContext.OrderItems
                .Include(oi => oi.Product)
                .Include(oi => oi.Order)
                .AsNoTracking()
                .Select(oi => new
                {
                    oi.Id,
                    oi.Quantity,
                    oi.PriceAtPurchase,
                    oi.ProductId,
                    Product = oi.Product != null ? new
                    {
                        oi.Product.Id,
                        oi.Product.Name,
                        oi.Product.Description,
                        oi.Product.Price
                    } : null,
                    oi.OrderId,
                    Order = oi.Order != null ? new
                    {
                        oi.Order.Id,
                        oi.Order.OrderDate,
                        oi.Order.Status
                    } : null,
                    oi.Created,
                    oi.Updated,
                    oi.IsActive
                })
                .ToListAsync();

            return Ok(orderItems);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderItemById(int id)
        {
            var orderItem = await _dbContext.OrderItems
                .Include(oi => oi.Product)
                .Include(oi => oi.Order)
                .AsNoTracking()
                .Where(oi => oi.Id == id)
                .Select(oi => new
                {
                    oi.Id,
                    oi.Quantity,
                    oi.PriceAtPurchase,
                    oi.ProductId,
                    Product = oi.Product != null ? new
                    {
                        oi.Product.Id,
                        oi.Product.Name,
                        oi.Product.Description,
                        oi.Product.Price
                    } : null,
                    oi.OrderId,
                    Order = oi.Order != null ? new
                    {
                        oi.Order.Id,
                        oi.Order.OrderDate,
                        oi.Order.Status
                    } : null,
                    oi.Created,
                    oi.Updated,
                    oi.IsActive
                })
                .FirstOrDefaultAsync();

            if (orderItem == null)
            {
                return NotFound($"OrderItem with id {id} not found");
            }

            return Ok(orderItem);
        }

        [HttpGet("order/{orderId}")]
        public async Task<IActionResult> GetOrderItemsByOrderId(int orderId)
        {
            var orderItems = await _dbContext.OrderItems
                .Include(oi => oi.Product)
                .AsNoTracking()
                .Where(oi => oi.OrderId == orderId)
                .Select(oi => new
                {
                    oi.Id,
                    oi.Quantity,
                    oi.PriceAtPurchase,
                    oi.ProductId,
                    Product = oi.Product != null ? new
                    {
                        oi.Product.Id,
                        oi.Product.Name,
                        oi.Product.Description,
                        oi.Product.Price
                    } : null,
                    oi.Created,
                    oi.Updated,
                    oi.IsActive
                })
                .ToListAsync();

            return Ok(orderItems);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderItem([FromBody] CreateOrderItemRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var orderItem = new OrderItem
            {
                Quantity = request.Quantity,
                PriceAtPurchase = request.PriceAtPurchase,
                ProductId = request.ProductId,
                OrderId = request.OrderId,
                Created = DateTime.Now,
                IsActive = true
            };

            _dbContext.OrderItems.Add(orderItem);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOrderItemById), new { id = orderItem.Id }, orderItem);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrderItem(int id, [FromBody] UpdateOrderItemRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var orderItem = await _dbContext.OrderItems.FindAsync(id);
            if (orderItem == null)
            {
                return NotFound($"OrderItem with id {id} not found");
            }

            orderItem.Quantity = request.Quantity;
            orderItem.PriceAtPurchase = request.PriceAtPurchase;
            orderItem.ProductId = request.ProductId;
            orderItem.OrderId = request.OrderId;
            orderItem.Updated = DateTime.Now;

            await _dbContext.SaveChangesAsync();

            return Ok(orderItem);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrderItem(int id)
        {
            var orderItem = await _dbContext.OrderItems.FindAsync(id);
            if (orderItem == null)
            {
                return NotFound($"OrderItem with id {id} not found");
            }

            orderItem.IsActive = false;
            orderItem.Updated = DateTime.Now;
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }

    public class CreateOrderItemRequest
    {
        public int Quantity { get; set; }
        public decimal PriceAtPurchase { get; set; }
        public int ProductId { get; set; }
        public int OrderId { get; set; }
    }

    public class UpdateOrderItemRequest
    {
        public int Quantity { get; set; }
        public decimal PriceAtPurchase { get; set; }
        public int ProductId { get; set; }
        public int OrderId { get; set; }
    }
}