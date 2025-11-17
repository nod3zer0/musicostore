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

        public Task<string> SaveImageAsync(IFormFile? file, CancellationToken ct)
        {
            try
            {
                var image = ImageMapper.ToEntity(file);
                if (image == null || file == null)
                {
                    return Task.FromResult(string.Empty);
                }

                var ext = Path.GetExtension(file.FileName);
                if (string.IsNullOrWhiteSpace(ext))
                {
                    ext = ".jpg";
                }

                image.FilePath = Guid.NewGuid().ToString() + ext;

                _uow.ImageRepository.Add(image);
                _uow.Commit();

                var fileName = Path.GetFileName(image.FilePath);
                return Task.FromResult($"/files/{fileName}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save image file");
                _uow.Rollback();
                return Task.FromResult(string.Empty);
            }
        }

        public Task<bool> DeleteImageByUrlAsync(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return Task.FromResult(false);
            }

            try
            {
                // Extract filename from URL (e.g., "/files/abc123.jpg" -> "abc123.jpg")
                var fileName = Path.GetFileName(url);
                if (string.IsNullOrWhiteSpace(fileName))
                {
                    _logger.LogWarning("Could not extract filename from url: {Url}", url);
                    return Task.FromResult(false);
                }

                // Find the image by matching the FilePath
                var images = _uow.ImageRepository.GetAll();
                var img = images.FirstOrDefault(i =>
                    Path.GetFileName(i.FilePath).Equals(fileName, StringComparison.OrdinalIgnoreCase));

                if (img is null)
                {
                    _logger.LogInformation("Image with filename {FileName} not found for deletion (url: {Url})", fileName, url);
                    return Task.FromResult(false);
                }

                _uow.ImageRepository.Delete(img);
                _uow.Commit();
                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete existing image file: {Url}", url);
                _uow.Rollback();
                return Task.FromResult(false);
            }
        }
    }
}
