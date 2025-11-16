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

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] AddressUpdateModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                var dto = AddressApiMapper.ToUpdateDto(model);
                var resultId = await _addressService.UpdateAsync(id, dto, ct);

                if (resultId != id)
                {
                    // New address was created
                    return Ok(new {
                        message = "Address updated successfully",
                        newAddressId = resultId,
                        addressReplaced = true
                    });
                }
                else
                {
                    // Existing address was updated
                    return Ok(new {
                        message = "Address updated successfully",
                        addressId = resultId,
                        addressReplaced = false
                    });
                }
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error updating address {AddressId}", id);
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> SoftDelete(int id, CancellationToken ct = default)
        {
            try
            {
                var success = await _addressService.SoftDeleteAsync(id, ct);
                return success ? NoContent() : NotFound();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error deleting address {AddressId}", id);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("user/{userId:int}")]
        public async Task<IActionResult> GetUserAddresses(int userId, CancellationToken ct = default)
        {
            var dtos = await _addressService.GetUserAddressesAsync(userId, ct);
            var result = AddressApiMapper.ToModelList(dtos);

            return Ok(result);
        }

        [HttpGet("user/{userId:int}/default")]
        public async Task<IActionResult> GetDefaultAddress(int userId, CancellationToken ct = default)
        {
            var dto = await _addressService.GetDefaultAddressAsync(userId, ct);
            if (dto == null)
            {
                return NotFound(new { message = "No default address found for user" });
            }

            var model = AddressApiMapper.ToModel(dto);
            return Ok(model);
        }

        [HttpPatch("user/{userId:int}/default/{addressId:int}")]
        public async Task<IActionResult> SetDefaultAddress(int userId, int addressId, CancellationToken ct = default)
        {
            try
            {
                var success = await _addressService.SetDefaultAddressAsync(userId, addressId, ct);
                return success ? NoContent() : NotFound();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error setting default address {AddressId} for user {UserId}", addressId, userId);
                return BadRequest(ex.Message);
            }
        }
    }
}