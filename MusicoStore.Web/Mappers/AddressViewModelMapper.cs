using BusinessLayer.DTOs.Address;
using MusicoStore.Web.ViewModels;

namespace MusicoStore.Web.Mappers
{
    public static class AddressViewModelMapper
    {
        public static AddressViewModel ToViewModel(AddressDTO dto)
        {
            return new AddressViewModel
            {
                Id = dto.Id,
                Street = dto.Street,
                HouseNumber = dto.HouseNumber,
                City = dto.City,
                PostCode = dto.PostCode,
                State = dto.State,
                UserId = dto.UserId,
                IsDefault = dto.IsDefault,
                IsActive = dto.IsActive
            };
        }

        public static AddressUpdateViewModel ToUpdateViewModel(AddressDTO dto)
        {
            return new AddressUpdateViewModel
            {
                Id = dto.Id,
                Street = dto.Street,
                HouseNumber = dto.HouseNumber,
                City = dto.City,
                PostCode = dto.PostCode,
                State = dto.State
            };
        }

        public static AddressCreateDTO ToCreateDTO(AddressCreateViewModel viewModel)
        {
            return new AddressCreateDTO
            {
                Street = viewModel.Street,
                HouseNumber = viewModel.HouseNumber,
                City = viewModel.City,
                PostCode = viewModel.PostCode,
                State = viewModel.State,
                UserId = viewModel.UserId,
                IsDefault = viewModel.IsDefault
            };
        }

        public static AddressUpdateDTO ToUpdateDTO(AddressUpdateViewModel viewModel)
        {
            return new AddressUpdateDTO
            {
                Street = viewModel.Street,
                HouseNumber = viewModel.HouseNumber,
                City = viewModel.City,
                PostCode = viewModel.PostCode,
                State = viewModel.State
            };
        }
    }
}
