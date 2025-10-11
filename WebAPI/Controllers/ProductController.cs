using BusinessLayer.DTOs.Product;
using BusinessLayer.Services.Products;
using Microsoft.AspNetCore.Mvc;

namespace MusicoStore.Controllers
{
    [ApiController]
    [Route("product")]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        /*
         ** TODO : Implement filtering based on query parameter Category **
         */
        [HttpGet]
        public async Task<IActionResult> GetAllProducts(
            [FromQuery] string? name,
            [FromQuery] string? description,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] int? manufacturerId,
            [FromQuery] string? manufacturer,
            [FromQuery] bool onlyInStock = true,
            [FromQuery] bool onlyActive = true,
            CancellationToken ct = default)
        {
            var result = await _productService.GetAllAsync(
                name, description, minPrice, maxPrice,
                manufacturerId, manufacturer,
                onlyInStock, onlyActive, ct);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetDetail(int id, CancellationToken ct = default)
        {
            var dto = await _productService.GetDetailAsync(id, ct);
            return dto is null ? NotFound() : Ok(dto);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create([FromForm] ProductCreateDTO dto, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var id = await _productService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetDetail), new { id }, new { id });
        }

        [HttpPut("{id:int}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(int id, [FromForm] ProductUpdateDTO dto, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var ok = await _productService.UpdateAsync(id, dto, ct);
            return ok ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var ok = await _productService.SoftDeleteAsync(id, ct);
            return ok ? NoContent() : NotFound();
        }
    }
}
