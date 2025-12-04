using BusinessLayer.DTOs.AuditLog;
using Microsoft.AspNetCore.Http;

namespace BusinessLayer.Facades
{
    public interface IProductFacade
    {
        Task<string> SaveImageAsync(IFormFile? file, CancellationToken ct);
        Task<bool> DeleteImageByUrlAsync(string? url, CancellationToken ct);

        Task LogAsync(AuditLogCreateDTO dto, CancellationToken ct);
    }
}
