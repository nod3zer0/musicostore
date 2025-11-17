using BusinessLayer.DTOs.OrderItem;
using BusinessLayer.Services.OrderItem;
using Microsoft.AspNetCore.Mvc;

namespace MusicoStore.Controllers
{
    [ApiController]
    [Route("orderitem")]
    public class OrderItemController : Controller
    {
        private readonly IOrderItemService _orderItemService;

        public OrderItemController(IOrderItemService orderItemService)
        {
            _orderItemService = orderItemService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrderItems()
        {
            var orderItems = await _orderItemService.GetAllAsync();
            return Ok(orderItems);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderItemById(int id)
        {
            var orderItem = await _orderItemService.GetByIdAsync(id);

            if (orderItem == null)
            {
                return NotFound($"OrderItem with id {id} not found");
            }

            return Ok(orderItem);
        }

        [HttpGet("order/{orderId}")]
        public async Task<IActionResult> GetOrderItemsByOrderId(int orderId)
        {
            var orderItems = await _orderItemService.GetByOrderIdAsync(orderId);
            return Ok(orderItems);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderItem([FromBody] OrderItemCreateDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var id = await _orderItemService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetOrderItemById), new { id }, new { id });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrderItem(int id, [FromBody] OrderItemUpdateDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var success = await _orderItemService.UpdateAsync(id, dto);
                if (!success)
                {
                    return NotFound($"OrderItem with id {id} not found");
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrderItem(int id)
        {
            var success = await _orderItemService.DeleteAsync(id);
            if (!success)
            {
                return NotFound($"OrderItem with id {id} not found");
            }

            return NoContent();
        }
    }
}