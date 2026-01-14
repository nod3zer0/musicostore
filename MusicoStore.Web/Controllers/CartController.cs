using BusinessLayer.DTOs.Order;
using BusinessLayer.Services.Address;
using BusinessLayer.Services.Order;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MusicoStore.Web.Services;
using MusicoStore.Web.ViewModels;

namespace MusicoStore.Web.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;
        private readonly IAddressService _addressService;
        private readonly UserManager<User> _userManager;
        private readonly BusinessLayer.Services.User.IUserService _userService;

        public CartController(
            ICartService cartService,
            IOrderService orderService,
            IAddressService addressService,
            UserManager<User> userManager,
            BusinessLayer.Services.User.IUserService userService)
        {
            _cartService = cartService;
            _orderService = orderService;
            _addressService = addressService;
            _userManager = userManager;
            _userService = userService;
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
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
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
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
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

            // Get applied coupon and discount
            var appliedCoupon = await _cartService.GetAppliedCouponAsync();
            var discountAmount = await _cartService.GetDiscountAmountAsync();

            ViewBag.CartItems = items;
            ViewBag.Total = items.Sum(x => x.Subtotal);
            ViewBag.AppliedCoupon = appliedCoupon;
            ViewBag.DiscountAmount = discountAmount;

            // Check if user is logged in
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = GetCurrentUserId();
                var addresses = await _addressService.GetUserAddressesAsync(userId, CancellationToken.None);
                ViewBag.Addresses = addresses.ToList();
                ViewBag.IsLoggedIn = true;
            }
            else
            {
                ViewBag.IsLoggedIn = false;
            }

            return View();
        }

        /// <summary>
        /// Places an order from the current cart items (for logged-in users)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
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
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Failed to place order: {ex.Message}";
                return RedirectToAction(nameof(Checkout));
            }
        }

        /// <summary>
        /// Places an order as a guest user
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceGuestOrder(GuestCheckoutViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in all required fields.";
                return RedirectToAction(nameof(Checkout));
            }

            var items = await _cartService.GetCartItemsAsync();
            if (!items.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // Create anonymous user
                var userId = await _userService.CreateAnonymousUserAsync(model.Email, CancellationToken.None);

                // Create address for the anonymous user
                var addressDto = new BusinessLayer.DTOs.Address.AddressCreateDTO
                {
                    UserId = userId,
                    Street = model.Street,
                    HouseNumber = model.HouseNumber,
                    City = model.City,
                    PostCode = model.PostCode,
                    State = model.State
                };

                var addressId = await _addressService.CreateAsync(addressDto, CancellationToken.None);

                // Get applied coupon and discount
                var appliedCoupon = await _cartService.GetAppliedCouponAsync();
                var discountAmount = await _cartService.GetDiscountAmountAsync();

                // Create order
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

                var orderId = await _orderService.CreateAsync(orderDto, CancellationToken.None);

                // Mark coupon as used if one was applied
                if (appliedCoupon != null)
                {
                    await _cartService.MarkCouponAsUsedAsync(orderId);
                }

                await _cartService.ClearCartAsync();

                var orderNumber = $"{DateTime.UtcNow:yyyyMMdd}-{orderId:D4}";
                TempData["SuccessMessage"] = $"Order {orderNumber} placed successfully! Order confirmation sent to {model.Email}";
                return RedirectToAction("Index", "Home");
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
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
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
