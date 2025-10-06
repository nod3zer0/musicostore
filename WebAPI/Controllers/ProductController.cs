using DataAccessLayer.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MusicoStore.Controllers
{
    [ApiController]
    [Route("product")]
    public class ProductController : Controller
    {
        private readonly MusicoStoreDBContext _dbContext;

        public ProductController(MusicoStoreDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _dbContext.Products
                .AsNoTracking()
                .Select(a => new
                {
                    a.Id,
                    a.Name,
                    a.Description,
                    a.Price,
                    a.Stock,
                    a.ManufacturerId,
                    ManufacturerName = a.Manufacturer != null ? a.Manufacturer.Name : "",
                    a.Created,
                    a.Updated,
                    a.IsActive
                })
                .ToListAsync();

            return Ok(products);
        }
    }
}
