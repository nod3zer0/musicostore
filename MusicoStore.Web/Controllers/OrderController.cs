using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BusinessLayer.Services.Order;
using DataAccessLayer.Models;

namespace MusicoStore.Web.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly UserManager<User> _userManager;
        private readonly ILogger<OrderController> _logger;

        public OrderController(
            IOrderService orderService,
            UserManager<User> userManager,
            ILogger<OrderController> logger)
        {
            _orderService = orderService;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: /Order
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                var orders = await _orderService.GetUserOrdersAsync(user.Id, ct);
                return View(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user orders");
                TempData["ErrorMessage"] = "Failed to load your orders";
                return View(new List<BusinessLayer.DTOs.Order.OrderDTO>());
            }
        }

        // GET: /Order/Details/5
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                var order = await _orderService.GetDetailAsync(id, ct);

                if (order == null)
                {
                    TempData["ErrorMessage"] = "Order not found";
                    return RedirectToAction(nameof(Index));
                }

                // Ensure user can only view their own orders
                if (order.UserId != user.Id)
                {
                    _logger.LogWarning("User {UserId} attempted to access order {OrderId} belonging to user {OrderUserId}",
                        user.Id, id, order.UserId);
                    TempData["ErrorMessage"] = "You do not have permission to view this order";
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
    }
}
