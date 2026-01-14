using BusinessLayer.Constants;
using BusinessLayer.DTOs.Manufacturer;
using BusinessLayer.Mappers;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services.Manufacturer
{
    public class ManufacturerService : IManufacturerService
    {
        private readonly MusicoStoreDBContext _db;
        private readonly ILogger<ManufacturerService> _logger;
        private readonly IMemoryCache _cache;

        public ManufacturerService(MusicoStoreDBContext db, ILogger<ManufacturerService> logger, IMemoryCache cache)
        {
            _db = db;
            _logger = logger;
            _cache = cache;
        }

        public async Task<IReadOnlyList<ManufacturerDTO>> GetAllAsync(CancellationToken ct)
        {
            return await _cache.GetOrCreateAsync(
                ManufacturerCacheKeys.AllManufacturers,
                async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);

                    var items = await _db.Manufacturers
                        .AsNoTracking()
                        .OrderBy(m => m.Id)
                        .Select(m => ManufacturerMapper.ToDto(m))
                        .ToListAsync(ct);

                    return (IReadOnlyList<ManufacturerDTO>)items;
                }) ?? new List<ManufacturerDTO>();
        }

        public async Task<IReadOnlyList<ManufacturerDTO>> GetAllActiveAsync(CancellationToken ct)
        {
            var cacheKey = ManufacturerCacheKeys.ActiveManufacturers;

            if (_cache.TryGetValue(cacheKey, out IReadOnlyList<ManufacturerDTO>? cachedValue))
            {
                _logger.LogInformation("Cache HIT for {CacheKey} - returning cached data", cacheKey);
                return cachedValue!;
            }

            _logger.LogInformation("Cache MISS for {CacheKey} - fetching from database", cacheKey);

            return await _cache.GetOrCreateAsync(
                cacheKey,
                async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);

                    var items = await _db.Manufacturers
                        .AsNoTracking()
                        .Where(m => m.IsActive)
                        .OrderBy(m => m.Id)
                        .Select(m => ManufacturerMapper.ToDto(m))
                        .ToListAsync(ct);

                    _logger.LogInformation("Cached {Count} active manufacturers for {CacheKey}", items.Count, cacheKey);
                    return (IReadOnlyList<ManufacturerDTO>)items;
                }) ?? new List<ManufacturerDTO>();
        }

        public async Task<ManufacturerDetailDTO?> GetDetailAsync(int id, CancellationToken ct)
        {
            var cacheKey = ManufacturerCacheKeys.GetDetailKey(id);

            return await _cache.GetOrCreateAsync(
                cacheKey,
                async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);

                    var m = await _db.Manufacturers
                        .AsNoTracking()
                        .Include(x => x.Products)
                        .FirstOrDefaultAsync(x => x.Id == id, ct);

                    var result = m == null ? null : ManufacturerMapper.ToDetailDto(m);

                    if (result == null)
                    {
                        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(10);
                    }

                    return result;
                });
        }

        public async Task<int> CreateAsync(ManufacturerCreateDTO dto, CancellationToken ct)
        {
            try
            {
                var entity = ManufacturerMapper.FromCreateDto(dto);
                _db.Manufacturers.Add(entity);
                await _db.SaveChangesAsync(ct);
                _cache.Remove(ManufacturerCacheKeys.AllManufacturers);
                _cache.Remove(ManufacturerCacheKeys.ActiveManufacturers);
                return entity.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create manufacturer");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(int id, ManufacturerUpdateDTO dto, bool allowInactive, CancellationToken ct)
        {
            var entity = await _db.Manufacturers
                .FirstOrDefaultAsync(m => m.Id == id, ct);

            if (entity is null || (!allowInactive && !entity.IsActive))
            {
                return false;
            }

            ManufacturerMapper.ApplyUpdate(entity, dto);
            await _db.SaveChangesAsync(ct);
            InvalidateManufacturerCaches(id);
            return true;
        }

        public async Task<bool> SoftDeleteAsync(int id, CancellationToken ct)
        {
            var entity = await _db.Manufacturers.FirstOrDefaultAsync(m => m.Id == id && m.IsActive, ct);
            if (entity is null)
            {
                return false;
            }

            entity.IsActive = false;
            entity.Updated = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            InvalidateManufacturerCaches(id);
            return true;
        }

        private void InvalidateManufacturerCaches(int id)
        {
            _cache.Remove(ManufacturerCacheKeys.GetDetailKey(id));
            _cache.Remove(ManufacturerCacheKeys.AllManufacturers);
            _cache.Remove(ManufacturerCacheKeys.ActiveManufacturers);
        }
    }
}
