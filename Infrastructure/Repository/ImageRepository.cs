using Infrastructure.Models;

namespace Infrastructure.Repository
{
    public class ImageRepository : IRepository<Image>
    {
        private readonly string _parentPath;
        private readonly List<Image> _buffer = new();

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
            _buffer.Remove(image);
            
            // Delete the physical file if it exists
            var filePath = Path.Combine(_parentPath, Path.GetFileName(image.FilePath));
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

        public Image? GetById(int id)
        {
            return GetAll().FirstOrDefault(image => image.Id == id);
        }

        public IEnumerable<Image> GetAll()
        {
            var persistedImages = Directory.GetFiles(_parentPath)
                .Select(filePath =>
                {
                    var data = File.ReadAllBytes(filePath);
                    return new Image { Id = GetImageIdFromFilePath(filePath), Data = data, FilePath = filePath };
                });

            return persistedImages.Concat(_buffer);
        }

        public void SaveChanges()
        {
            foreach (var image in _buffer)
            {
                var filePath = Path.Combine(_parentPath, image.FilePath);
                File.WriteAllBytes(filePath, image.Data);
            }
            _buffer.Clear();
        }

        public void DiscardChanges()
        {
            _buffer.Clear();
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
