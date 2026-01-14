using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BusinessLayer.Services.Order;
using BusinessLayer.Services.Address;
using BusinessLayer.DTOs.Order;
using DataAccessLayer.Enums;

namespace MusicoStore.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrderManagementController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IAddressService _addressService;
        private readonly ILogger<OrderManagementController> _logger;

        public OrderManagementController(
            IOrderService orderService,
            IAddressService addressService,
            ILogger<OrderManagementController> logger)
        {
            _orderService = orderService;
            _addressService = addressService;
            _logger = logger;
        }

        // GET: Admin/OrderManagement
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            try
            {
                var orders = await _orderService.GetAllAsync(new OrderFilterDTO(), ct);
                return View(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading orders");
                TempData["ErrorMessage"] = "Failed to load orders";
                return View(new List<OrderDTO>());
            }
        }

        // GET: Admin/OrderManagement/Details/5
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            try
            {
                var order = await _orderService.GetDetailAsync(id, ct);
                if (order == null)
                {
                    TempData["ErrorMessage"] = "Order not found";
                    return RedirectToAction(nameof(Index));
                }

                return View(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading order details for order {OrderId}", id);
                TempData["ErrorMessage"] = "Failed to load order details";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Admin/OrderManagement/Edit/5
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            try
            {
                var order = await _orderService.GetDetailAsync(id, ct);
                if (order == null)
                {
                    TempData["ErrorMessage"] = "Order not found";
                    return RedirectToAction(nameof(Index));
                }

                // Get user's addresses for dropdown
                var addresses = await _addressService.GetUserAddressesAsync(order.UserId, ct);
                ViewBag.Addresses = addresses;
                ViewBag.OrderStatuses = Enum.GetValues(typeof(OrderStatus));

                return View(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading order for edit {OrderId}", id);
                TempData["ErrorMessage"] = "Failed to load order";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/OrderManagement/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, OrderStatus status, int? addressId, CancellationToken ct = default)
        {
            try
            {
                // Update order status with admin override to bypass validation
                var updateDto = new OrderUpdateDTO { Status = status };
                var statusUpdated = await _orderService.UpdateStatusAsync(id, updateDto, ct, adminOverride: true);

                if (!statusUpdated)
                {
                    TempData["ErrorMessage"] = "Failed to update order status";
                    return RedirectToAction(nameof(Edit), new { id });
                }

                // Update address if provided and different (with admin override)
                if (addressId.HasValue)
                {
                    var addressUpdated = await _orderService.UpdateOrderAddressAsync(id, addressId.Value, ct, adminOverride: true);
                    if (!addressUpdated)
                    {
                        _logger.LogWarning("Failed to update address for order {OrderId}", id);
                    }
                }

                _logger.LogInformation("Admin updated order {OrderId} with override permissions", id);
                TempData["SuccessMessage"] = "Order updated successfully";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation error updating order {OrderId}", id);
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Edit), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating order {OrderId}", id);
                TempData["ErrorMessage"] = "Failed to update order";
                return RedirectToAction(nameof(Edit), new { id });
            }
        }

        // POST: Admin/OrderManagement/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct = default)
        {
            try
            {
                var success = await _orderService.CancelOrderAsync(id, ct);

                if (success)
                {
                    _logger.LogInformation("Admin cancelled order {OrderId}", id);
                    TempData["SuccessMessage"] = "Order cancelled successfully";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to cancel order";
                }

                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling order {OrderId}", id);
                TempData["ErrorMessage"] = "Failed to cancel order";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            try
            {
                var success = await _orderService.SoftDeleteAsync(id, ct);

                if (success)
                {
                    _logger.LogInformation("Admin soft deleted order {OrderId}", id);
                    TempData["SuccessMessage"] = "Order deleted successfully";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to delete order";
                    return RedirectToAction(nameof(Details), new { id });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting order {OrderId}", id);
                TempData["ErrorMessage"] = "Failed to delete order";
                return RedirectToAction(nameof(Details), new { id });
            }
        }
    }
}
