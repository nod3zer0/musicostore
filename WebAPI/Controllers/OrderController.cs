using System;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MusicoStore.Controllers
{
    [ApiController]
    [Route("order")]
    public class OrderController : Controller
    {
        private readonly MusicoStoreDBContext _dbContext;

        public OrderController(MusicoStoreDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _dbContext.Orders
                .Include(o => o.Address)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.User)
                .AsNoTracking()
                .Select(o => new
                {
                    o.Id,
                    o.OrderDate,
                    o.State,
                    o.TotalAmount,
                    o.Status,
                    o.CreatedAt,
                    o.UpdatedAt,
                    o.UserId,
                    User = o.User != null ? new
                    {
                        o.User.Id,
                        o.User.Username,
                        o.User.Email,
                        o.User.FirstName,
                        o.User.LastName
                    } : null,
                    o.AddressId,
                    Address = o.Address != null ? new
                    {
                        o.Address.Id,
                        o.Address.State,
                        o.Address.PostCode,
                        o.Address.City,
                        o.Address.Street,
                        o.Address.HouseNumber,
                        o.Address.Active
                    } : null,
                    OrderItems = o.OrderItems.Select(oi => new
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
                        } : null
                    }),
                    o.Created,
                    o.Updated,
                    o.IsActive
                })
                .ToListAsync();

            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async System.Threading.Tasks.Task<IActionResult> GetOrderById(int id)
        {
            var order = await _dbContext.Orders
                .Include(o => o.Address)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.User)
                .AsNoTracking()
                .Where(o => o.Id == id)
                .Select(o => new
                {
                    o.Id,
                    o.OrderDate,
                    o.State,
                    o.TotalAmount,
                    o.Status,
                    o.CreatedAt,
                    o.UpdatedAt,
                    o.UserId,
                    User = o.User != null ? new
                    {
                        o.User.Id,
                        o.User.Username,
                        o.User.Email,
                        o.User.FirstName,
                        o.User.LastName
                    } : null,
                    o.AddressId,
                    Address = o.Address != null ? new
                    {
                        o.Address.Id,
                        o.Address.State,
                        o.Address.PostCode,
                        o.Address.City,
                        o.Address.Street,
                        o.Address.HouseNumber
                    } : null,
                    OrderItems = o.OrderItems.Select(oi => new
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
                            oi.Product.Price,
                            oi.Product.Stock
                        } : null
                    }),
                    o.Created,
                    o.Updated,
                    o.IsActive
                })
                .FirstOrDefaultAsync();

            if (order == null)
            {
                return NotFound($"Order with id {id} not found");
            }

            return Ok(order);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var order = new Order
            {
                OrderDate = request.OrderDate,
                State = request.State,
                TotalAmount = request.TotalAmount,
                Status = request.Status,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                AddressId = request.AddressId,
                Created = DateTime.Now,
                IsActive = true
            };

            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, [FromBody] UpdateOrderRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var order = await _dbContext.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound($"Order with id {id} not found");
            }

            order.OrderDate = request.OrderDate;
            order.State = request.State;
            order.TotalAmount = request.TotalAmount;
            order.Status = request.Status;
            order.UpdatedAt = DateTime.Now;
            order.AddressId = request.AddressId;
            order.Updated = DateTime.Now;

            await _dbContext.SaveChangesAsync();

            return Ok(order);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _dbContext.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound($"Order with id {id} not found");
            }

            order.IsActive = false;
            order.Updated = DateTime.Now;
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }

    public class CreateOrderRequest
    {
        public DateTime OrderDate { get; set; }
        public required string State { get; set; }
        public int TotalAmount { get; set; }
        public required string Status { get; set; }
        public int AddressId { get; set; }
    }

    public class UpdateOrderRequest
    {
        public DateTime OrderDate { get; set; }
        public required string State { get; set; }
        public int TotalAmount { get; set; }
        public required string Status { get; set; }
        public int AddressId { get; set; }
    }
}