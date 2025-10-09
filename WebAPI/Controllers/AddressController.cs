using System;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MusicoStore.Controllers
{
    [ApiController]
    [Route("address")]
    public class AddressController : Controller
    {
        private readonly MusicoStoreDBContext _dbContext;

        public AddressController(MusicoStoreDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAddresses()
        {
            var addresses = await _dbContext.Addresses
                .Include(a => a.Order)
                .AsNoTracking()
                .Select(a => new
                {
                    a.Id,
                    a.State,
                    a.PostCode,
                    a.City,
                    a.Street,
                    a.HouseNumber,
                    a.OrderId,
                    Order = a.Order != null ? new
                    {
                        a.Order.Id,
                        a.Order.OrderDate,
                        a.Order.Status
                    } : null,
                    a.Created,
                    a.Updated,
                    a.IsActive
                })
                .ToListAsync();

            return Ok(addresses);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAddressById(int id)
        {
            var address = await _dbContext.Addresses
                .Include(a => a.Order)
                .AsNoTracking()
                .Where(a => a.Id == id)
                .Select(a => new
                {
                    a.Id,
                    a.State,
                    a.PostCode,
                    a.City,
                    a.Street,
                    a.HouseNumber,
                    a.OrderId,
                    Order = a.Order != null ? new
                    {
                        a.Order.Id,
                        a.Order.OrderDate,
                        a.Order.Status
                    } : null,
                    a.Created,
                    a.Updated,
                    a.IsActive
                })
                .FirstOrDefaultAsync();

            if (address == null)
            {
                return NotFound($"Address with id {id} not found");
            }

            return Ok(address);
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveAddresses()
        {
            var addresses = await _dbContext.Addresses
                .AsNoTracking()
                .Where(a => a.IsActive)
                .Select(a => new
                {
                    a.Id,
                    a.State,
                    a.PostCode,
                    a.City,
                    a.Street,
                    a.HouseNumber,
                    a.OrderId,
                    a.Created,
                    a.Updated,
                    a.IsActive
                })
                .ToListAsync();

            return Ok(addresses);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAddress([FromBody] CreateAddressRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var address = new Address
            {
                State = request.State,
                PostCode = request.PostCode,
                City = request.City,
                Street = request.Street,
                HouseNumber = request.HouseNumber,
                OrderId = request.OrderId,
                Created = DateTime.Now,
                IsActive = true
            };

            _dbContext.Addresses.Add(address);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAddressById), new { id = address.Id }, address);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAddress(int id, [FromBody] UpdateAddressRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var address = await _dbContext.Addresses.FindAsync(id);
            if (address == null)
            {
                return NotFound($"Address with id {id} not found");
            }

            address.State = request.State;
            address.PostCode = request.PostCode;
            address.City = request.City;
            address.Street = request.Street;
            address.HouseNumber = request.HouseNumber;
            address.OrderId = request.OrderId;
            address.Updated = DateTime.Now;

            await _dbContext.SaveChangesAsync();

            return Ok(address);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAddress(int id)
        {
            var address = await _dbContext.Addresses.FindAsync(id);
            if (address == null)
            {
                return NotFound($"Address with id {id} not found");
            }

            address.IsActive = false;
            address.Updated = DateTime.Now;
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }

    public class CreateAddressRequest
    {
        public required string State { get; set; }
        public int PostCode { get; set; }
        public required string City { get; set; }
        public required string Street { get; set; }
        public required string HouseNumber { get; set; }
        public int OrderId { get; set; }
    }

    public class UpdateAddressRequest
    {
        public required string State { get; set; }
        public int PostCode { get; set; }
        public required string City { get; set; }
        public required string Street { get; set; }
        public required string HouseNumber { get; set; }
        public int OrderId { get; set; }
    }
}