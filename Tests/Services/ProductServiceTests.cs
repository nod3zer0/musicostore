using BusinessLayer.DTOs.Product;
using BusinessLayer.QueryObjects.Product;
using BusinessLayer.Services.AuditLog;
using BusinessLayer.Services.Image;
using BusinessLayer.Services.Products;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace Tests.Services;

/// <summary>
/// Tests for ProductService using mocking for external dependencies (ImageService and AuditLogService)
/// Tests cover CRUD operations, filtering, stock management, and edge cases
/// </summary>
public class ProductServiceTests : IDisposable
{
    private readonly MusicoStoreDBContext _context;
    private readonly Mock<ILogger<ProductService>> _loggerMock;
    private readonly Mock<IImageService> _imageService;
    private readonly Mock<IAuditLogService> _auditLogService;
    private readonly ProductService _productService;

    public ProductServiceTests()
    {
        // Setup in-memory database
        var options = new DbContextOptionsBuilder<MusicoStoreDBContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        _context = new MusicoStoreDBContext(options);

        // Setup mocks
        _loggerMock = new Mock<ILogger<ProductService>>();
        _imageService = new Mock<IImageService>();
        _auditLogService = new Mock<IAuditLogService>();

        // Create service with mocked dependencies
        _productService = new ProductService(
            _context,
            _loggerMock.Object,
            _imageService.Object,
            _auditLogService.Object
        );

        SeedTestData();
    }

    private void SeedTestData()
    {
        var manufacturer1 = new Manufacturer
        {
            Id = 1,
            Name = "Yamaha",
            Country = "Japan",
            Website = "https://www.yamaha.com",
            Created = DateTime.UtcNow,
            IsActive = true
        };

        var manufacturer2 = new Manufacturer
        {
            Id = 2,
            Name = "Fender",
            Country = "USA",
            Website = "https://www.fender.com",
            Created = DateTime.UtcNow,
            IsActive = true
        };

        _context.Manufacturers.AddRange(manufacturer1, manufacturer2);

        // Add categories for primary category support
        var categories = new[]
        {
            new Category
            {
                Id = 1,
                Name = "Guitars",
                Description = "String instruments",
                Created = DateTime.UtcNow,
                IsActive = true
            },
            new Category
            {
                Id = 2,
                Name = "Electric",
                Description = "Electric instruments",
                Created = DateTime.UtcNow,
                IsActive = true
            },
            new Category
            {
                Id = 3,
                Name = "Acoustic",
                Description = "Acoustic instruments",
                Created = DateTime.UtcNow,
                IsActive = true
            }
        };

        _context.Categories.AddRange(categories);

        var products = new[]
        {
            new Product
            {
                Id = 1,
                Name = "Electric Guitar",
                Description = "Professional electric guitar",
                Price = 1200.00m,
                Stock = 10,
                ManufacturerId = 1,
                PrimaryCategoryId = 2,
                ImageUrl = "guitar.jpg",
                Created = DateTime.UtcNow,
                IsActive = true
            },
            new Product
            {
                Id = 2,
                Name = "Bass Guitar",
                Description = "4-string bass guitar",
                Price = 800.00m,
                Stock = 5,
                ManufacturerId = 2,
                PrimaryCategoryId = 2,
                ImageUrl = "bass.jpg",
                Created = DateTime.UtcNow,
                IsActive = true
            },
            new Product
            {
                Id = 3,
                Name = "Acoustic Guitar",
                Description = "Classical acoustic guitar",
                Price = 500.00m,
                Stock = 0,
                ManufacturerId = 1,
                PrimaryCategoryId = 3,
                ImageUrl = "acoustic.jpg",
                Created = DateTime.UtcNow,
                IsActive = true
            },
            new Product
            {
                Id = 4,
                Name = "Inactive Product",
                Description = "This product is inactive",
                Price = 100.00m,
                Stock = 20,
                ManufacturerId = 1,
                PrimaryCategoryId = 1,
                ImageUrl = "inactive.jpg",
                Created = DateTime.UtcNow,
                IsActive = false
            }
        };

        _context.Products.AddRange(products);

        // Add ProductCategories to link products with categories
        var productCategories = new[]
        {
            new ProductCategory { Id = 1, ProductID = 1, CategoryID = 2, Created = DateTime.UtcNow, IsActive = true }, // Electric Guitar -> Electric
            new ProductCategory { Id = 2, ProductID = 1, CategoryID = 1, Created = DateTime.UtcNow, IsActive = true }, // Electric Guitar -> Guitars
            new ProductCategory { Id = 3, ProductID = 2, CategoryID = 2, Created = DateTime.UtcNow, IsActive = true }, // Bass Guitar -> Electric
            new ProductCategory { Id = 4, ProductID = 2, CategoryID = 1, Created = DateTime.UtcNow, IsActive = true }, // Bass Guitar -> Guitars
            new ProductCategory { Id = 5, ProductID = 3, CategoryID = 3, Created = DateTime.UtcNow, IsActive = true }, // Acoustic Guitar -> Acoustic
            new ProductCategory { Id = 6, ProductID = 3, CategoryID = 1, Created = DateTime.UtcNow, IsActive = true }, // Acoustic Guitar -> Guitars
            new ProductCategory { Id = 7, ProductID = 4, CategoryID = 1, Created = DateTime.UtcNow, IsActive = true }  // Inactive Product -> Guitars
        };

        _context.ProductCategories.AddRange(productCategories);
        _context.SaveChanges();
    }

    [Fact]
    public async Task GetAllAsync_WithNoFilter_ReturnsAllActiveProducts()
    {
        // Arrange
        var filter = new ProductFilterDTO { OnlyActive = true };
        var ct = CancellationToken.None;

        // Act
        var result = await _productService.GetAllAsync(filter, ct);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count); // Only active products
        Assert.All(result, p => Assert.True(p.IsActive));
    }

    [Fact]
    public async Task GetAllAsync_WithNameFilter_ReturnsMatchingProducts()
    {
        // Arrange
        var filter = new ProductFilterDTO { Name = "Guitar", OnlyActive = true };
        var ct = CancellationToken.None;

        // Act
        var result = await _productService.GetAllAsync(filter, ct);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count);
        Assert.All(result, p => Assert.Contains("Guitar", p.Name));
    }

    [Fact]
    public async Task GetAllAsync_WithPriceRange_ReturnsProductsInRange()
    {
        // Arrange
        var filter = new ProductFilterDTO
        {
            MinPrice = 500m,
            MaxPrice = 1000m,
            OnlyActive = true
        };
        var ct = CancellationToken.None;

        // Act
        var result = await _productService.GetAllAsync(filter, ct);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count); // Bass and Acoustic
        Assert.All(result, p =>
        {
            Assert.True(p.Price >= 500m);
            Assert.True(p.Price <= 1000m);
        });
    }

    [Fact]
    public async Task GetAllAsync_WithStockFilter_ReturnsInStockProducts()
    {
        // Arrange
        var filter = new ProductFilterDTO { OnlyInStock = true, OnlyActive = true };
        var ct = CancellationToken.None;

        // Act
        var result = await _productService.GetAllAsync(filter, ct);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count); // Electric and Bass (stock > 0)
        Assert.All(result, p => Assert.True(p.Stock > 0));
    }

    [Fact]
    public async Task GetDetailAsync_WithValidId_ReturnsProductDetail()
    {
        // Arrange
        var productId = 1;
        var ct = CancellationToken.None;

        // Act
        var result = await _productService.GetDetailAsync(productId, ct);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(productId, result.Id);
        Assert.Equal("Electric Guitar", result.Name);
        Assert.Equal(1200.00m, result.Price);
        Assert.NotNull(result.Manufacturer);
        Assert.Equal("Yamaha", result.Manufacturer.Name);
    }

    [Fact]
    public async Task GetDetailAsync_WithInvalidId_ReturnsNull()
    {
        // Arrange
        var invalidId = 999;
        var ct = CancellationToken.None;

        // Act
        var result = await _productService.GetDetailAsync(invalidId, ct);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetDetailAsync_WithInactiveProduct_ReturnsProduct()
    {
        // Arrange
        var inactiveProductId = 4;
        var ct = CancellationToken.None;

        // Act
        var result = await _productService.GetDetailAsync(inactiveProductId, ct);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(inactiveProductId, result.Id);
    }

    [Fact]
    public async Task CreateAsync_WithValidData_CreatesProductAndReturnsId()
    {
        // Arrange
        var imageUrl = "new-product.jpg";
        _imageService
            .Setup(x => x.SaveImageAsync(It.IsAny<Microsoft.AspNetCore.Http.IFormFile>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(imageUrl);

        var dto = new ProductCreateDTO
        {
            Name = "New Product",
            Description = "Test product",
            Price = 300m,
            Stock = 15,
            ManufacturerId = 1,
            PrimaryCategoryId = 1,
            CategoryIds = new List<int> { 1, 2 },
            Image = null
        };
        var ct = CancellationToken.None;

        // Act
        var result = await _productService.CreateAsync(dto, ct);

        // Assert
        Assert.True(result > 0);
        var createdProduct = await _context.Products.FindAsync(result);
        Assert.NotNull(createdProduct);
        Assert.Equal("New Product", createdProduct.Name);
        Assert.Equal(300m, createdProduct.Price);
        Assert.Equal(15, createdProduct.Stock);
        Assert.Equal(1, createdProduct.PrimaryCategoryId);
        Assert.True(createdProduct.IsActive);

        // Verify image service was called
        _imageService.Verify(
            x => x.SaveImageAsync(It.IsAny<Microsoft.AspNetCore.Http.IFormFile>(), ct),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithValidData_UpdatesProductAndLogsAudit()
    {
        // Arrange
        var productId = 1;
        var dto = new ProductUpdateDTO
        {
            Name = "Updated Guitar",
            Description = "Updated description",
            Price = 1300m,
            Stock = 12,
            ManufacturerId = 2,
            PrimaryCategoryId = 2,
            CategoryIds = new List<int> { 1, 2 },
            Image = null
        };
        var ct = CancellationToken.None;

        // Act
        var result = await _productService.UpdateAsync(productId, dto, allowInactive: false, ct);

        // Assert
        Assert.True(result);
        var updatedProduct = await _context.Products.FindAsync(productId);
        Assert.NotNull(updatedProduct);
        Assert.Equal("Updated Guitar", updatedProduct.Name);
        Assert.Equal(1300m, updatedProduct.Price);
        Assert.Equal(12, updatedProduct.Stock);
        Assert.Equal(2, updatedProduct.ManufacturerId);
        Assert.Equal(2, updatedProduct.PrimaryCategoryId);
        Assert.NotNull(updatedProduct.Updated);

        // Verify audit log was called
        _auditLogService.Verify(
            x => x.LogAsync(It.IsAny<BusinessLayer.DTOs.AuditLog.AuditLogCreateDTO>(), ct),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithInvalidId_ReturnsFalse()
    {
        // Arrange
        var invalidId = 999;
        var dto = new ProductUpdateDTO
        {
            Name = "Test",
            Description = "Test",
            Price = 100m,
            Stock = 1,
            ManufacturerId = 1,
            PrimaryCategoryId = 1,
            CategoryIds = new List<int> { 1 }
        };
        var ct = CancellationToken.None;

        // Act
        var result = await _productService.UpdateAsync(invalidId, dto, allowInactive: false, ct);

        // Assert
        Assert.False(result);

        // Verify audit log was NOT called
        _auditLogService.Verify(
            x => x.LogAsync(It.IsAny<BusinessLayer.DTOs.AuditLog.AuditLogCreateDTO>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WithNewImage_DeletesOldImageAndSavesNew()
    {
        // Arrange
        var productId = 1;
        var oldImageUrl = "guitar.jpg";
        var newImageUrl = "new-guitar.jpg";

        _imageService
            .Setup(x => x.DeleteImageByUrlAsync(oldImageUrl, CancellationToken.None))
            .ReturnsAsync(true);

        _imageService
            .Setup(x => x.SaveImageAsync(It.IsAny<Microsoft.AspNetCore.Http.IFormFile>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(newImageUrl);

        var mockFile = new Mock<Microsoft.AspNetCore.Http.IFormFile>();
        mockFile.Setup(f => f.Length).Returns(1024);
        mockFile.Setup(f => f.FileName).Returns("new-guitar.jpg");

        var dto = new ProductUpdateDTO
        {
            Name = "Updated Guitar",
            Description = "Test",
            Price = 1200m,
            Stock = 10,
            ManufacturerId = 1,
            PrimaryCategoryId = 2, // Electric
            CategoryIds = new List<int> { 1, 2 }, // Guitars and Electric
            Image = mockFile.Object
        };
        var ct = CancellationToken.None;

        // Act
        var result = await _productService.UpdateAsync(productId, dto, allowInactive: false, ct);

        // Assert
        Assert.True(result);

        // Verify old image was deleted
        _imageService.Verify(x => x.DeleteImageByUrlAsync(oldImageUrl, CancellationToken.None), Times.Once);

        // Verify new image was saved
        _imageService.Verify(
            x => x.SaveImageAsync(It.IsAny<Microsoft.AspNetCore.Http.IFormFile>(), ct),
            Times.Once);
    }

    [Fact]
    public async Task SoftDeleteAsync_WithValidId_DeactivatesProduct()
    {
        // Arrange
        var productId = 1;
        var ct = CancellationToken.None;

        // Act
        var result = await _productService.SoftDeleteAsync(productId, ct);

        // Assert
        Assert.True(result);
        var deletedProduct = await _context.Products.FindAsync(productId);
        Assert.NotNull(deletedProduct);
        Assert.False(deletedProduct.IsActive);
        Assert.NotNull(deletedProduct.Updated);
    }

    [Fact]
    public async Task SoftDeleteAsync_WithInvalidId_ReturnsFalse()
    {
        // Arrange
        var invalidId = 999;
        var ct = CancellationToken.None;

        // Act
        var result = await _productService.SoftDeleteAsync(invalidId, ct);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task SoftDeleteAsync_WithAlreadyInactiveProduct_ReturnsFalse()
    {
        // Arrange
        var inactiveProductId = 4;
        var ct = CancellationToken.None;

        // Act
        var result = await _productService.SoftDeleteAsync(inactiveProductId, ct);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task CreateAsync_PropagatesException_WhenImageSaveFails()
    {
        // Arrange
        _imageService
            .Setup(x => x.SaveImageAsync(It.IsAny<Microsoft.AspNetCore.Http.IFormFile>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Image save failed"));

        var dto = new ProductCreateDTO
        {
            Name = "New Product",
            Description = "Test",
            Price = 100m,
            Stock = 5,
            ManufacturerId = 1,
            PrimaryCategoryId = 1, // Guitars
            CategoryIds = new List<int> { 1 }, // Guitars
            Image = null
        };
        var ct = CancellationToken.None;

        // Act & Assert - Verify exception is properly propagated
        var exception = await Assert.ThrowsAsync<Exception>(() => _productService.CreateAsync(dto, ct));
        Assert.Equal("Image save failed", exception.Message);

        // Verify the logger was called to log the error
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception, string>>()!),
            Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_WithManufacturerFilter_ReturnsProductsFromManufacturer()
    {
        // Arrange
        var filter = new ProductFilterDTO { ManufacturerId = 1, OnlyActive = true };
        var ct = CancellationToken.None;

        // Act
        var result = await _productService.GetAllAsync(filter, ct);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count); // Electric and Acoustic (both active and from Yamaha)
        Assert.All(result, p => Assert.Equal(1, p.ManufacturerId));
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
