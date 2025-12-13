using BusinessLayer.DTOs.CouponCode;
using BusinessLayer.Services.CouponCode;
using BusinessLayer.Services.Products;
using MusicoStore.Web.Models;
using System.Text.Json;

namespace MusicoStore.Web.Services
{
    public class CartService : ICartService
    {
        private const string CartSessionKey = "ShoppingCart";
        private const string CouponSessionKey = "AppliedCoupon";
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IProductService _productService;
        private readonly ICouponCodeService _couponCodeService;

        public CartService(
            IHttpContextAccessor httpContextAccessor,
            IProductService productService,
            ICouponCodeService couponCodeService)
        {
            _httpContextAccessor = httpContextAccessor;
            _productService = productService;
            _couponCodeService = couponCodeService;
        }

        private ISession Session => _httpContextAccessor.HttpContext!.Session;

        public async Task<List<CartItem>> GetCartItemsAsync()
        {
            var cartJson = Session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItem>();
            }

            var items = JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();

            // Validate and update cart items with current product data
            var validatedItems = new List<CartItem>();
            foreach (var item in items)
            {
                var product = await _productService.GetDetailAsync(item.ProductId, CancellationToken.None);
                if (product != null && product.IsActive && product.Stock > 0)
                {
                    item.Price = product.Price;
                    item.MaxStock = product.Stock;
                    item.ProductName = product.Name;
                    item.ImageUrl = product.ImageUrl;

                    // Adjust quantity if it exceeds current stock
                    if (item.Quantity > product.Stock)
                    {
                        item.Quantity = product.Stock;
                    }

                    validatedItems.Add(item);
                }
            }

            // Save the validated cart back to session
            if (validatedItems.Count != items.Count)
            {
                SaveCart(validatedItems);
            }

            return validatedItems;
        }

        public async Task AddToCartAsync(int productId, int quantity = 1)
        {
            var product = await _productService.GetDetailAsync(productId, CancellationToken.None);
            if (product == null || !product.IsActive || product.Stock < quantity)
            {
                throw new InvalidOperationException("Product is not available or insufficient stock.");
            }

            var cart = await GetCartItemsAsync();
            var existingItem = cart.FirstOrDefault(x => x.ProductId == productId);

            if (existingItem != null)
            {
                var newQuantity = existingItem.Quantity + quantity;
                if (newQuantity > product.Stock)
                {
                    throw new InvalidOperationException($"Cannot add {quantity} items. Only {product.Stock} in stock.");
                }
                existingItem.Quantity = newQuantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = productId,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = quantity,
                    MaxStock = product.Stock,
                    ImageUrl = product.ImageUrl
                });
            }

            SaveCart(cart);
        }

        public async Task UpdateQuantityAsync(int productId, int quantity)
        {
            if (quantity < 0)
            {
                throw new ArgumentException("Quantity cannot be negative.");
            }

            var cart = await GetCartItemsAsync();
            var item = cart.FirstOrDefault(x => x.ProductId == productId);

            if (item == null)
            {
                return;
            }

            if (quantity == 0)
            {
                await RemoveFromCartAsync(productId);
                return;
            }

            var product = await _productService.GetDetailAsync(productId, CancellationToken.None);
            if (product != null && quantity > product.Stock)
            {
                throw new InvalidOperationException($"Only {product.Stock} items in stock.");
            }

            item.Quantity = quantity;
            SaveCart(cart);
        }

        public async Task RemoveFromCartAsync(int productId)
        {
            var cart = await GetCartItemsAsync();
            cart.RemoveAll(x => x.ProductId == productId);
            SaveCart(cart);
        }

        public async Task ClearCartAsync()
        {
            Session.Remove(CartSessionKey);
            await Task.CompletedTask;
        }

        public async Task<decimal> GetCartSubtotalAsync()
        {
            var items = await GetCartItemsAsync();
            return items.Sum(x => x.Subtotal);
        }

        [Obsolete("Use GetFinalTotalAsync instead which includes discount")]
        public async Task<decimal> GetCartTotalAsync()
        {
            return await GetFinalTotalAsync();
        }

        public async Task<int> GetCartItemCountAsync()
        {
            var items = await GetCartItemsAsync();
            return items.Sum(x => x.Quantity);
        }

        // Gift Card Methods
        public async Task<CouponValidationResultDto> ApplyCouponCodeAsync(string couponCode)
        {
            var validation = await _couponCodeService.ValidateCouponCodeAsync(couponCode);

            if (validation.IsValid)
            {
                var couponJson = JsonSerializer.Serialize(validation);
                Session.SetString(CouponSessionKey, couponJson);
            }

            return validation;
        }

        public async Task RemoveCouponCodeAsync()
        {
            Session.Remove(CouponSessionKey);
            await Task.CompletedTask;
        }

        public async Task<CouponValidationResultDto?> GetAppliedCouponAsync()
        {
            var couponJson = Session.GetString(CouponSessionKey);
            if (string.IsNullOrEmpty(couponJson))
            {
                return null;
            }

            var coupon = JsonSerializer.Deserialize<CouponValidationResultDto>(couponJson);

            // Re-validate the coupon to ensure it's still valid
            if (coupon != null && !string.IsNullOrEmpty(coupon.CouponCode))
            {
                var revalidation = await _couponCodeService.ValidateCouponCodeAsync(coupon.CouponCode);

                if (!revalidation.IsValid)
                {
                    await RemoveCouponCodeAsync();
                    return null;
                }
            }

            return await Task.FromResult(coupon);
        }

        public async Task<decimal> GetDiscountAmountAsync()
        {
            var coupon = await GetAppliedCouponAsync();
            if (coupon == null || !coupon.IsValid)
            {
                return 0;
            }

            var subtotal = await GetCartSubtotalAsync();

            // Discount cannot exceed subtotal
            return Math.Min(coupon.DiscountAmount, subtotal);
        }

        public async Task<decimal> GetFinalTotalAsync()
        {
            var subtotal = await GetCartSubtotalAsync();
            var discount = await GetDiscountAmountAsync();

            return Math.Max(0, subtotal - discount);
        }

        public async Task MarkCouponAsUsedAsync(int orderId)
        {
            var coupon = await GetAppliedCouponAsync();
            if (coupon?.CouponCodeId != null)
            {
                await _couponCodeService.MarkAsUsedAsync(coupon.CouponCodeId.Value, orderId);
            }
        }

        private void SaveCart(List<CartItem> cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);
            Session.SetString(CartSessionKey, cartJson);
        }
    }
}
