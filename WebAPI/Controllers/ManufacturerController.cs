using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MusicoStore.Controllers
{
    [ApiController]
    [Route("manufacturer")]
    public class ManufacturerController : Controller
    {
        private readonly MusicoStoreDBContext _dbContext;

        public ManufacturerController(MusicoStoreDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllManufacturers()
        {
            var manufacturers = await _dbContext.Manufacturers
                .AsNoTracking()
                .ToListAsync();

            return Ok(manufacturers.Select(
                m => new 
                {
                    m.Id,
                    m.Name,
                    m.Description,
                    m.Country,
                    m.Website,
                    m.Created,
                    m.Updated,
                    m.IsActive
                }
            )); 
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetAllActiveManufacturers()
        {
            var manufacturers = await _dbContext.Manufacturers
                .AsNoTracking()
                .Where(m => m.IsActive == true)
                .ToListAsync();

            return Ok(manufacturers.Select(
                m => new
                {
                    m.Id,
                    m.Name,
                    m.Description,
                    m.Country,
                    m.Website,
                    m.Created,
                    m.Updated,
                    m.IsActive
                }
            ));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var m = await _dbContext.Manufacturers
                .AsNoTracking()
                .Where(x => x.Id == id && x.IsActive)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Description,
                    x.Country,
                    x.Website,
                    x.Created,
                    x.Updated,
                    x.IsActive
                })
                .FirstOrDefaultAsync();

            return m is null ? NotFound() : Ok(m);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Manufacturer input)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var entity = new Manufacturer
            {
                Name = input.Name?.Trim() ?? string.Empty,
                Description = input.Description?.Trim(),
                Country = input.Country.Trim(),
                Website = string.IsNullOrWhiteSpace(input.Website) ? string.Empty : input.Website.Trim(),
                IsActive = true,
                Created = DateTime.UtcNow
            };

            _dbContext.Manufacturers.Add(entity);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, new
            {
                entity.Id,
                entity.Name,
                entity.Description,
                entity.Country,
                entity.Website,
                entity.Created,
                entity.Updated,
                entity.IsActive
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Manufacturer input)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var entity = await _dbContext.Manufacturers.FirstOrDefaultAsync(m => m.Id == id && m.IsActive);
            if (entity is null) return NotFound();

            entity.Name = input.Name?.Trim() ?? entity.Name;
            entity.Description = input.Description?.Trim();
            entity.Country = (input.Country ?? entity.Country).ToUpperInvariant();
            entity.Website = string.IsNullOrWhiteSpace(input.Website) ? string.Empty : input.Website.Trim();
            entity.Updated = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                entity.Id,
                entity.Name,
                entity.Description,
                entity.Country,
                entity.Website,
                entity.Created,
                entity.Updated,
                entity.IsActive
            });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _dbContext.Manufacturers.FirstOrDefaultAsync(m => m.Id == id);
            if (entity is null) return NotFound();

            entity.IsActive = false;
            entity.Updated = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("{id:int}/restore")]
        public async Task<IActionResult> Restore(int id)
        {
            var entity = await _dbContext.Manufacturers.FirstOrDefaultAsync(m => m.Id == id);
            if (entity is null) return NotFound();

            entity.IsActive = true;
            entity.Updated = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
