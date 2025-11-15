using BusinessLayer.DTOs.Address;

namespace BusinessLayer.Services.Address;

public interface IAddressService
{
    Task<IReadOnlyList<AddressDTO>> GetAllAsync(bool includeInactive, CancellationToken ct);
    Task<AddressDTO?> GetAsync(int id, CancellationToken ct);
    Task<int> CreateAsync(AddressCreateDTO dto, CancellationToken ct);
}
