using BusinessLayer.DTOs.User;
using BusinessLayer.Mappers;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BusinessLayer.Services.User
{
    public class UserService : IUserService
    {
        private readonly MusicoStoreDBContext _db;
        private readonly ILogger<UserService> _logger;

        public UserService(MusicoStoreDBContext db, ILogger<UserService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken ct)
        {
            var items = await _db.Users
                .AsNoTracking()
                .OrderBy(u => u.Id)
                .Select(u => UserMapper.ToDto(u))
                .ToListAsync(ct);

            return items;
        }

        public async Task<IReadOnlyList<UserDto>> GetAllActiveAsync(CancellationToken ct)
        {
            var items = await _db.Users
                .AsNoTracking()
                .Where(u => u.IsActive)
                .OrderBy(u => u.Id)
                .Select(u => UserMapper.ToDto(u))
                .ToListAsync(ct);

            return items;
        }

        public async Task<UserDetailDto?> GetDetailAsync(int id, CancellationToken ct)
        {
            return await _db.Users
                .AsNoTracking()
                .Include(u => u.Addresses.Where(a => a.IsActive))
                .Where(u => u.Id == id && u.IsActive)
                .Select(u => UserMapper.ToDetailDto(u))
                .FirstOrDefaultAsync(ct);
        }

        public async Task<int> CreateAsync(UserCreateDto dto, CancellationToken ct)
        {
            try
            {
                var entity = UserMapper.FromCreateDto(dto);
                _db.Users.Add(entity);
                await _db.SaveChangesAsync(ct);
                return entity.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create user");
                throw;
            }
        }

        public async Task<int> CreateAnonymousUserAsync(string email, CancellationToken ct)
        {
            try
            {
                var anonymousUser = new DataAccessLayer.Models.User
                {
                    Email = email,
                    UserName = $"guest_{Guid.NewGuid():N}",
                    NormalizedEmail = email.ToUpperInvariant(),
                    NormalizedUserName = $"GUEST_{Guid.NewGuid():N}",
                    EmailConfirmed = false,
                    IsActive = true, // Must be active to pass validation in OrderService and AddressService
                    Created = DateTime.UtcNow,
                    Updated = DateTime.UtcNow
                };

                _db.Users.Add(anonymousUser);
                await _db.SaveChangesAsync(ct);
                return anonymousUser.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create anonymous user with email {Email}", email);
                throw;
            }
        }

        public async Task<bool> UpdateAsync(int id, UserUpdateDto dto, bool allowInactive, CancellationToken ct)
        {
            var entity = await _db.Users
                .Where(u => u.Id == id && (allowInactive || u.IsActive))
                .FirstOrDefaultAsync(ct);

            if (entity is null)
            {
                return false;
            }

            UserMapper.ApplyUpdate(entity, dto);
            await _db.SaveChangesAsync(ct);
            return true;
        }

        public async Task<bool> SoftDeleteAsync(int id, CancellationToken ct)
        {
            var entity = await _db.Users.FirstOrDefaultAsync(u => u.Id == id && u.IsActive, ct);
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
