using Microsoft.Extensions.Caching.Memory;

namespace Tests.Services
{
    public class ManufacturerServiceTests : IDisposable
    {
        private MusicoStoreDBContext _dbContext;
        private ManufacturerService _manufacturerService;
        private Mock<ILogger<ManufacturerService>> _mockLogger;
        private readonly IMemoryCache _cache;

        public ManufacturerServiceTests()
        {
            var options = new DbContextOptionsBuilder<MusicoStoreDBContext>()
                .UseInMemoryDatabase(databaseName: $"TestDb_{Guid.NewGuid()}")
                .Options;

            _dbContext = new MusicoStoreDBContext(options);
            _mockLogger = new Mock<ILogger<ManufacturerService>>();
            _cache = new MemoryCache(new MemoryCacheOptions());
            _manufacturerService = new ManufacturerService(_dbContext, _mockLogger.Object, _cache);
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }

        #region GetAllAsync Tests

        [Fact]
        public async Task GetAllAsync_WithManufacturers_ReturnsAllManufacturersOrderedById()
        {
            // Arrange
            var manufacturers = new List<Manufacturer>
            {
                new Manufacturer { Name = "Sony", Country = "Japan", Website = "https://sony.com", IsActive = true, Created = DateTime.UtcNow },
                new Manufacturer { Name = "Fender", Country = "USA", Website = "https://fender.com", IsActive = true, Created = DateTime.UtcNow }
            };
            _dbContext.Manufacturers.AddRange(manufacturers);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _manufacturerService.GetAllAsync(CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Equal("Sony", result[0].Name);
            Assert.Equal("Fender", result[1].Name);
        }

        [Fact]
        public async Task GetAllAsync_WithNoManufacturers_ReturnsEmptyList()
        {
            // Act
            var result = await _manufacturerService.GetAllAsync(CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region GetAllActiveAsync Tests

        [Fact]
        public async Task GetAllActiveAsync_WithActiveAndInactiveManufacturers_ReturnsOnlyActive()
        {
            // Arrange
            var manufacturers = new List<Manufacturer>
            {
                new Manufacturer { Name = "Sony", Country = "Japan", Website = "https://sony.com", IsActive = true, Created = DateTime.UtcNow },
                new Manufacturer { Name = "Yamaha", Country = "Japan", Website = "https://yamaha.com", IsActive = false, Created = DateTime.UtcNow },
                new Manufacturer { Name = "Fender", Country = "USA", Website = "https://fender.com", IsActive = true, Created = DateTime.UtcNow }
            };
            _dbContext.Manufacturers.AddRange(manufacturers);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _manufacturerService.GetAllActiveAsync(CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.All(result, m => Assert.True(m.IsActive));
        }

        [Fact]
        public async Task GetAllActiveAsync_WithAllInactiveManufacturers_ReturnsEmptyList()
        {
            // Arrange
            var manufacturers = new List<Manufacturer>
            {
                new Manufacturer { Name = "Inactive1", Country = "USA", Website = "https://example1.com", IsActive = false, Created = DateTime.UtcNow },
                new Manufacturer { Name = "Inactive2", Country = "Japan", Website = "https://example2.com", IsActive = false, Created = DateTime.UtcNow }
            };
            _dbContext.Manufacturers.AddRange(manufacturers);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _manufacturerService.GetAllActiveAsync(CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region GetDetailAsync Tests

        [Fact]
        public async Task GetDetailAsync_WithValidIdAndActive_ReturnsManufacturerDetail()
        {
            // Arrange
            var manufacturer = new Manufacturer
            {
                Name = "Sony",
                Description = "Electronic manufacturer",
                Country = "Japan",
                Website = "https://sony.com",
                IsActive = true,
                Created = DateTime.UtcNow,
                Products = new List<Product>()
            };
            _dbContext.Manufacturers.Add(manufacturer);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _manufacturerService.GetDetailAsync(manufacturer.Id, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(manufacturer.Id, result.Id);
            Assert.Equal("Sony", result.Name);
            Assert.Equal("Electronic manufacturer", result.Description);
            Assert.Equal("Japan", result.Country);
        }

        [Fact]
        public async Task GetDetailAsync_WithValidIdButInactive_ReturnsNotNull()
        {
            // Arrange
            var manufacturer = new Manufacturer
            {
                Name = "Inactive Manufacturer",
                Country = "USA",
                Website = "https://example.com",
                IsActive = false,
                Created = DateTime.UtcNow,
                Products = new List<Product>()
            };
            _dbContext.Manufacturers.Add(manufacturer);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _manufacturerService.GetDetailAsync(manufacturer.Id, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(manufacturer.Id, result.Id);
        }

        [Fact]
        public async Task GetDetailAsync_WithInvalidId_ReturnsNull()
        {
            // Act
            var result = await _manufacturerService.GetDetailAsync(999, CancellationToken.None);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region CreateAsync Tests

        [Fact]
        public async Task CreateAsync_WithValidDto_CreatesManufacturerAndReturnsId()
        {
            // Arrange
            var dto = new ManufacturerCreateDTO
            {
                Name = "New Manufacturer",
                Description = "Test Description",
                Country = "Germany",
                Website = "https://example.com"
            };

            // Act
            var result = await _manufacturerService.CreateAsync(dto, CancellationToken.None);

            // Assert
            Assert.True(result > 0);
            var created = await _dbContext.Manufacturers.FirstOrDefaultAsync(m => m.Id == result);
            Assert.NotNull(created);
            Assert.Equal("New Manufacturer", created.Name);
            Assert.True(created.IsActive);
        }

        [Fact]
        public async Task CreateAsync_WithInvalidData_ThrowsException()
        {
            // Arrange
            var dto = new ManufacturerCreateDTO
            {
                Name = "  ",  // Empty/whitespace name
                Country = "USA",
                Website = "https://example.com"
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _manufacturerService.CreateAsync(dto, CancellationToken.None));
        }

        [Fact]
        public async Task CreateAsync_OnError_LogsException()
        {
            // Arrange
            var dto = new ManufacturerCreateDTO
            {
                Name = "Valid Name",
                Country = "USA",
                Website = "https://example.com"
            };

            // Simulate a database error by using a disposed context
            _dbContext.Dispose();

            // Act & Assert
            await Assert.ThrowsAsync<ObjectDisposedException>(() =>
                _manufacturerService.CreateAsync(dto, CancellationToken.None));

            // Verify error logging was called
            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v != null && v.ToString()!.Contains("Failed to create manufacturer")),
                    It.IsAny<Exception?>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }

        #endregion

        #region UpdateAsync Tests

        [Fact]
        public async Task UpdateAsync_WithValidIdAndActiveManufacturer_UpdatesAndReturnsTrue()
        {
            // Arrange
            var manufacturer = new Manufacturer
            {
                Name = "Original Name",
                Country = "Japan",
                Website = "https://original.com",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Manufacturers.Add(manufacturer);
            await _dbContext.SaveChangesAsync();

            var dto = new ManufacturerUpdateDTO
            {
                Name = "Updated Name",
                Description = "Updated Description",
                Country = "USA",
                Website = "https://updated.com",
                IsActive = true
            };

            // Act
            var result = await _manufacturerService.UpdateAsync(manufacturer.Id, dto, false, CancellationToken.None);

            // Assert
            Assert.True(result);
            var updated = await _dbContext.Manufacturers.FirstOrDefaultAsync(m => m.Id == manufacturer.Id);
            Assert.NotNull(updated);
            Assert.Equal("Updated Name", updated.Name);
            Assert.Equal("Updated Description", updated.Description);
            Assert.Equal("USA", updated.Country);
        }

        [Fact]
        public async Task UpdateAsync_WithInvalidId_ReturnsFalse()
        {
            // Arrange
            var dto = new ManufacturerUpdateDTO
            {
                Name = "Updated Name",
                Country = "USA",
                Website = "https://updated.com"
            };

            // Act
            var result = await _manufacturerService.UpdateAsync(999, dto, false, CancellationToken.None);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateAsync_WithInactiveManufacturerAndAllowInactiveFalse_ReturnsFalse()
        {
            // Arrange
            var manufacturer = new Manufacturer
            {
                Name = "Inactive",
                Country = "Japan",
                Website = "https://example.com",
                IsActive = false,
                Created = DateTime.UtcNow
            };
            _dbContext.Manufacturers.Add(manufacturer);
            await _dbContext.SaveChangesAsync();

            var dto = new ManufacturerUpdateDTO
            {
                Name = "Updated",
                Country = "USA",
                Website = "https://updated.com"
            };

            // Act
            var result = await _manufacturerService.UpdateAsync(manufacturer.Id, dto, false, CancellationToken.None);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateAsync_WithInactiveManufacturerAndAllowInactiveTrue_UpdatesAndReturnsTrue()
        {
            // Arrange
            var manufacturer = new Manufacturer
            {
                Name = "Inactive",
                Country = "Japan",
                Website = "https://example.com",
                IsActive = false,
                Created = DateTime.UtcNow
            };
            _dbContext.Manufacturers.Add(manufacturer);
            await _dbContext.SaveChangesAsync();

            var dto = new ManufacturerUpdateDTO
            {
                Name = "Updated Inactive",
                Country = "USA",
                Website = "https://updated.com",
                IsActive = false
            };

            // Act
            var result = await _manufacturerService.UpdateAsync(manufacturer.Id, dto, true, CancellationToken.None);

            // Assert
            Assert.True(result);
            var updated = await _dbContext.Manufacturers.FirstOrDefaultAsync(m => m.Id == manufacturer.Id);
            Assert.NotNull(updated);
            Assert.Equal("Updated Inactive", updated.Name);
        }

        #endregion

        #region SoftDeleteAsync Tests

        [Fact]
        public async Task SoftDeleteAsync_WithValidActiveManufacturer_SetsInactiveAndReturnsTrue()
        {
            // Arrange
            var manufacturer = new Manufacturer
            {
                Name = "To Delete",
                Country = "USA",
                Website = "https://example.com",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Manufacturers.Add(manufacturer);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _manufacturerService.SoftDeleteAsync(manufacturer.Id, CancellationToken.None);

            // Assert
            Assert.True(result);
            var deleted = await _dbContext.Manufacturers.FirstOrDefaultAsync(m => m.Id == manufacturer.Id);
            Assert.NotNull(deleted);
            Assert.False(deleted.IsActive);
        }

        [Fact]
        public async Task SoftDeleteAsync_WithInvalidId_ReturnsFalse()
        {
            // Act
            var result = await _manufacturerService.SoftDeleteAsync(999, CancellationToken.None);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task SoftDeleteAsync_WithAlreadyInactiveManufacturer_ReturnsFalse()
        {
            // Arrange
            var manufacturer = new Manufacturer
            {
                Name = "Already Inactive",
                Country = "USA",
                Website = "https://example.com",
                IsActive = false,
                Created = DateTime.UtcNow
            };
            _dbContext.Manufacturers.Add(manufacturer);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _manufacturerService.SoftDeleteAsync(manufacturer.Id, CancellationToken.None);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task SoftDeleteAsync_UpdatesTimestampOnDelete()
        {
            // Arrange
            var originalTime = DateTime.UtcNow.AddHours(-1);
            var manufacturer = new Manufacturer
            {
                Name = "To Delete",
                Country = "USA",
                Website = "https://example.com",
                IsActive = true,
                Created = originalTime,
                Updated = originalTime
            };
            _dbContext.Manufacturers.Add(manufacturer);
            await _dbContext.SaveChangesAsync();

            // Act
            await _manufacturerService.SoftDeleteAsync(manufacturer.Id, CancellationToken.None);

            // Assert
            var deleted = await _dbContext.Manufacturers.FirstOrDefaultAsync(m => m.Id == manufacturer.Id);
            Assert.NotNull(deleted);
            Assert.False(deleted.IsActive);
            Assert.True(deleted.Updated > originalTime);
        }

        #endregion

        #region Integration Tests

        [Fact]
        public async Task CompleteLifecycle_CreateUpdateDelete_Works()
        {
            // Arrange - Create
            var createDto = new ManufacturerCreateDTO
            {
                Name = "Lifecycle Test",
                Description = "Testing full lifecycle",
                Country = "Switzerland",
                Website = "https://lifecycle.com"
            };

            // Act - Create
            var id = await _manufacturerService.CreateAsync(createDto, CancellationToken.None);
            Assert.True(id > 0);

            // Act - Retrieve
            var detail = await _manufacturerService.GetDetailAsync(id, CancellationToken.None);
            Assert.NotNull(detail);
            Assert.Equal("Lifecycle Test", detail.Name);

            // Act - Update
            var updateDto = new ManufacturerUpdateDTO
            {
                Name = "Updated Lifecycle",
                Description = "Updated description",
                Country = "Italy",
                Website = "https://updated-lifecycle.com",
                IsActive = true
            };
            var updateResult = await _manufacturerService.UpdateAsync(id, updateDto, false, CancellationToken.None);
            Assert.True(updateResult);

            // Act - Verify Update
            var updated = await _manufacturerService.GetDetailAsync(id, CancellationToken.None);
            Assert.NotNull(updated);
            Assert.Equal("Updated Lifecycle", updated.Name);
            Assert.Equal("Italy", updated.Country);

            // Act - Delete
            var deleteResult = await _manufacturerService.SoftDeleteAsync(id, CancellationToken.None);
            Assert.True(deleteResult);


            // Assert - Verify in GetAllActive
            var allActive = await _manufacturerService.GetAllActiveAsync(CancellationToken.None);
            Assert.DoesNotContain(allActive, m => m.Id == id);
        }

        #endregion
    }
}
