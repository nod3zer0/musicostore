using BusinessLayer.DTOs.Address;

namespace BusinessLayer.Services.Address;

public interface IAddressService
{
    Task<IReadOnlyList<AddressDTO>> GetAllAsync(bool includeInactive, CancellationToken ct);
    Task<AddressDTO?> GetAsync(int id, CancellationToken ct);
    Task<int> CreateAsync(AddressCreateDTO dto, CancellationToken ct);
    Task<int> UpdateAsync(int id, AddressUpdateDTO dto, CancellationToken ct);
    Task<bool> SoftDeleteAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<AddressDTO>> GetUserAddressesAsync(int userId, CancellationToken ct);
    Task<AddressDTO?> GetDefaultAddressAsync(int userId, CancellationToken ct);
    Task<bool> SetDefaultAddressAsync(int userId, int addressId, CancellationToken ct);
}
