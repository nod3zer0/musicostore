using BusinessLayer.DTOs.Order;
using BusinessLayer.Services.Address;
using BusinessLayer.Services.Order;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MusicoStore.Web.Services;

namespace MusicoStore.Web.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;
        private readonly IAddressService _addressService;
        private readonly UserManager<User> _userManager;

        public CartController(
            ICartService cartService,
            IOrderService orderService,
            IAddressService addressService,
            UserManager<User> userManager)
        {
            _cartService = cartService;
            _orderService = orderService;
            _addressService = addressService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _cartService.GetCartItemsAsync();
            return View(items);
        }

        /// <summary>
        /// Adds a product to the shopping cart
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            try
            {
                await _cartService.AddToCartAsync(productId, quantity);
                TempData["SuccessMessage"] = "Product added to cart!";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Updates the quantity of a product in the cart
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
        {
            try
            {
                await _cartService.UpdateQuantityAsync(productId, quantity);
                TempData["SuccessMessage"] = "Cart updated!";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Removes a product from the cart
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Remove(int productId)
        {
            await _cartService.RemoveFromCartAsync(productId);
            TempData["SuccessMessage"] = "Item removed from cart.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Clears all items from the cart
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Clear()
        {
            await _cartService.ClearCartAsync();
            TempData["SuccessMessage"] = "Cart cleared.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Displays the checkout page with cart items and user addresses
        /// </summary>
        public async Task<IActionResult> Checkout()
        {
            var items = await _cartService.GetCartItemsAsync();
            if (!items.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty.";
                return RedirectToAction(nameof(Index));
            }

            var userId = GetCurrentUserId();
            var addresses = await _addressService.GetUserAddressesAsync(userId, CancellationToken.None);

            ViewBag.Addresses = addresses.ToList();
            ViewBag.CartItems = items;
            ViewBag.Total = await _cartService.GetCartTotalAsync();

            return View();
        }

        /// <summary>
        /// Places an order from the current cart items
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(int? addressId)
        {
            var items = await _cartService.GetCartItemsAsync();
            if (!items.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty.";
                return RedirectToAction(nameof(Index));
            }

            if (!addressId.HasValue)
            {
                TempData["ErrorMessage"] = "Please select a shipping address.";
                return RedirectToAction(nameof(Checkout));
            }

            var userId = GetCurrentUserId();

            var orderDto = new OrderCreateDTO
            {
                UserId = userId,
                AddressId = addressId,
                Items = items.Select(item => new OrderItemCreateDTO
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity
                }).ToList()
            };

            try
            {
                var orderId = await _orderService.CreateAsync(orderDto, CancellationToken.None);
                await _cartService.ClearCartAsync();

                var orderNumber = $"{DateTime.UtcNow:yyyyMMdd}-{orderId:D4}";
                TempData["SuccessMessage"] = $"Order {orderNumber} placed successfully!";
                return RedirectToAction("Details", "Order", new { id = orderId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Failed to place order: {ex.Message}";
                return RedirectToAction(nameof(Checkout));
            }
        }

        #region Helper Methods

        /// <summary>
        /// Gets the current authenticated user's ID
        /// </summary>
        private int GetCurrentUserId()
        {
            return int.Parse(_userManager.GetUserId(User)!);
        }

        #endregion
    }
}
