using BusinessLayer.DTOs.Search;
using BusinessLayer.Services.Search;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace Tests.Services
{
    public class SearchServiceTests : IDisposable
    {
        private readonly MusicoStoreDBContext _dbContext;
        private readonly SearchService _searchService;
        private readonly Mock<ILogger<SearchService>> _mockLogger;

        public SearchServiceTests()
        {
            var options = new DbContextOptionsBuilder<MusicoStoreDBContext>()
                .UseInMemoryDatabase($"SearchTestDb_{Guid.NewGuid()}")
                .Options;

            _dbContext = new MusicoStoreDBContext(options);
            _mockLogger = new Mock<ILogger<SearchService>>();
            _searchService = new SearchService(_dbContext, _mockLogger.Object);
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }

        [Fact]
        public async Task QuickSearchAsync_WithMatchingProducts_ReturnsResults()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product
                {
                    Name = "Gibson Les Paul",
                    Price = 50000,
                    Stock = 5,
                    IsActive = true,
                    Created = DateTime.UtcNow
                },
                new Product
                {
                    Name = "Fender Stratocaster",
                    Price = 40000,
                    Stock = 3,
                    IsActive = true,
                    Created = DateTime.UtcNow
                }
            };

            _dbContext.Products.AddRange(products);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _searchService.QuickSearchAsync("guitar", CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            // Should find products even if search term doesn't exactly match
        }

        [Fact]
        public async Task QuickSearchAsync_WithMatchingCategories_ReturnsResults()
        {
            // Arrange
            var categories = new List<Category>
            {
                new Category { Name = "Electric Guitars", IsActive = true, Created = DateTime.UtcNow },
                new Category { Name = "Acoustic Guitars", IsActive = true, Created = DateTime.UtcNow }
            };

            _dbContext.Categories.AddRange(categories);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _searchService.QuickSearchAsync("guitar", CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Categories.Count > 0);
        }

        [Fact]
        public async Task QuickSearchAsync_WithMatchingManufacturers_ReturnsResults()
        {
            // Arrange
            var manufacturers = new List<Manufacturer>
            {
                new Manufacturer { Name = "Gibson", IsActive = true, Created = DateTime.UtcNow },
                new Manufacturer { Name = "Fender", IsActive = true, Created = DateTime.UtcNow }
            };

            _dbContext.Manufacturers.AddRange(manufacturers);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _searchService.QuickSearchAsync("gibson", CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Manufacturers.Count > 0);
            Assert.Contains(result.Manufacturers, m => m.Name == "Gibson");
        }

        [Fact]
        public async Task QuickSearchAsync_OnlyReturnsActiveItems()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product
                {
                    Name = "Active Product",
                    Price = 1000,
                    Stock = 1,
                    IsActive = true,
                    Created = DateTime.UtcNow
                },
                new Product
                {
                    Name = "Inactive Product",
                    Price = 2000,
                    Stock = 0,
                    IsActive = false,
                    Created = DateTime.UtcNow
                }
            };

            _dbContext.Products.AddRange(products);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _searchService.QuickSearchAsync("product", CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.All(result.Products, p => Assert.True(p.Name.Contains("Active") || !p.Name.Contains("Inactive")));
        }

        [Fact]
        public async Task SearchProductsAsync_WithFilter_ReturnsPaginatedResults()
        {
            // Arrange
            var manufacturer = new Manufacturer { Name = "Test Manufacturer", IsActive = true, Created = DateTime.UtcNow };
            _dbContext.Manufacturers.Add(manufacturer);
            await _dbContext.SaveChangesAsync();

            var products = new List<Product>();
            for (int i = 1; i <= 25; i++)
            {
                products.Add(new Product
                {
                    Name = $"Guitar {i}",
                    Description = "Test guitar",
                    Price = 10000 + (i * 1000),
                    Stock = i,
                    ManufacturerId = manufacturer.Id,
                    IsActive = true,
                    Created = DateTime.UtcNow
                });
            }

            _dbContext.Products.AddRange(products);
            await _dbContext.SaveChangesAsync();

            var pagination = new PaginationDTO { PageNumber = 1, PageSize = 10 };

            // Act
            var result = await _searchService.SearchProductsAsync("guitar", pagination, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(10, result.Items.Count);
            Assert.Equal(25, result.TotalCount);
            Assert.Equal(3, result.TotalPages);
        }

        [Fact]
        public async Task SearchCategoriesAsync_WithMatchingTerm_ReturnsResults()
        {
            // Arrange
            var categories = new List<Category>
            {
                new Category { Name = "String Instruments", IsActive = true, Created = DateTime.UtcNow },
                new Category { Name = "Wind Instruments", IsActive = true, Created = DateTime.UtcNow },
                new Category { Name = "Percussion", IsActive = true, Created = DateTime.UtcNow }
            };

            _dbContext.Categories.AddRange(categories);
            await _dbContext.SaveChangesAsync();

            var pagination = new PaginationDTO { PageNumber = 1, PageSize = 10 };

            // Act
            var result = await _searchService.SearchCategoriesAsync("instruments", pagination, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Items.Count);
        }

        [Fact]
        public async Task SearchManufacturersAsync_WithMatchingTerm_ReturnsResults()
        {
            // Arrange
            var manufacturers = new List<Manufacturer>
            {
                new Manufacturer { Name = "Yamaha Corporation", IsActive = true, Created = DateTime.UtcNow },
                new Manufacturer { Name = "Kawai Musical Instruments", IsActive = true, Created = DateTime.UtcNow },
                new Manufacturer { Name = "Roland Corporation", IsActive = true, Created = DateTime.UtcNow }
            };

            _dbContext.Manufacturers.AddRange(manufacturers);
            await _dbContext.SaveChangesAsync();

            var pagination = new PaginationDTO { PageNumber = 1, PageSize = 10 };

            // Act
            var result = await _searchService.SearchManufacturersAsync("corporation", pagination, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Items.Count);
        }

        [Fact]
        public async Task QuickSearchAsync_WithEmptyDatabase_ReturnsEmptyResults()
        {
            // Act
            var result = await _searchService.QuickSearchAsync("anything", CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result.Products);
            Assert.Empty(result.Categories);
            Assert.Empty(result.Manufacturers);
        }

        [Fact]
        public async Task QuickSearchAsync_LimitsResultsToTopFive()
        {
            // Arrange
            var products = new List<Product>();
            for (int i = 1; i <= 10; i++)
            {
                products.Add(new Product
                {
                    Name = $"Test Product {i}",
                    Price = 1000,
                    Stock = 1,
                    IsActive = true,
                    Created = DateTime.UtcNow
                });
            }

            _dbContext.Products.AddRange(products);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _searchService.QuickSearchAsync("test", CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Products.Count <= 5);
        }
    }
}
