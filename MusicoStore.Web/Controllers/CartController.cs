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

            // Get applied coupon and discount
            var appliedCoupon = await _cartService.GetAppliedCouponAsync();
            var discountAmount = await _cartService.GetDiscountAmountAsync();

            ViewBag.AppliedCoupon = appliedCoupon;
            ViewBag.DiscountAmount = discountAmount;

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

            // Get applied coupon and discount
            var appliedCoupon = await _cartService.GetAppliedCouponAsync();
            var discountAmount = await _cartService.GetDiscountAmountAsync();

            ViewBag.Addresses = addresses.ToList();
            ViewBag.CartItems = items;
            ViewBag.Total = items.Sum(x => x.Subtotal);
            ViewBag.AppliedCoupon = appliedCoupon;
            ViewBag.DiscountAmount = discountAmount;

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

            // Get applied coupon and discount
            var appliedCoupon = await _cartService.GetAppliedCouponAsync();
            var discountAmount = await _cartService.GetDiscountAmountAsync();

            var orderDto = new OrderCreateDTO
            {
                UserId = userId,
                AddressId = addressId,
                Items = items.Select(item => new OrderItemCreateDTO
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity
                }).ToList(),
                AppliedCouponCodeId = appliedCoupon?.CouponCodeId,
                DiscountAmount = discountAmount
            };

            try
            {
                var orderId = await _orderService.CreateAsync(orderDto, CancellationToken.None);

                // Mark coupon as used if one was applied
                if (appliedCoupon != null)
                {
                    await _cartService.MarkCouponAsUsedAsync(orderId);
                }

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

        /// <summary>
        /// Applies a coupon code to the cart
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ApplyCoupon(string couponCode)
        {
            if (string.IsNullOrWhiteSpace(couponCode))
            {
                TempData["ErrorMessage"] = "Please enter a coupon code";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var result = await _cartService.ApplyCouponCodeAsync(couponCode);

                if (result.IsValid)
                {
                    TempData["SuccessMessage"] = "Coupon code applied successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = result.ErrorMessage ?? "Invalid coupon code";
                }
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Failed to apply coupon code";
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Removes the applied coupon from the cart
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> RemoveCoupon()
        {
            await _cartService.RemoveCouponCodeAsync();
            TempData["SuccessMessage"] = "Coupon code removed";
            return RedirectToAction(nameof(Index));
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
