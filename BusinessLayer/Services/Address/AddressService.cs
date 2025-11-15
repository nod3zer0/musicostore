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

        // If linked to a user, validate user exists
        if (dto.UserId.HasValue)
        {
            var userExists = await _db.Users.AnyAsync(u => u.Id == dto.UserId.Value && u.IsActive, ct);
            if (!userExists)
                throw new InvalidOperationException($"User with ID {dto.UserId} not found or inactive");
        }

        var entity = AddressMapper.FromCreateDto(dto);

        _db.Addresses.Add(entity);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Address {AddressId} created", entity.Id);
        return entity.Id;
    }
}
