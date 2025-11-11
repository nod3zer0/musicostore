using BusinessLayer.DTOs.Manufacturer;
using DataAccessLayer.Models;


namespace BusinessLayer.Mappers
{
    public static class ManufacturerMapper
    {
        public static ManufacturerDTO ToDto(Manufacturer manufacturer)
        {
            if (manufacturer == null)
            {
                throw new ArgumentNullException(nameof(manufacturer));
            }

            return new ManufacturerDTO
            {
                Id = manufacturer.Id,
                Name = manufacturer.Name,
                Description = manufacturer.Description,
                Country = manufacturer.Country,
                Website = manufacturer.Website,
                IsActive = manufacturer.IsActive
            };
        }
    }
}
