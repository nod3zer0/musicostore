using BusinessLayer.Services.CouponCode;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace Tests.Services
{
    public class CouponCodeServiceTests : IDisposable
    {
        private readonly MusicoStoreDBContext _dbContext;
        private readonly CouponCodeService _couponCodeService;

        public CouponCodeServiceTests()
        {
            var options = new DbContextOptionsBuilder<MusicoStoreDBContext>()
                .UseInMemoryDatabase($"CouponCodeTestDb_{Guid.NewGuid()}")
                .Options;

            _dbContext = new MusicoStoreDBContext(options);
            _couponCodeService = new CouponCodeService(_dbContext);
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }

        [Fact]
        public async Task ValidateCouponCodeAsync_WithValidCode_ReturnsValid()
        {
            // Arrange
            var giftCard = new GiftCard
            {
                Name = "Test Gift Card",
                DiscountAmount = 200,
                ValidFrom = DateTime.UtcNow.AddDays(-1),
                ValidTo = DateTime.UtcNow.AddMonths(1),
                IsActive = true,
                Created = DateTime.UtcNow
            };

            var coupon = new CouponCode
            {
                Code = "VALID123",
                GiftCard = giftCard,
                IsUsed = false,
                IsActive = true,
                Created = DateTime.UtcNow
            };

            _dbContext.GiftCards.Add(giftCard);
            _dbContext.CouponCodes.Add(coupon);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _couponCodeService.ValidateCouponCodeAsync("VALID123", CancellationToken.None);

            // Assert
            Assert.True(result.IsValid);
            Assert.Equal(200, result.DiscountAmount);
            Assert.Equal("VALID123", result.CouponCode);
        }

        [Fact]
        public async Task ValidateCouponCodeAsync_WithUsedCode_ReturnsInvalid()
        {
            // Arrange
            var giftCard = new GiftCard
            {
                Name = "Test Gift Card",
                DiscountAmount = 200,
                ValidFrom = DateTime.UtcNow.AddDays(-1),
                ValidTo = DateTime.UtcNow.AddMonths(1),
                IsActive = true,
                Created = DateTime.UtcNow
            };

            var coupon = new CouponCode
            {
                Code = "USED123",
                GiftCard = giftCard,
                IsUsed = true,
                UsedInOrderId = 1,
                IsActive = true,
                Created = DateTime.UtcNow
            };

            _dbContext.GiftCards.Add(giftCard);
            _dbContext.CouponCodes.Add(coupon);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _couponCodeService.ValidateCouponCodeAsync("USED123", CancellationToken.None);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains("already been used", result.ErrorMessage);
        }

        [Fact]
        public async Task ValidateCouponCodeAsync_WithExpiredCode_ReturnsInvalid()
        {
            // Arrange
            var giftCard = new GiftCard
            {
                Name = "Expired Gift Card",
                DiscountAmount = 100,
                ValidFrom = DateTime.UtcNow.AddMonths(-2),
                ValidTo = DateTime.UtcNow.AddDays(-1),
                IsActive = true,
                Created = DateTime.UtcNow
            };

            var coupon = new CouponCode
            {
                Code = "EXPIRED123",
                GiftCard = giftCard,
                IsUsed = false,
                IsActive = true,
                Created = DateTime.UtcNow
            };

            _dbContext.GiftCards.Add(giftCard);
            _dbContext.CouponCodes.Add(coupon);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _couponCodeService.ValidateCouponCodeAsync("EXPIRED123", CancellationToken.None);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains("not valid", result.ErrorMessage);
        }

        [Fact]
        public async Task ValidateCouponCodeAsync_WithNonExistentCode_ReturnsInvalid()
        {
            // Act
            var result = await _couponCodeService.ValidateCouponCodeAsync("NOTFOUND", CancellationToken.None);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains("not found", result.ErrorMessage);
        }

        [Fact]
        public async Task MarkAsUsedAsync_WithValidCoupon_MarksAsUsed()
        {
            // Arrange
            var giftCard = new GiftCard
            {
                Name = "Test Gift Card",
                DiscountAmount = 200,
                ValidFrom = DateTime.UtcNow,
                ValidTo = DateTime.UtcNow.AddMonths(1),
                IsActive = true,
                Created = DateTime.UtcNow
            };

            var coupon = new CouponCode
            {
                Code = "MARK123",
                GiftCard = giftCard,
                IsUsed = false,
                IsActive = true,
                Created = DateTime.UtcNow
            };

            _dbContext.GiftCards.Add(giftCard);
            _dbContext.CouponCodes.Add(coupon);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _couponCodeService.MarkAsUsedAsync(coupon.Id, 123, CancellationToken.None);

            // Assert
            Assert.True(result);

            var marked = await _dbContext.CouponCodes.FindAsync(coupon.Id);
            Assert.True(marked!.IsUsed);
            Assert.Equal(123, marked.UsedInOrderId);
        }

        [Fact]
        public async Task GetByCodeAsync_WithExistingCode_ReturnsCoupon()
        {
            // Arrange
            var giftCard = new GiftCard
            {
                Name = "Test Gift Card",
                DiscountAmount = 150,
                ValidFrom = DateTime.UtcNow,
                ValidTo = DateTime.UtcNow.AddMonths(1),
                IsActive = true,
                Created = DateTime.UtcNow
            };

            var coupon = new CouponCode
            {
                Code = "FIND123",
                GiftCard = giftCard,
                IsUsed = false,
                IsActive = true,
                Created = DateTime.UtcNow
            };

            _dbContext.GiftCards.Add(giftCard);
            _dbContext.CouponCodes.Add(coupon);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _couponCodeService.GetByCodeAsync("FIND123", CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("FIND123", result.Code);
            Assert.False(result.IsUsed);
        }

        [Fact]
        public async Task GetByGiftCardIdAsync_ReturnsAllCouponsForGiftCard()
        {
            // Arrange
            var giftCard = new GiftCard
            {
                Name = "Multi Coupon Card",
                DiscountAmount = 100,
                ValidFrom = DateTime.UtcNow,
                ValidTo = DateTime.UtcNow.AddMonths(1),
                IsActive = true,
                Created = DateTime.UtcNow
            };

            var coupons = new List<CouponCode>
            {
                new CouponCode { Code = "CODE1", GiftCard = giftCard, IsUsed = false, IsActive = true, Created = DateTime.UtcNow },
                new CouponCode { Code = "CODE2", GiftCard = giftCard, IsUsed = false, IsActive = true, Created = DateTime.UtcNow },
                new CouponCode { Code = "CODE3", GiftCard = giftCard, IsUsed = true, IsActive = true, Created = DateTime.UtcNow }
            };

            _dbContext.GiftCards.Add(giftCard);
            _dbContext.CouponCodes.AddRange(coupons);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _couponCodeService.GetByGiftCardIdAsync(giftCard.Id, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count);
        }

        [Fact]
        public async Task DeactivateCouponCodeAsync_WithValidCoupon_Deactivates()
        {
            // Arrange
            var giftCard = new GiftCard
            {
                Name = "Test Gift Card",
                DiscountAmount = 100,
                ValidFrom = DateTime.UtcNow,
                ValidTo = DateTime.UtcNow.AddMonths(1),
                IsActive = true,
                Created = DateTime.UtcNow
            };

            var coupon = new CouponCode
            {
                Code = "DEACT123",
                GiftCard = giftCard,
                IsUsed = false,
                IsActive = true,
                Created = DateTime.UtcNow
            };

            _dbContext.GiftCards.Add(giftCard);
            _dbContext.CouponCodes.Add(coupon);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _couponCodeService.DeactivateCouponCodeAsync(coupon.Id, CancellationToken.None);

            // Assert
            Assert.True(result);

            var deactivated = await _dbContext.CouponCodes.FindAsync(coupon.Id);
            Assert.False(deactivated!.IsActive);
        }
    }
}
