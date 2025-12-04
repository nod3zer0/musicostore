using BusinessLayer.DTOs.AuditLog;
using BusinessLayer.Services.AuditLog;
using BusinessLayer.Services.Image;
using Microsoft.AspNetCore.Http;

namespace BusinessLayer.Facades
{
    public class ProductFacade : IProductFacade
    {
        private readonly IImageService _imageService;
        private readonly IAuditLogService _auditLogService;

        public ProductFacade(
            IImageService imageService,
            IAuditLogService auditLogService)
        {
            _imageService = imageService;
            _auditLogService = auditLogService;
        }

        public Task<string> SaveImageAsync(IFormFile? file, CancellationToken ct)
            => _imageService.SaveImageAsync(file, ct);

        public Task<bool> DeleteImageByUrlAsync(string? url, CancellationToken ct)
            => _imageService.DeleteImageByUrlAsync(url, ct);

        public Task LogAsync(AuditLogCreateDTO dto, CancellationToken ct)
            => _auditLogService.LogAsync(dto, ct);
    }
}
