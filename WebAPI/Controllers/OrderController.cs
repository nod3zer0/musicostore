using BusinessLayer.Services.Order;
using Microsoft.AspNetCore.Mvc;
using MusicoStore.Mappers;
using MusicoStore.Models.Order;

namespace MusicoStore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrderController> _logger;

        public OrderController(IOrderService orderService, ILogger<OrderController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] OrderFilterModel? filter, CancellationToken ct = default)
        {
            var filterDto = filter != null ? OrderApiMapper.ToFilterDto(filter) : new();
            var dtos = await _orderService.GetAllAsync(filterDto, ct);
            var result = OrderApiMapper.ToModelList(dtos);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetDetail(int id, CancellationToken ct = default)
        {
            var dto = await _orderService.GetDetailAsync(id, ct);
            if (dto is null)
            {
                return NotFound();
            }
            var model = OrderApiMapper.ToDetailModel(dto);

            return Ok(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderCreateModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                var dto = OrderApiMapper.ToCreateDto(model);
                var id = await _orderService.CreateAsync(dto, ct);

                return CreatedAtAction(nameof(GetDetail), new { id }, new { id });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation error creating order");
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromBody] OrderUpdateModel model,
            CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                var dto = OrderApiMapper.ToUpdateDto(model);
                var ok = await _orderService.UpdateStatusAsync(id, dto, ct);

                return ok ? NoContent() : NotFound();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Invalid status transition for order {OrderId}", id);
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct = default)
        {
            var ok = await _orderService.CancelOrderAsync(id, ct);
            return ok ? NoContent() : NotFound();
        }

        [HttpGet("user/{userId:int}")]
        public async Task<IActionResult> GetUserOrders(int userId, CancellationToken ct = default)
        {
            var dtos = await _orderService.GetUserOrdersAsync(userId, ct);
            var result = OrderApiMapper.ToModelList(dtos);

            return Ok(result);
        }

        [HttpGet("user/{userId:int}/total")]
        public async Task<IActionResult> GetUserTotalSpent(int userId, CancellationToken ct = default)
        {
            var total = await _orderService.GetUserTotalSpentAsync(userId, ct);
            return Ok(new { userId, totalSpent = total });
        }

        [HttpPatch("{id:int}/address")]
        public async Task<IActionResult> UpdateOrderAddress(
            int id,
            [FromBody] OrderAddressUpdateModel model,
            CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                var success = await _orderService.UpdateOrderAddressAsync(id, model.AddressId, ct);
                return success ? NoContent() : NotFound();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error updating address for order {OrderId}", id);
                return BadRequest(ex.Message);
            }
        }
    }
}