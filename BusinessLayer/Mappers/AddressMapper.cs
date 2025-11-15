using BusinessLayer.DTOs.Address;
using DataAccessLayer.Models;

namespace BusinessLayer.Mappers;

public static class AddressMapper
{
    public static AddressDTO ToDto(Address address)
    {
        if (address == null)
            throw new ArgumentNullException(nameof(address));

        return new AddressDTO
        {
            Id = address.Id,
            Street = address.Street,
            HouseNumber = address.HouseNumber,
            City = address.City,
            PostCode = address.PostCode,
            State = address.State,
            UserId = address.UserId,
            Created = address.Created,
            Updated = address.Updated,
            IsActive = address.IsActive
        };
    }

    public static Address FromCreateDto(AddressCreateDTO dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        return new Address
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
    }
}
