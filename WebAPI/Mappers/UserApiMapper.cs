using BusinessLayer.DTOs.User;
using MusicoStore.Models.User;
using MusicoStore.Models.Address;

namespace MusicoStore.Mappers
{
    public static class UserApiMapper
    {
        public static UserModel ToModel(UserDto dto)
        {
            if (dto == null)
            {
                return new UserModel();
            }

            return new UserModel
            {
                Id = dto.Id,
                Username = dto.Username,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName
            };
        }

        public static List<UserModel> ToModelList(IEnumerable<UserDto> dtos)
        {
            if (dtos == null)
                return new List<UserModel>();

            return dtos.Select(ToModel).ToList();
        }

        public static UserDetailModel ToDetailModel(UserDetailDto dto)
        {
            if (dto == null)
                return new UserDetailModel();

            return new UserDetailModel
            {
                Id = dto.Id,
                Username = dto.Username,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                IsActive = dto.IsActive,
                Addresses = dto.Addresses?
                    .Select(a => new AddressModel
                    {
                        Id = a.Id,
                        Street = a.Street,
                        HouseNumber = a.HouseNumber,
                        City = a.City,
                        PostCode = a.PostCode,
                        State = a.State,
                        UserId = a.UserId,
                        IsDefault = a.IsDefault,
                        Created = a.Created
                    })
                    .ToList() ?? new List<AddressModel>()
            };
        }

        /* ------- To DTOs ------- */
        public static UserCreateDto ToCreateDto(UserCreateModel model)
        {
            return new UserCreateDto
            {
                Username = model.Username,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName
            };
        }

        public static UserUpdateDto ToUpdateDto(UserUpdateModel model)
        {
            return new UserUpdateDto
            {
                Username = model.Username,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                IsActive = model.IsActive
            };
        }
    }
}
