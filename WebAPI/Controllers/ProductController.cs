using BusinessLayer.DTOs.Product;
using BusinessLayer.QueryObjects.Product;
using BusinessLayer.Services.Products;
using Microsoft.AspNetCore.Mvc;
using MusicoStore.Mappers;
using MusicoStore.Models.Product;

namespace MusicoStore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts(
            [FromQuery] ProductFilterModel filter,
            CancellationToken ct = default)
        {
            var dtoFilter = ProductApiMapper.ToFilterDto(filter);
            var dtos = await _productService.GetAllAsync(dtoFilter, ct);
            var result = ProductApiMapper.ToModelList(dtos);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetDetail(int id, CancellationToken ct = default)
        {
            var dto = await _productService.GetDetailAsync(id, ct);
            if (dto is null)
            {
                return NotFound();
            }
            var model = ProductApiMapper.ToDetailModel(dto);

            return Ok(model);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create([FromForm] ProductCreateModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var dto = ProductApiMapper.ToCreateDto(model);
            var id = await _productService.CreateAsync(dto, ct);

            return CreatedAtAction(nameof(GetDetail), new { id }, new { id });
        }

        [HttpPut("{id:int}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(
            int id, 
            [FromForm] ProductUpdateModel model, 
            [FromQuery] bool allowInactive = false, 
            CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var dto = ProductApiMapper.ToUpdateDto(model);
            var ok = await _productService.UpdateAsync(id, dto, allowInactive, ct);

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
