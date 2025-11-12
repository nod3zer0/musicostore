using BusinessLayer.DTOs.Manufacturer;
using BusinessLayer.Mappers;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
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

        public ManufacturerService(MusicoStoreDBContext db, ILogger<ManufacturerService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<IReadOnlyList<ManufacturerDTO>> GetAllAsync(CancellationToken ct)
        {
            var items = await _db.Manufacturers
                .AsNoTracking()
                .OrderBy(m => m.Id)
                .Select(m => ManufacturerMapper.ToDto(m))
                .ToListAsync(ct);

            return items;
        }

        public async Task<IReadOnlyList<ManufacturerDTO>> GetAllActiveAsync(CancellationToken ct)
        {
            var items = await _db.Manufacturers
                .AsNoTracking()
                .Where(m => m.IsActive)
                .OrderBy(m => m.Id)
                .Select(m => ManufacturerMapper.ToDto(m))
                .ToListAsync(ct);

            return items;
        }

        public async Task<ManufacturerDetailDTO?> GetDetailAsync(int id, CancellationToken ct)
        {
            return await _db.Manufacturers
                .AsNoTracking()
                .Include(m => m.Products)
                .Where(m => m.Id == id && m.IsActive)
                .Select(m => ManufacturerMapper.ToDetailDto(m))
                .FirstOrDefaultAsync(ct);
        }

        public async Task<int> CreateAsync(ManufacturerCreateDTO dto, CancellationToken ct)
        {
            try
            {
                var entity = ManufacturerMapper.FromCreateDto(dto);
                _db.Manufacturers.Add(entity);
                await _db.SaveChangesAsync(ct);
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
                .Where(m => m.Id == id && (allowInactive || m.IsActive))
                .FirstOrDefaultAsync(ct);
            
            if (entity is null)
            {
                return false;
            }

            ManufacturerMapper.ApplyUpdate(entity, dto);
            await _db.SaveChangesAsync(ct);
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
            return true;
        }
    }
}
