using DataAccessLayer.Data;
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
            var manufacturers = await _dbContext.Manufacturers.ToListAsync();
            return Ok(manufacturers.Select(
                m => new 
                {
                    m.Id,
                    m.Name,
                    m.Description,
                    m.Country,
                    m.Established,
                    m.Created,
                    m.Updated,
                    m.IsActive
                }
            )); 
        }
    }
}
