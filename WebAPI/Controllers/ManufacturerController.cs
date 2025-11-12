using BusinessLayer.Services.Manufacturer;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicoStore.Mappers;
using MusicoStore.Models.Manufacturer;

namespace MusicoStore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ManufacturerController : Controller
    {
        private readonly IManufacturerService _manufacturerService;

        public ManufacturerController(IManufacturerService manufacturerService)
        {
            _manufacturerService = manufacturerService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllManufacturers(CancellationToken ct = default)
        {
            var dtos = await _manufacturerService.GetAllAsync(ct);
            var models = dtos.Select(ManufacturerApiMapper.ToModel).ToList();
            return Ok(models);
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetAllActiveManufacturers(CancellationToken ct = default)
        {
            var dtos = await _manufacturerService.GetAllActiveAsync(ct);
            var models = dtos.Select(ManufacturerApiMapper.ToModel).ToList();
            return Ok(models);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct = default)
        {
            var dto = await _manufacturerService.GetDetailAsync(id, ct);
            if (dto is null)
            {
                return NotFound();
            }

            var model = ManufacturerApiMapper.ToDetailModel(dto);
            return Ok(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ManufacturerCreateModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var dto = ManufacturerApiMapper.ToCreateDto(model);
            var id = await _manufacturerService.CreateAsync(dto, ct);

            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id, 
            [FromBody] ManufacturerUpdateModel model, 
            [FromQuery] bool allowInactive = false, 
            CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var dto = ManufacturerApiMapper.ToUpdateDto(model);
            var ok = await _manufacturerService.UpdateAsync(id, dto, allowInactive, ct);

            return ok ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var ok = await _manufacturerService.SoftDeleteAsync(id, ct);
            return ok ? NoContent() : NotFound();
        }
    }
}
