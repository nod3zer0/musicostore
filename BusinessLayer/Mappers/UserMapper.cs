using BusinessLayer.DTOs.User;
using BusinessLayer.DTOs.Address;
using DataAccessLayer.Models;

namespace BusinessLayer.Mappers
{
    public static class UserMapper
    {
        public static UserDto ToDto(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }

            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                IsActive = user.IsActive
            };
        }

        public static UserDetailDto ToDetailDto(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }

            return new UserDetailDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Created = user.Created,
                Updated = user.Updated,
                IsActive = user.IsActive,
                Addresses = user.Addresses?
                    .Where(a => a.IsActive)
                    .Select(AddressMapper.ToDto)
                    .ToList() ?? new List<AddressDTO>()
            };
        }

        public static User FromCreateDto(UserCreateDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            if (string.IsNullOrWhiteSpace(dto.Username))
            {
                throw new ArgumentException("Username is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                throw new ArgumentException("Email is required.");
            }

            return new User
            {
                Username = dto.Username.Trim(),
                Email = dto.Email.Trim(),
                FirstName = dto.FirstName?.Trim(),
                LastName = dto.LastName?.Trim(),
                Created = DateTime.UtcNow,
                IsActive = true
            };
        }

        public static void ApplyUpdate(User entity, UserUpdateDto dto)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }

            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            if (string.IsNullOrWhiteSpace(dto.Username))
            {
                throw new ArgumentException("Username cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                throw new ArgumentException("Email cannot be empty.");
            }

            entity.Username = dto.Username.Trim();
            entity.Email = dto.Email.Trim();
            entity.FirstName = dto.FirstName?.Trim();
            entity.LastName = dto.LastName?.Trim();
            entity.IsActive = dto.IsActive;
            entity.Updated = dto.Updated ?? DateTime.UtcNow;
        }
    }
}
