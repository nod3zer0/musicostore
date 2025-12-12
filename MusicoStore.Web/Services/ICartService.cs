using BusinessLayer.DTOs.CouponCode;
using MusicoStore.Web.Models;

namespace MusicoStore.Web.Services
{
    public interface ICartService
    {
        Task<List<CartItem>> GetCartItemsAsync();
        Task AddToCartAsync(int productId, int quantity = 1);
        Task UpdateQuantityAsync(int productId, int quantity);
        Task RemoveFromCartAsync(int productId);
        Task ClearCartAsync();
        Task<decimal> GetCartTotalAsync();
        Task<decimal> GetCartSubtotalAsync();
        Task<int> GetCartItemCountAsync();

        // Gift card methods
        Task<CouponValidationResultDto> ApplyCouponCodeAsync(string couponCode);
        Task RemoveCouponCodeAsync();
        Task<CouponValidationResultDto?> GetAppliedCouponAsync();
        Task<decimal> GetDiscountAmountAsync();
        Task<decimal> GetFinalTotalAsync();
        Task MarkCouponAsUsedAsync(int orderId);
    }
}
