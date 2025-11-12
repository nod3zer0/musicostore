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

        public async Task<string> SaveImageAsync(IFormFile? file, CancellationToken ct)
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
                _uow.Commit();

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

        public async Task<bool> DeleteImageByUrlAsync(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return false;
            }

            try
            {
                var id = TryParseImageIdFromUrl(url);
                if (id is null)
                {
                    _logger.LogWarning("Could not parse image id from url: {Url}", url);
                    return false;
                }

                var img = _uow.ImageRepository.GetById(id.Value);
                if (img is null)
                {
                    _logger.LogInformation("Image with id {Id} not found for deletion (url: {Url})", id, url);
                    return false;
                }

                _uow.ImageRepository.Delete(img);
                _uow.Commit();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete existing image file: {Url}", url);
                _uow.Rollback();
                return false;
            }
        }

        private static int? TryParseImageIdFromUrl(string url)
        {
            try
            {
                var fileName = Path.GetFileName(url);
                if (string.IsNullOrWhiteSpace(fileName))
                {
                    return null;
                }

                var nameNoExt = Path.GetFileNameWithoutExtension(fileName);
                return int.TryParse(nameNoExt, out var id) ? id : (int?)null;
            }
            catch
            {
                return null;
            }
        }
    }
}
