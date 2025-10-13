using System;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MusicoStore.Controllers
{
    [ApiController]
    [Route("user")]
    public class UserController : Controller
    {
        private readonly MusicoStoreDBContext _dbContext;

        public UserController(MusicoStoreDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _dbContext.Users
                .AsNoTracking()
                .Select(u => new
                {
                    u.Id,
                    u.Username,
                    u.Email,
                    u.FirstName,
                    u.LastName,
                    u.Created,
                    u.Updated,
                    u.IsActive
                })
                .ToListAsync();

            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _dbContext.Users
                .AsNoTracking()
                .Where(u => u.Id == id)
                .Select(u => new
                {
                    u.Id,
                    u.Username,
                    u.Email,
                    u.FirstName,
                    u.LastName,
                    u.Created,
                    u.Updated,
                    u.IsActive
                })
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return NotFound($"User with id {id} not found");
            }

            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Created = DateTime.Now,
                IsActive = true
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _dbContext.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound($"User with id {id} not found");
            }

            user.Username = request.Username;
            user.Email = request.Email;
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Updated = DateTime.Now;

            await _dbContext.SaveChangesAsync();

            return Ok(user);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _dbContext.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound($"User with id {id} not found");
            }

            user.IsActive = false;
            user.Updated = DateTime.Now;
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

            // GET /user/{id}/orders - Get order history for a user
            [HttpGet("{id}/orders")]
            public async Task<IActionResult> GetUserOrderHistory(int id)
            {
                var user = await _dbContext.Users
                    .Include(u => u.Orders)
                        .ThenInclude(o => o.OrderItems)
                            .ThenInclude(oi => oi.Product)
                    .Include(u => u.Orders)
                        .ThenInclude(o => o.Address)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == id && u.IsActive);

                if (user == null)
                {
                    return NotFound($"User with id {id} not found");
                }

                var orders = user.Orders
                    .Where(o => o.IsActive)
                    .OrderByDescending(o => o.OrderDate)
                    .Select(o => new
                    {
                        o.Id,
                        o.OrderDate,
                        o.TotalAmount,
                        o.Status,
                        o.CreatedAt,
                        o.UpdatedAt,
                        o.AddressId,
                        Address = o.Address != null ? new
                        {
                            o.Address.Id,
                            o.Address.City,
                            o.Address.Street,
                            o.Address.HouseNumber
                        } : null,
                        OrderItems = o.OrderItems.Select(oi => new
                        {
                            oi.Id,
                            oi.Quantity,
                            oi.PriceAtPurchase,
                            Product = oi.Product != null ? new
                            {
                                oi.Product.Id,
                                oi.Product.Name,
                                oi.Product.Price
                            } : null
                        })
                    })
                    .ToList();

                return Ok(orders);
            }
    }

    public class CreateUserRequest
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }

    public class UpdateUserRequest
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}