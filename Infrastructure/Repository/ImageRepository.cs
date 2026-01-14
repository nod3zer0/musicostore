using Infrastructure.Models;
using System.Linq;

namespace Infrastructure.Repository
{
    public class ImageRepository : IRepository<Image>
    {
        private readonly string _parentPath;
        private readonly List<Image> _buffer = new();
        private readonly List<Image> _bufferToDelete = new();

        public ImageRepository(string parentPath)
        {
            _parentPath = parentPath;
        }

        public void Add(Image image)
        {
            _buffer.Add(image);
        }

        public void Delete(Image image)
        {
            if (_buffer.Contains(image))
            {
                _buffer.Remove(image);
                return;
            }
            
            _bufferToDelete.Add(image);
        }

        public async Task<Image?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var all = await GetAllAsync(ct);
            return all.FirstOrDefault(img => img.Id == id);
        }

        public async Task<IEnumerable<Image>> GetAllAsync(CancellationToken ct = default)
        {
            var persistedImages = await Task.WhenAll(
                Directory.GetFiles(_parentPath)
                    .Select(async filePath =>
                    {
                        var data = await File.ReadAllBytesAsync(filePath, ct);
                        return new Image { Id = GetImageIdFromFilePath(filePath), Data = data, FilePath = filePath };
                    })
            );

            return persistedImages.Concat(_buffer);
        }

        public async Task SaveChangesAsync(CancellationToken ct = default)
        {
            foreach (var image in _buffer)
            {
                var filePath = Path.Combine(_parentPath, image.FilePath);
                await File.WriteAllBytesAsync(filePath, image.Data, ct);
            }

            foreach (var image in _bufferToDelete)
            {
                var filePath = Path.Combine(_parentPath, Path.GetFileName(image.FilePath));
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }

            _buffer.Clear();
            _bufferToDelete.Clear();
        }

        public void DiscardChanges()
        {
            _buffer.Clear();
            _bufferToDelete.Clear();
        }

        private int GetImageIdFromFilePath(string filePath)
        {
            string fileName = Path.GetFileNameWithoutExtension(filePath);

            if (int.TryParse(fileName, out int imageId))
            {
                return imageId;
            }

            return 0;
        }
    }
}
