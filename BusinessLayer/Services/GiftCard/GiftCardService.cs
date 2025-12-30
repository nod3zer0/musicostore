using BusinessLayer.DTOs.GiftCard;
using BusinessLayer.Mappers;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services.GiftCard
{
    /// <summary>
    /// Service for managing gift cards and their associated coupon codes.
    /// </summary>
    public class GiftCardService : IGiftCardService
    {
        private const string DefaultCouponPrefix = "GIFT";
        private const string AlphanumericChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        private readonly MusicoStoreDBContext _db;
        private readonly Random _random;

        /// <summary>
        /// Initializes a new instance of the <see cref="GiftCardService"/> class.
        /// </summary>
        /// <param name="db">The database context.</param>
        /// <exception cref="ArgumentNullException">Thrown when db is null.</exception>
        public GiftCardService(MusicoStoreDBContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _random = new Random();
        }

        /// <summary>
        /// Retrieves all active gift cards ordered by expiration date.
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A read-only list of gift card list DTOs.</returns>
        public async Task<IReadOnlyList<GiftCardListDto>> GetAllAsync(CancellationToken ct = default)
        {
            var giftCards = await _db.GiftCards
                .Include(gc => gc.CouponCodes)
                .Where(gc => gc.IsActive)
                .OrderByDescending(gc => gc.ValidTo)
                .ToListAsync(ct);

            return giftCards.Select(GiftCardMapper.ToListDto).ToList();
        }

        /// <summary>
        /// Retrieves detailed information about a specific gift card.
        /// </summary>
        /// <param name="id">The gift card ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The gift card detail DTO, or null if not found.</returns>
        public async Task<GiftCardDetailDto?> GetDetailAsync(int id, CancellationToken ct = default)
        {
            var giftCard = await _db.GiftCards
                .Include(gc => gc.CouponCodes.OrderBy(c => c.Code))
                .FirstOrDefaultAsync(gc => gc.Id == id && gc.IsActive, ct);

            return giftCard == null ? null : GiftCardMapper.ToDetailDto(giftCard);
        }

        /// <summary>
        /// Creates a new gift card with associated coupon codes.
        /// </summary>
        /// <param name="dto">The gift card creation data.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The ID of the newly created gift card.</returns>
        /// <exception cref="ArgumentNullException">Thrown when dto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when validation fails.</exception>
        public async Task<int> CreateAsync(GiftCardCreateDto dto, CancellationToken ct = default)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Gift card name is required.", nameof(dto.Name));

            if (dto.Name.Length > 200)
                throw new ArgumentException("Gift card name cannot exceed 200 characters.", nameof(dto.Name));

            if (dto.DiscountAmount < 1 || dto.DiscountAmount > 100000)
                throw new ArgumentException("Discount amount must be between 1 and 100,000 CZK.", nameof(dto.DiscountAmount));

            if (dto.NumberOfCoupons < 1 || dto.NumberOfCoupons > 1000)
                throw new ArgumentException("Number of coupons must be between 1 and 1000.", nameof(dto.NumberOfCoupons));

            if (dto.CouponPrefix != null && dto.CouponPrefix.Length > 20)
                throw new ArgumentException("Coupon prefix cannot exceed 20 characters.", nameof(dto.CouponPrefix));

            ValidateDateRange(dto.ValidFrom, dto.ValidTo);

            var giftCard = GiftCardMapper.ToEntity(dto);
            var couponCodes = GenerateCouponCodes(dto.NumberOfCoupons, dto.CouponPrefix);

            AddCouponCodesToGiftCard(giftCard, couponCodes);

            _db.GiftCards.Add(giftCard);
            await _db.SaveChangesAsync(ct);

            return giftCard.Id;
        }

        /// <summary>
        /// Updates an existing gift card.
        /// </summary>
        /// <param name="id">The gift card ID.</param>
        /// <param name="dto">The updated gift card data.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if the update was successful, false if the gift card was not found.</returns>
        /// <exception cref="ArgumentNullException">Thrown when dto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when validation fails.</exception>
        public async Task<bool> UpdateAsync(int id, GiftCardUpdateDto dto, CancellationToken ct = default)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Gift card name is required.", nameof(dto.Name));

            if (dto.Name.Length > 200)
                throw new ArgumentException("Gift card name cannot exceed 200 characters.", nameof(dto.Name));

            // Only validate discount amount if it's being updated (non-zero value provided)
            if (dto.DiscountAmount != 0 && (dto.DiscountAmount < 1 || dto.DiscountAmount > 100000))
                throw new ArgumentException("Discount amount must be between 1 and 100,000 CZK.", nameof(dto.DiscountAmount));

            var giftCard = await _db.GiftCards.FindAsync(new object[] { id }, ct);
            if (giftCard == null || !giftCard.IsActive)
            {
                return false;
            }

            ValidateDateRange(dto.ValidFrom, dto.ValidTo);

            GiftCardMapper.UpdateEntity(giftCard, dto);
            await _db.SaveChangesAsync(ct);

            return true;
        }

        /// <summary>
        /// Soft deletes a gift card if it has no used coupon codes.
        /// </summary>
        /// <param name="id">The gift card ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if the deletion was successful, false if the gift card was not found.</returns>
        /// <exception cref="InvalidOperationException">Thrown when attempting to delete a gift card with used coupons.</exception>
        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var giftCard = await _db.GiftCards
                .Include(gc => gc.CouponCodes)
                .FirstOrDefaultAsync(gc => gc.Id == id && gc.IsActive, ct);

            if (giftCard == null)
            {
                return false;
            }

            if (HasUsedCoupons(giftCard))
            {
                throw new InvalidOperationException("Cannot delete a gift card with used coupon codes");
            }

            giftCard.IsActive = false;
            await _db.SaveChangesAsync(ct);

            return true;
        }

        /// <summary>
        /// Retrieves all currently valid gift cards (within their validity period).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A read-only list of currently valid gift card list DTOs.</returns>
        public async Task<IReadOnlyList<GiftCardListDto>> GetCurrentlyValidAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var giftCards = await _db.GiftCards
                .Include(gc => gc.CouponCodes)
                .Where(gc => gc.IsActive && gc.ValidFrom <= now && gc.ValidTo >= now)
                .OrderBy(gc => gc.Name)
                .ToListAsync(ct);

            return giftCards.Select(GiftCardMapper.ToListDto).ToList();
        }

        /// <summary>
        /// Validates that the date range is valid (from date must be before to date).
        /// </summary>
        /// <param name="validFrom">The start date of the validity period.</param>
        /// <param name="validTo">The end date of the validity period.</param>
        /// <exception cref="ArgumentException">Thrown when the date range is invalid.</exception>
        private static void ValidateDateRange(DateTime validFrom, DateTime validTo)
        {
            if (validFrom >= validTo)
            {
                throw new ArgumentException(
                    "Valid from date must be before valid to date",
                    nameof(validFrom));
            }
        }

        /// <summary>
        /// Checks if a gift card has any used coupon codes.
        /// </summary>
        /// <param name="giftCard">The gift card to check.</param>
        /// <returns>True if any coupon codes have been used, false otherwise.</returns>
        private static bool HasUsedCoupons(DataAccessLayer.Models.GiftCard giftCard)
        {
            return giftCard.CouponCodes.Any(c => c.IsUsed);
        }

        /// <summary>
        /// Adds generated coupon codes to a gift card.
        /// </summary>
        /// <param name="giftCard">The gift card to add coupons to.</param>
        /// <param name="couponCodes">The coupon codes to add.</param>
        private static void AddCouponCodesToGiftCard(
            DataAccessLayer.Models.GiftCard giftCard,
            IEnumerable<string> couponCodes)
        {
            foreach (var code in couponCodes)
            {
                giftCard.CouponCodes.Add(CouponCodeMapper.ToEntity(code, 0));
            }
        }

        /// <summary>
        /// Generates a collection of unique coupon codes.
        /// </summary>
        /// <param name="count">The number of coupon codes to generate.</param>
        /// <param name="prefix">The prefix to use for coupon codes (optional).</param>
        /// <returns>A list of unique coupon codes.</returns>
        private List<string> GenerateCouponCodes(int count, string? prefix)
        {
            var codes = new HashSet<string>();
            var normalizedPrefix = NormalizeCouponPrefix(prefix);

            while (codes.Count < count)
            {
                var code = GenerateSingleCouponCode(normalizedPrefix);
                codes.Add(code);
            }

            return codes.ToList();
        }

        /// <summary>
        /// Normalizes the coupon prefix to uppercase or returns the default prefix.
        /// </summary>
        /// <param name="prefix">The prefix to normalize.</param>
        /// <returns>The normalized prefix.</returns>
        private static string NormalizeCouponPrefix(string? prefix)
        {
            return string.IsNullOrWhiteSpace(prefix)
                ? DefaultCouponPrefix
                : prefix.ToUpper();
        }

        /// <summary>
        /// Generates a single coupon code with the specified prefix.
        /// </summary>
        /// <param name="prefix">The prefix for the coupon code.</param>
        /// <returns>A coupon code string.</returns>
        private string GenerateSingleCouponCode(string prefix)
        {
            var numericPart = _random.Next(1000, 9999);
            var randomSuffix = GenerateRandomString(4);
            return $"{prefix}{numericPart}{randomSuffix}";
        }

        /// <summary>
        /// Generates a random alphanumeric string of the specified length.
        /// </summary>
        /// <param name="length">The length of the string to generate.</param>
        /// <returns>A random alphanumeric string.</returns>
        private string GenerateRandomString(int length)
        {
            return new string(Enumerable.Range(0, length)
                .Select(_ => AlphanumericChars[_random.Next(AlphanumericChars.Length)])
                .ToArray());
        }
    }
}
