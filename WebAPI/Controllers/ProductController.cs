using BusinessLayer.DTOs.Product;
using BusinessLayer.QueryObjects.Product;
using BusinessLayer.Services.Products;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using MusicoStore.Extensions;
using MusicoStore.Mappers;
using MusicoStore.Models.Product;
using System.Security.Claims;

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

        [HttpGet("paged")]
        public async Task<IActionResult> GetAllProductsPaged(
            [FromQuery] ProductFilterModel filter,
            [FromQuery] int page = 1,
            [FromQuery] int? pageSize = null,
            CancellationToken ct = default)
        {
            var dtoFilter = ProductApiMapper.ToFilterDto(filter);

            var pagedDtos = await _productService.GetAllPaginatedAsync(dtoFilter, ct, page, pageSize);

            var result = ProductApiMapper.ToPaginatedModel(pagedDtos);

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

            int? userId = this.GetActorUserId();

            var dto = ProductApiMapper.ToCreateDto(model);
            var id = await _productService.CreateAsync(dto, ct, userId);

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

            int? userId = this.GetActorUserId();

            var dto = ProductApiMapper.ToUpdateDto(model);
            var ok = await _productService.UpdateAsync(id, dto, allowInactive, ct, userId);

            return ok ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            int? userId = this.GetActorUserId();

            var ok = await _productService.SoftDeleteAsync(id, ct, userId);
            return ok ? NoContent() : NotFound();
        }
    }
}
