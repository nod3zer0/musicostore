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

        await using var transaction = await _db.Database.BeginTransactionAsync(ct);

        try
        {
            // If linked to a user, validate user exists
            if (dto.UserId.HasValue)
            {
                var userExists = await _db.Users.AnyAsync(u => u.Id == dto.UserId.Value && u.IsActive, ct);
                if (!userExists)
                    throw new InvalidOperationException($"User with ID {dto.UserId} not found or inactive");

                // If this should be the default address, unset other defaults for this user
                if (dto.IsDefault)
                {
                    await UnsetDefaultAddressesForUser(dto.UserId.Value, ct);
                }
                // If this is the user's first address, make it default
                else
                {
                    var hasOtherAddresses = await _db.Addresses
                        .AnyAsync(a => a.UserId == dto.UserId.Value && a.IsActive, ct);
                    if (!hasOtherAddresses)
                    {
                        dto.IsDefault = true;
                    }
                }
            }

            var entity = AddressMapper.FromCreateDto(dto);

            _db.Addresses.Add(entity);
            await _db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            _logger.LogInformation("Address {AddressId} created for user {UserId}, IsDefault: {IsDefault}", 
                entity.Id, dto.UserId, entity.IsDefault);
            return entity.Id;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(ct);
            _logger.LogError(ex, "Failed to create address for user {UserId}", dto.UserId);
            throw;
        }
    }

    public async Task<int> UpdateAsync(int id, AddressUpdateDTO dto, CancellationToken ct)
    {
        if (dto == null) 
            throw new ArgumentNullException(nameof(dto));

        var address = await _db.Addresses
            .FirstOrDefaultAsync(a => a.Id == id && a.IsActive, ct);

        if (address == null)
            throw new InvalidOperationException($"Address with ID {id} not found or inactive");

        // Check if any orders reference this address
        var hasOrders = await _db.Orders
            .AnyAsync(o => o.AddressId == id && o.IsActive, ct);

        if (hasOrders)
        {
            // Create new address instead of updating
            _logger.LogInformation("Address {AddressId} has existing orders, creating new address", id);
            
            var newAddressDto = new AddressCreateDTO
            {
                Street = dto.Street,
                HouseNumber = dto.HouseNumber,
                City = dto.City,
                PostCode = dto.PostCode,
                State = dto.State,
                UserId = address.UserId,
                IsDefault = address.IsDefault // Preserve the default status when creating replacement
            };

            var newAddressId = await CreateAsync(newAddressDto, ct);

            // If the old address was the default, make sure the new one becomes default
            if (address.IsDefault && address.UserId.HasValue)
            {
                await SetDefaultAddressForUser(address.UserId.Value, newAddressId, ct);
            }
            
            return newAddressId;
        }
        else
        {
            // Safe to update in place
            _logger.LogInformation("Address {AddressId} has no orders, updating in place", id);
            
            AddressMapper.ApplyUpdate(address, dto);
            await _db.SaveChangesAsync(ct);
            
            return address.Id;
        }
    }

    public async Task<bool> SoftDeleteAsync(int id, CancellationToken ct)
    {
        var address = await _db.Addresses
            .FirstOrDefaultAsync(a => a.Id == id && a.IsActive, ct);

        if (address == null)
            return false;

        // Check if any active orders reference this address
        var hasActiveOrders = await _db.Orders
            .AnyAsync(o => o.AddressId == id && o.IsActive, ct);

        if (hasActiveOrders)
        {
            throw new InvalidOperationException(
                "Cannot delete address that is referenced by active orders");
        }

        address.IsActive = false;
        address.Updated = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Address {AddressId} soft deleted", id);
        return true;
    }

    public async Task<IReadOnlyList<AddressDTO>> GetUserAddressesAsync(int userId, CancellationToken ct)
    {
        var addresses = await _db.Addresses
            .AsNoTracking()
            .Where(a => a.UserId == userId && a.IsActive)
            .OrderByDescending(a => a.Created)
            .Select(a => AddressMapper.ToDto(a))
            .ToListAsync(ct);

        return addresses;
    }

    public async Task<AddressDTO?> GetDefaultAddressAsync(int userId, CancellationToken ct)
    {
        var address = await _db.Addresses
            .AsNoTracking()
            .Where(a => a.UserId == userId && a.IsActive && a.IsDefault)
            .FirstOrDefaultAsync(ct);

        return address == null ? null : AddressMapper.ToDto(address);
    }

    public async Task<bool> SetDefaultAddressAsync(int userId, int addressId, CancellationToken ct)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(ct);

        try
        {
            // Verify the address exists and belongs to the user
            var address = await _db.Addresses
                .FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId && a.IsActive, ct);

            if (address == null)
            {
                _logger.LogWarning("Address {AddressId} not found for user {UserId}", addressId, userId);
                return false;
            }

            // Unset other default addresses for this user
            await UnsetDefaultAddressesForUser(userId, ct);

            // Set this address as default
            address.IsDefault = true;
            address.Updated = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            _logger.LogInformation("Address {AddressId} set as default for user {UserId}", addressId, userId);
            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(ct);
            _logger.LogError(ex, "Failed to set default address {AddressId} for user {UserId}", addressId, userId);
            throw;
        }
    }

    private async Task UnsetDefaultAddressesForUser(int userId, CancellationToken ct)
    {
        var defaultAddresses = await _db.Addresses
            .Where(a => a.UserId == userId && a.IsActive && a.IsDefault)
            .ToListAsync(ct);

        foreach (var addr in defaultAddresses)
        {
            addr.IsDefault = false;
            addr.Updated = DateTime.UtcNow;
        }

        if (defaultAddresses.Any())
        {
            await _db.SaveChangesAsync(ct);
        }
    }

    private async Task SetDefaultAddressForUser(int userId, int addressId, CancellationToken ct)
    {
        await UnsetDefaultAddressesForUser(userId, ct);

        var address = await _db.Addresses
            .FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId && a.IsActive, ct);

        if (address != null)
        {
            address.IsDefault = true;
            address.Updated = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
        }
    }
}
