using BusinessLayer.DTOs.Address;
using MusicoStore.Models.Address;

namespace MusicoStore.Mappers;

public static class AddressApiMapper
{
    public static AddressModel ToModel(AddressDTO dto)
    {
        if (dto == null)
            return new AddressModel();

        return new AddressModel
        {
            Id = dto.Id,
            Street = dto.Street,
            HouseNumber = dto.HouseNumber,
            City = dto.City,
            PostCode = dto.PostCode,
            State = dto.State,
            UserId = dto.UserId,
            IsDefault = dto.IsDefault,
            Created = dto.Created
        };
    }

    public static List<AddressModel> ToModelList(IEnumerable<AddressDTO> dtos)
    {
        if (dtos == null)
            return new List<AddressModel>();

        return dtos.Select(ToModel).ToList();
    }

    public static AddressCreateDTO ToCreateDto(AddressCreateModel model)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        return new AddressCreateDTO
        {
            Street = model.Street,
            HouseNumber = model.HouseNumber,
            City = model.City,
            PostCode = model.PostCode,
            State = model.State,
            UserId = model.UserId,
            IsDefault = model.IsDefault
        };
    }

    public static AddressUpdateDTO ToUpdateDto(AddressUpdateModel model)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        return new AddressUpdateDTO
        {
            Street = model.Street,
            HouseNumber = model.HouseNumber,
            City = model.City,
            PostCode = model.PostCode,
            State = model.State
        };
    }
}
