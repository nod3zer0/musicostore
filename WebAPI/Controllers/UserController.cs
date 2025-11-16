using BusinessLayer.Services.User;
using Microsoft.AspNetCore.Mvc;
using MusicoStore.Mappers;
using MusicoStore.Models.User;

namespace MusicoStore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers(CancellationToken ct = default)
        {
            var dtos = await _userService.GetAllAsync(ct);
            var models = dtos.Select(UserApiMapper.ToModel).ToList();
            return Ok(models);
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetAllActiveUsers(CancellationToken ct = default)
        {
            var dtos = await _userService.GetAllActiveAsync(ct);
            var models = dtos.Select(UserApiMapper.ToModel).ToList();
            return Ok(models);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct = default)
        {
            var dto = await _userService.GetDetailAsync(id, ct);
            if (dto is null)
            {
                return NotFound();
            }

            var model = UserApiMapper.ToDetailModel(dto);
            return Ok(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserCreateModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var dto = UserApiMapper.ToCreateDto(model);
            var id = await _userService.CreateAsync(dto, ct);

            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UserUpdateModel model,
            [FromQuery] bool allowInactive = false,
            CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var dto = UserApiMapper.ToUpdateDto(model);
            var ok = await _userService.UpdateAsync(id, dto, allowInactive, ct);

            return ok ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var ok = await _userService.SoftDeleteAsync(id, ct);
            return ok ? NoContent() : NotFound();
        }
    }
}