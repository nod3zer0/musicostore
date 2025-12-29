using BusinessLayer.DTOs.GiftCard;
using BusinessLayer.Services.GiftCard;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace Tests.Services
{
    public class GiftCardServiceTests : IDisposable
    {
        private readonly MusicoStoreDBContext _dbContext;
        private readonly GiftCardService _giftCardService;

        public GiftCardServiceTests()
        {
            var options = new DbContextOptionsBuilder<MusicoStoreDBContext>()
                .UseInMemoryDatabase($"GiftCardTestDb_{Guid.NewGuid()}")
                .Options;

            _dbContext = new MusicoStoreDBContext(options);
            _giftCardService = new GiftCardService(_dbContext);
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }

        [Fact]
        public async Task CreateAsync_WithValidData_CreatesGiftCardWithCoupons()
        {
            // Arrange
            var dto = new GiftCardCreateDto
            {
                Name = "Holiday Special",
                DiscountAmount = 200,
                ValidFrom = DateTime.UtcNow,
                ValidTo = DateTime.UtcNow.AddMonths(3),
                NumberOfCoupons = 5
            };

            // Act
            var id = await _giftCardService.CreateAsync(dto, CancellationToken.None);

            // Assert
            Assert.True(id > 0);

            var giftCard = await _dbContext.GiftCards
                .Include(g => g.CouponCodes)
                .FirstOrDefaultAsync(g => g.Id == id);

            Assert.NotNull(giftCard);
            Assert.Equal("Holiday Special", giftCard.Name);
            Assert.Equal(200, giftCard.DiscountAmount);
            Assert.Equal(5, giftCard.CouponCodes.Count);
            Assert.All(giftCard.CouponCodes, c => Assert.False(c.IsUsed));
        }

        [Fact]
        public async Task CreateAsync_GeneratesUniqueCouponCodes()
        {
            // Arrange
            var dto = new GiftCardCreateDto
            {
                Name = "Test Card",
                DiscountAmount = 100,
                ValidFrom = DateTime.UtcNow,
                ValidTo = DateTime.UtcNow.AddMonths(1),
                NumberOfCoupons = 10
            };

            // Act
            var id = await _giftCardService.CreateAsync(dto, CancellationToken.None);

            // Assert
            var giftCard = await _dbContext.GiftCards
                .Include(g => g.CouponCodes)
                .FirstOrDefaultAsync(g => g.Id == id);

            var codes = giftCard!.CouponCodes.Select(c => c.Code).ToList();
            var uniqueCodes = codes.Distinct().ToList();

            Assert.Equal(codes.Count, uniqueCodes.Count);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllGiftCards()
        {
            // Arrange
            var giftCards = new List<GiftCard>
            {
                new GiftCard
                {
                    Name = "Card1",
                    DiscountAmount = 100,
                    ValidFrom = DateTime.UtcNow,
                    ValidTo = DateTime.UtcNow.AddMonths(1),
                    IsActive = true,
                    Created = DateTime.UtcNow
                },
                new GiftCard
                {
                    Name = "Card2",
                    DiscountAmount = 200,
                    ValidFrom = DateTime.UtcNow,
                    ValidTo = DateTime.UtcNow.AddMonths(2),
                    IsActive = true,
                    Created = DateTime.UtcNow
                }
            };

            _dbContext.GiftCards.AddRange(giftCards);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _giftCardService.GetAllAsync(CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetDetailAsync_WithValidId_ReturnsDetails()
        {
            // Arrange
            var giftCard = new GiftCard
            {
                Name = "Test Card",
                DiscountAmount = 150,
                ValidFrom = DateTime.UtcNow,
                ValidTo = DateTime.UtcNow.AddMonths(1),
                IsActive = true,
                Created = DateTime.UtcNow
            };

            _dbContext.GiftCards.Add(giftCard);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _giftCardService.GetDetailAsync(giftCard.Id, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Card", result.Name);
            Assert.Equal(150, result.DiscountAmount);
        }

        [Fact]
        public async Task GetDetailAsync_WithInvalidId_ReturnsNull()
        {
            // Act
            var result = await _giftCardService.GetDetailAsync(999, CancellationToken.None);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateAsync_WithValidData_UpdatesGiftCard()
        {
            // Arrange
            var giftCard = new GiftCard
            {
                Name = "Original Name",
                DiscountAmount = 100,
                ValidFrom = DateTime.UtcNow,
                ValidTo = DateTime.UtcNow.AddMonths(1),
                IsActive = true,
                Created = DateTime.UtcNow
            };

            _dbContext.GiftCards.Add(giftCard);
            await _dbContext.SaveChangesAsync();

            var updateDto = new GiftCardUpdateDto
            {
                Name = "Updated Name",
                ValidFrom = DateTime.UtcNow,
                ValidTo = DateTime.UtcNow.AddMonths(2)
            };

            // Act
            var result = await _giftCardService.UpdateAsync(giftCard.Id, updateDto, CancellationToken.None);

            // Assert
            Assert.True(result);

            var updated = await _dbContext.GiftCards.FindAsync(giftCard.Id);
            Assert.Equal("Updated Name", updated!.Name);
        }

        [Fact]
        public async Task DeleteAsync_WithNoUsedCoupons_DeletesGiftCard()
        {
            // Arrange
            var giftCard = new GiftCard
            {
                Name = "Delete Me",
                DiscountAmount = 100,
                ValidFrom = DateTime.UtcNow,
                ValidTo = DateTime.UtcNow.AddMonths(1),
                IsActive = true,
                Created = DateTime.UtcNow
            };

            var coupon = new CouponCode
            {
                Code = "TEST123",
                GiftCard = giftCard,
                IsUsed = false,
                IsActive = true,
                Created = DateTime.UtcNow
            };

            _dbContext.GiftCards.Add(giftCard);
            _dbContext.CouponCodes.Add(coupon);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _giftCardService.DeleteAsync(giftCard.Id, CancellationToken.None);

            // Assert
            Assert.True(result);

            var deleted = await _dbContext.GiftCards.FindAsync(giftCard.Id);
            Assert.False(deleted!.IsActive);
        }

        [Fact]
        public async Task DeleteAsync_WithUsedCoupons_ThrowsException()
        {
            // Arrange
            var giftCard = new GiftCard
            {
                Name = "Cannot Delete",
                DiscountAmount = 100,
                ValidFrom = DateTime.UtcNow,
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

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _giftCardService.DeleteAsync(giftCard.Id, CancellationToken.None));
            Assert.Contains("used coupon codes", exception.Message);
        }
    }
}
