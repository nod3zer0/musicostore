using System;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MusicoStore.Controllers
{
    [ApiController]
    [Route("category")]
    public class CategoryController : Controller
    {
        private readonly MusicoStoreDBContext _dbContext;

        public CategoryController(MusicoStoreDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories([FromQuery] bool? isActive = null)
        {
            var query = _dbContext.Categories.AsQueryable();

            // Filter by isActive if specified
            if (isActive.HasValue)
            {
                query = query.Where(c => c.IsActive == isActive.Value);
            }

            var categories = await query
                .AsNoTracking()
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Description,
                    c.ParentCategoryID,
                    ParentCategory = c.ParentCategory != null ? new
                    {
                        c.ParentCategory.Id,
                        c.ParentCategory.Name
                    } : null,
                    c.Created,
                    c.Updated,
                    c.IsActive
                })
                .ToListAsync();

            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category = await _dbContext.Categories
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Description,
                    c.ParentCategoryID,
                    ParentCategory = c.ParentCategory != null ? new
                    {
                        c.ParentCategory.Id,
                        c.ParentCategory.Name
                    } : null,
                    SubCategories = c.SubCategories != null ? c.SubCategories.Select(sc => new
                    {
                        sc.Id,
                        sc.Name
                    }) : null,
                    c.Created,
                    c.Updated,
                    c.IsActive
                })
                .FirstOrDefaultAsync();

            if (category == null)
            {
                return NotFound($"Category with id {id} not found");
            }

            return Ok(category);
        }

        [HttpGet("{id}/subcategories")]
        public async Task<IActionResult> GetSubCategories(int id)
        {
            var subCategories = await _dbContext.Categories
                .AsNoTracking()
                .Where(c => c.ParentCategoryID == id)
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Description,
                    c.Created,
                    c.Updated,
                    c.IsActive
                })
                .ToListAsync();

            return Ok(subCategories);
        }

        [HttpGet("{id}/products")]
        public async Task<IActionResult> GetProductsByCategory(int id, [FromQuery] bool onlyActive = true)
        {
            var query = _dbContext.ProductCategories
                .Include(pc => pc.Product)
                .ThenInclude(p => p.Manufacturer)
                .AsNoTracking()
                .Where(pc => pc.CategoryID == id);

            if (onlyActive)
            {
                query = query.Where(pc => pc.IsActive && pc.Product.IsActive);
            }

            var products = await query
                .Select(pc => new
                {
                    pc.Product.Id,
                    pc.Product.Name,
                    pc.Product.Description,
                    pc.Product.Price,
                    pc.Product.Stock,
                    pc.Product.ImageUrl,
                    Manufacturer = pc.Product.Manufacturer != null ? new
                    {
                        pc.Product.Manufacturer.Id,
                        pc.Product.Manufacturer.Name
                    } : null
                })
                .ToListAsync();

            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validate parent category exists if provided
            if (request.ParentCategoryID.HasValue)
            {
                var parentExists = await _dbContext.Categories
                    .AnyAsync(c => c.Id == request.ParentCategoryID.Value && c.IsActive);

                if (!parentExists)
                {
                    return BadRequest($"Parent category with id {request.ParentCategoryID.Value} does not exist or is not active");
                }
            }

            var category = new Category
            {
                Name = request.Name,
                Description = request.Description,
                ParentCategoryID = request.ParentCategoryID,
                Created = DateTime.Now,
                IsActive = true
            };

            _dbContext.Categories.Add(category);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCategoryById), new { id = category.Id }, category);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var category = await _dbContext.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound($"Category with id {id} not found");
            }

            // Validate parent category exists if provided
            if (request.ParentCategoryID.HasValue)
            {
                // Don't allow a category to be its own parent
                if (request.ParentCategoryID.Value == id)
                {
                    return BadRequest("A category cannot be its own parent");
                }

                var parentExists = await _dbContext.Categories
                    .AnyAsync(c => c.Id == request.ParentCategoryID.Value && c.IsActive);

                if (!parentExists)
                {
                    return BadRequest($"Parent category with id {request.ParentCategoryID.Value} does not exist or is not active");
                }
            }

            category.Name = request.Name;
            category.Description = request.Description;
            category.ParentCategoryID = request.ParentCategoryID;
            category.Updated = DateTime.Now;

            await _dbContext.SaveChangesAsync();

            return Ok(category);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _dbContext.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound($"Category with id {id} not found");
            }

            category.IsActive = false;
            category.Updated = DateTime.Now;
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }

    public class CreateCategoryRequest
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public int? ParentCategoryID { get; set; }
    }

    public class UpdateCategoryRequest
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public int? ParentCategoryID { get; set; }
    }
}