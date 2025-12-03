using BusinessLayer.DTOs.Manufacturer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services.Manufacturer
{
    public interface IManufacturerService
    {
        Task<IReadOnlyList<ManufacturerDTO>> GetAllAsync(CancellationToken ct);
        Task<IReadOnlyList<ManufacturerDTO>> GetAllActiveAsync(CancellationToken ct);
        Task<ManufacturerDetailDTO?> GetDetailAsync(int id, CancellationToken ct);
        Task<int> CreateAsync(ManufacturerCreateDTO dto, CancellationToken ct);
        Task<bool> UpdateAsync(int id, ManufacturerUpdateDTO dto, bool allowInactive, CancellationToken ct);
        Task<bool> SoftDeleteAsync(int id, CancellationToken ct);
    }
}
