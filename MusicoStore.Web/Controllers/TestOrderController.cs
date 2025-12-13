using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BusinessLayer.Services.Order;
using BusinessLayer.Services.Address;
using BusinessLayer.DTOs.Order;
using DataAccessLayer.Models;
using DataAccessLayer.Data;

namespace MusicoStore.Web.Controllers
{
    [Authorize]
    public class TestOrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IAddressService _addressService;
        private readonly UserManager<User> _userManager;
        private readonly MusicoStoreDBContext _db;
        private readonly ILogger<TestOrderController> _logger;

        public TestOrderController(
            IOrderService orderService,
            IAddressService addressService,
            UserManager<User> userManager,
            MusicoStoreDBContext db,
            ILogger<TestOrderController> logger)
        {
            _orderService = orderService;
            _addressService = addressService;
            _userManager = userManager;
            _db = db;
            _logger = logger;
        }

        // GET: /TestOrder
        public async Task<IActionResult> Index(int? categoryId, CancellationToken ct = default)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Get available products for browsing
            IQueryable<Product> query = _db.Products
                .Where(p => p.IsActive && p.Stock > 0);

            // Filter by category if specified
            if (categoryId.HasValue)
            {
                query = query.Where(p => p.ProductCategories!.Any(pc => pc.CategoryID == categoryId.Value && pc.IsActive));
            }

            var products = await query
                .Take(50)
                .ToListAsync(ct);

            ViewBag.Products = products;
            ViewBag.UserId = user.Id;
            ViewBag.SelectedCategoryId = categoryId;

            return View();
        }

        // POST: /TestOrder/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int[] productIds, int[] quantities, int? addressId, CancellationToken ct = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                if (productIds == null || productIds.Length == 0)
                {
                    TempData["ErrorMessage"] = "Please select at least one product";
                    return RedirectToAction(nameof(Index));
                }

                // Create order items
                var items = new List<OrderItemCreateDTO>();
                for (int i = 0; i < productIds.Length; i++)
                {
                    if (quantities[i] > 0)
                    {
                        items.Add(new OrderItemCreateDTO
                        {
                            ProductId = productIds[i],
                            Quantity = quantities[i]
                        });
                    }
                }

                if (items.Count == 0)
                {
                    TempData["ErrorMessage"] = "Please specify quantities for selected products";
                    return RedirectToAction(nameof(Index));
                }

                // Create order
                var orderDto = new OrderCreateDTO
                {
                    UserId = user.Id,
                    AddressId = addressId,
                    Items = items
                };

                var orderId = await _orderService.CreateAsync(orderDto, ct);

                var orderNumber = $"{DateTime.UtcNow:yyyyMMdd}-{orderId:D4}";
                _logger.LogInformation("Test order {OrderId} created for user {UserId}", orderId, user.Id);
                TempData["SuccessMessage"] = $"Test order {orderNumber} created successfully!";
                return RedirectToAction("Details", "Order", new { id = orderId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating test order");
                TempData["ErrorMessage"] = $"Failed to create order: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
