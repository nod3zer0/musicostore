using BusinessLayer.DTOs.Address;
using BusinessLayer.Mappers;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BusinessLayer.Services.Address;

public class AddressService : IAddressService
{
    private readonly MusicoStoreDBContext _db;
    private readonly ILogger<AddressService> _logger;

    public AddressService(MusicoStoreDBContext db, ILogger<AddressService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IReadOnlyList<AddressDTO>> GetAllAsync(bool includeInactive, CancellationToken ct)
    {
        var query = _db.Addresses.AsNoTracking().AsQueryable();
        if (!includeInactive)
            query = query.Where(a => a.IsActive);

        var list = await query
            .OrderByDescending(a => a.Created)
            .Select(a => AddressMapper.ToDto(a))
            .ToListAsync(ct);

        return list;
    }

    // Internal helper to return entities when needed
    public async Task<IReadOnlyList<DataAccessLayer.Models.Address>> GetAllEntitiesAsync(CancellationToken ct)
    {
        return await _db.Addresses.ToListAsync(ct);
    }

    public async Task<AddressDTO?> GetAsync(int id, CancellationToken ct)
    {
        var address = await _db.Addresses
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id && a.IsActive, ct);

        return address == null ? null : AddressMapper.ToDto(address);
    }

    public async Task<int> CreateAsync(AddressCreateDTO dto, CancellationToken ct)
    {
        if (dto == null) throw new ArgumentNullException(nameof(dto));

        // If linked to a user, validate user exists
        if (dto.UserId.HasValue)
        {
            var userExists = await _db.Users.AnyAsync(u => u.Id == dto.UserId.Value && u.IsActive, ct);
            if (!userExists)
                throw new InvalidOperationException($"User with ID {dto.UserId} not found or inactive");
        }

        var entity = new DataAccessLayer.Models.Address
        {
            Street = dto.Street,
            HouseNumber = dto.HouseNumber,
            City = dto.City,
            PostCode = dto.PostCode,
            State = dto.State,
            UserId = dto.UserId,
            Created = DateTime.UtcNow,
            IsActive = true
        };

        _db.Addresses.Add(entity);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Address {AddressId} created", entity.Id);
        return entity.Id;
    }

    public async Task<bool> UpdateAsync(int id, AddressUpdateDTO dto, CancellationToken ct)
    {
        var entity = await _db.Addresses.FirstOrDefaultAsync(a => a.Id == id && a.IsActive, ct);
        if (entity == null)
            return false;

        // Apply only provided fields
        if (!string.IsNullOrWhiteSpace(dto.Street)) entity.Street = dto.Street!;
        if (!string.IsNullOrWhiteSpace(dto.HouseNumber)) entity.HouseNumber = dto.HouseNumber!;
        if (!string.IsNullOrWhiteSpace(dto.City)) entity.City = dto.City!;
        if (dto.PostCode.HasValue) entity.PostCode = dto.PostCode.Value;
        if (!string.IsNullOrWhiteSpace(dto.State)) entity.State = dto.State!;
        if (dto.UserId.HasValue) entity.UserId = dto.UserId;

        entity.Updated = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Address {AddressId} updated", id);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        // Prevent delete if any active orders reference this address
        var used = await _db.Orders.AnyAsync(o => o.AddressId == id && o.IsActive, ct);
        if (used)
        {
            _logger.LogWarning("Cannot delete address {AddressId} because it is referenced by active orders", id);
            return false;
        }

        var entity = await _db.Addresses.FirstOrDefaultAsync(a => a.Id == id && a.IsActive, ct);
        if (entity == null) return false;

        entity.IsActive = false;
        entity.Updated = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Address {AddressId} soft-deleted", id);
        return true;
    }
}
