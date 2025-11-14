using BusinessLayer.Services.Category;
using Microsoft.AspNetCore.Mvc;
using MusicoStore.Mappers;
using MusicoStore.Models.Category;

namespace MusicoStore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct = default)
        {
            var dtos = await _categoryService.GetAllAsync(ct);
            var result = CategoryApiMapper.ToModelList(dtos);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetDetail(int id, CancellationToken ct = default)
        {
            var dto = await _categoryService.GetActiveDetailAsync(id, ct);
            if (dto is null)
            {
                return NotFound();
            }
            var model = CategoryApiMapper.ToDetailModel(dto);

            return Ok(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CategoryCreateModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var dto = CategoryApiMapper.ToCreateDto(model);
            var id = await _categoryService.CreateAsync(dto, ct);

            return CreatedAtAction(nameof(GetDetail), new { id }, new { id });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] CategoryUpdateModel model,
            CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var dto = CategoryApiMapper.ToUpdateDto(model);
            var ok = await _categoryService.UpdateAsync(id, dto, allowInactive: false, ct);

            return ok ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var ok = await _categoryService.SoftDeleteAsync(id, ct);
            return ok ? NoContent() : NotFound();
        }
    }
}