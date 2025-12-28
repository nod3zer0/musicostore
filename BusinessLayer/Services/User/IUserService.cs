using BusinessLayer.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services.User
{
    public interface IUserService
    {
        Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken ct);
        Task<IReadOnlyList<UserDto>> GetAllActiveAsync(CancellationToken ct);
        Task<UserDetailDto?> GetDetailAsync(int id, CancellationToken ct);
        Task<int> CreateAsync(UserCreateDto dto, CancellationToken ct);
        Task<int> CreateAnonymousUserAsync(string email, CancellationToken ct);
        Task<bool> UpdateAsync(int id, UserUpdateDto dto, bool allowInactive, CancellationToken ct);
        Task<bool> SoftDeleteAsync(int id, CancellationToken ct);
    }
}
