using BusinessLayer.Services.Address;
using Microsoft.AspNetCore.Mvc;
using MusicoStore.Mappers;
using MusicoStore.Models.Address;

namespace MusicoStore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AddressController : Controller
    {
        private readonly IAddressService _addressService;
        private readonly ILogger<AddressController> _logger;

        public AddressController(IAddressService addressService, ILogger<AddressController> logger)
        {
            _addressService = addressService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool includeInactive = false, CancellationToken ct = default)
        {
            var dtos = await _addressService.GetAllAsync(includeInactive, ct);
            var result = AddressApiMapper.ToModelList(dtos);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetDetail(int id, CancellationToken ct = default)
        {
            var dto = await _addressService.GetAsync(id, ct);
            if (dto is null)
            {
                return NotFound();
            }
            var model = AddressApiMapper.ToModel(dto);

            return Ok(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AddressCreateModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                var dto = AddressApiMapper.ToCreateDto(model);
                var id = await _addressService.CreateAsync(dto, ct);

                return CreatedAtAction(nameof(GetDetail), new { id }, new { id });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation error creating address");
                return BadRequest(ex.Message);
            }
        }
    }
}