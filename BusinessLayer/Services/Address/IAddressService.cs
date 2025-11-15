using BusinessLayer.DTOs.Address;

namespace BusinessLayer.Services.Address;

public interface IAddressService
{
    Task<IReadOnlyList<DataAccessLayer.Models.Address>> GetAllEntitiesAsync(CancellationToken ct);
    Task<IReadOnlyList<AddressDTO>> GetAllAsync(bool includeInactive, CancellationToken ct);
    Task<AddressDTO?> GetAsync(int id, CancellationToken ct);
    Task<int> CreateAsync(AddressCreateDTO dto, CancellationToken ct);
    Task<bool> UpdateAsync(int id, AddressUpdateDTO dto, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}
