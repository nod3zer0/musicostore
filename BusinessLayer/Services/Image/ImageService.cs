using BusinessLayer.Mappers;
using Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;


namespace BusinessLayer.Services.Image
{
    public class ImageService : IImageService
    {
        private readonly IUnitOfWork _uow;
        private readonly ILogger<ImageService> _logger;

        public ImageService(IUnitOfWork uow, ILogger<ImageService> logger)
        {
            _uow = uow;
            _logger = logger;
        }

        public async Task<string> SaveImageAsync(IFormFile? file, CancellationToken ct = default)
        {
            try
            {
                var image = ImageMapper.ToEntity(file);
                if (image == null || file == null)
                {
                    return string.Empty;
                }

                var ext = Path.GetExtension(file.FileName);
                if (string.IsNullOrWhiteSpace(ext))
                {
                    ext = ".jpg";
                }

                image.FilePath = Guid.NewGuid().ToString() + ext;

                _uow.ImageRepository.Add(image);
                await _uow.Commit(ct);

                var fileName = Path.GetFileName(image.FilePath);
                return $"/files/{fileName}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save image file");
                _uow.Rollback();
                return string.Empty;
            }
        }

        public async Task<bool> DeleteImageByUrlAsync(string? url, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return false;
            }

            try
            {
                // Extract filename from URL (e.g., "/files/abc123.jpg" -> "abc123.jpg")
                var fileName = Path.GetFileName(url);
                if (string.IsNullOrWhiteSpace(fileName))
                {
                    _logger.LogWarning("Could not extract filename from url: {Url}", url);
                    return false;
                }

                // Find the image by matching the FilePath
                var images = await _uow.ImageRepository.GetAllAsync(ct);
                var img = images.FirstOrDefault(i =>
                    Path.GetFileName(i.FilePath).Equals(fileName, StringComparison.OrdinalIgnoreCase));

                if (img is null)
                {
                    _logger.LogInformation("Image with filename {FileName} not found for deletion (url: {Url})", fileName, url);
                    return false;
                }

                _uow.ImageRepository.Delete(img);
                await _uow.Commit(ct);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete existing image file: {Url}", url);
                _uow.Rollback();
                return false;
            }
        }
    }
}
