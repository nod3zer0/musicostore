using BusinessLayer.Services.Image;
using Infrastructure;
using Infrastructure.Models;
using Infrastructure.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using System.Text;

namespace Tests.Services;

/// <summary>
/// Unit tests for ImageService using mocking for dependencies
/// Tests service logic without touching the file system
/// </summary>
public class ImageServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<IRepository<Image>> _imageRepositoryMock;
    private readonly Mock<ILogger<ImageService>> _loggerMock;
    private readonly ImageService _imageService;

    public ImageServiceTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _imageRepositoryMock = new Mock<IRepository<Image>>();
        _loggerMock = new Mock<ILogger<ImageService>>();

        _uowMock.Setup(u => u.ImageRepository).Returns(_imageRepositoryMock.Object);
        
        _imageService = new ImageService(_uowMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task SaveImageAsync_WithValidFile_CallsRepositoryAndReturnsUrl()
    {
        // Arrange
        var file = CreateMockFormFile("test.jpg", "image/jpeg", "fake image content");

        // Act
        var result = await _imageService.SaveImageAsync(file, CancellationToken.None);

        // Assert
        Assert.NotEmpty(result);
        Assert.StartsWith("/files/", result);
        Assert.EndsWith(".jpg", result);
        
        // Verify repository was called
        _imageRepositoryMock.Verify(r => r.Add(It.Is<Image>(img => 
            img.FilePath.EndsWith(".jpg") && 
            img.Data.Length > 0)), Times.Once);
        
        // Verify commit was called
        _uowMock.Verify(u => u.Commit(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task SaveImageAsync_WithNullFile_ReturnsEmptyString()
    {
        // Act
        var result = await _imageService.SaveImageAsync(null, CancellationToken.None);

        // Assert
        Assert.Equal(string.Empty, result);
        
        // Verify repository was never called
        _imageRepositoryMock.Verify(r => r.Add(It.IsAny<Image>()), Times.Never);
        _uowMock.Verify(u => u.Commit(CancellationToken.None), Times.Never);
    }

    [Fact]
    public async Task SaveImageAsync_WithFileWithoutExtension_DefaultsToJpg()
    {
        // Arrange
        var file = CreateMockFormFile("testfile", "image/jpeg", "fake image content");

        // Act
        var result = await _imageService.SaveImageAsync(file, CancellationToken.None);

        // Assert
        Assert.NotEmpty(result);
        Assert.EndsWith(".jpg", result);
        
        // Verify repository was called with .jpg extension
        _imageRepositoryMock.Verify(r => r.Add(It.Is<Image>(img => 
            img.FilePath.EndsWith(".jpg"))), Times.Once);
    }

    [Fact]
    public async Task SaveImageAsync_PreservesFileExtension()
    {
        // Arrange
        var file = CreateMockFormFile("test.png", "image/png", "fake png content");

        // Act
        var result = await _imageService.SaveImageAsync(file, CancellationToken.None);

        // Assert
        Assert.EndsWith(".png", result);
        
        // Verify repository was called with .png extension
        _imageRepositoryMock.Verify(r => r.Add(It.Is<Image>(img => 
            img.FilePath.EndsWith(".png"))), Times.Once);
    }

    [Fact]
    public async Task SaveImageAsync_CreatesUniqueFileNames()
    {
        // Arrange
        var file1 = CreateMockFormFile("test.jpg", "image/jpeg", "content 1");
        var file2 = CreateMockFormFile("test.jpg", "image/jpeg", "content 2");

        // Act
        var result1 = await _imageService.SaveImageAsync(file1, CancellationToken.None);
        var result2 = await _imageService.SaveImageAsync(file2, CancellationToken.None);

        // Assert
        Assert.NotEqual(result1, result2);
        
        // Verify repository Add was called twice
        _imageRepositoryMock.Verify(r => r.Add(It.IsAny<Image>()), Times.Exactly(2));
        _uowMock.Verify(u => u.Commit(CancellationToken.None), Times.Exactly(2));
    }

    [Fact]
    public async Task DeleteImageByUrlAsync_WithValidUrl_CallsRepositoryDelete()
    {
        // Arrange
        var imageUrl = "/files/test-guid-123.jpg";
        var mockImage = new Image 
        { 
            Id = 1, 
            FilePath = "test-guid-123.jpg", 
            Data = new byte[] { 1, 2, 3 } 
        };
        
        _imageRepositoryMock.Setup(r => r.GetAllAsync(CancellationToken.None))
            .ReturnsAsync(new[] { mockImage });

        // Act
        var result = await _imageService.DeleteImageByUrlAsync(imageUrl);

        // Assert
        Assert.True(result);
        
        // Verify repository delete was called
        _imageRepositoryMock.Verify(r => r.Delete(It.Is<Image>(img => 
            img.FilePath == mockImage.FilePath)), Times.Once);
        _uowMock.Verify(u => u.Commit(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task DeleteImageByUrlAsync_WithNullUrl_ReturnsFalse()
    {
        // Act
        var result = await _imageService.DeleteImageByUrlAsync(null);

        // Assert
        Assert.False(result);
    }



    [Fact]
    public async Task DeleteImageByUrlAsync_WithNonExistentFile_ReturnsFalse()
    {
        // Arrange
        var nonExistentUrl = "/files/nonexistent-file.jpg";
        
        _imageRepositoryMock.Setup(r => r.GetAllAsync(CancellationToken.None))
            .ReturnsAsync(Enumerable.Empty<Image>());

        // Act
        var result = await _imageService.DeleteImageByUrlAsync(nonExistentUrl);

        // Assert
        Assert.False(result);
        
        // Verify delete was never called
        _imageRepositoryMock.Verify(r => r.Delete(It.IsAny<Image>()), Times.Never);
    }

    [Fact]
    public async Task DeleteImageByUrlAsync_WithInvalidUrl_ReturnsFalse()
    {
        // Arrange
        var invalidUrl = "/files/";

        // Act
        var result = await _imageService.DeleteImageByUrlAsync(invalidUrl);

        // Assert
        Assert.False(result);
        
        // Verify warning was logged
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Could not extract filename")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()!),
            Times.Once);
    }

    [Fact]
    public async Task DeleteImageByUrlAsync_WithDifferentCasing_DeletesFile()
    {
        // Arrange
        var mockImage = new Image 
        { 
            Id = 1, 
            FilePath = "test.jpg", 
            Data = new byte[] { 1, 2, 3 } 
        };
        
        _imageRepositoryMock.Setup(r => r.GetAllAsync(CancellationToken.None))
            .ReturnsAsync(new[] { mockImage });
        
        var upperCaseUrl = "/files/TEST.JPG";

        // Act
        var result = await _imageService.DeleteImageByUrlAsync(upperCaseUrl);

        // Assert
        Assert.True(result);
        
        // Verify delete was called (case-insensitive matching)
        _imageRepositoryMock.Verify(r => r.Delete(It.IsAny<Image>()), Times.Once);
    }



    [Fact]
    public async Task SaveImageAsync_OnException_RollsBackAndReturnsEmpty()
    {
        // Arrange
        var file = CreateMockFormFile("test.jpg", "image/jpeg", "content");
        
        _uowMock.Setup(u => u.Commit(CancellationToken.None))
            .Throws(new Exception("Database error"));

        // Act
        var result = await _imageService.SaveImageAsync(file, CancellationToken.None);

        // Assert
        Assert.Equal(string.Empty, result);
        
        // Verify rollback was called
        _uowMock.Verify(u => u.Rollback(), Times.Once);
        
        // Verify error was logged
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Failed to save image file")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()!),
            Times.Once);
    }

    [Fact]
    public async Task DeleteImageByUrlAsync_OnException_RollsBackAndReturnsFalse()
    {
        // Arrange
        var mockImage = new Image 
        { 
            Id = 1, 
            FilePath = "test.jpg", 
            Data = new byte[] { 1, 2, 3 } 
        };
        
        _imageRepositoryMock.Setup(r => r.GetAllAsync(CancellationToken.None))
            .ReturnsAsync(new[] { mockImage });
        
        _uowMock.Setup(u => u.Commit(CancellationToken.None))
            .Throws(new Exception("Delete failed"));

        // Act
        var result = await _imageService.DeleteImageByUrlAsync("/files/test.jpg");

        // Assert
        Assert.False(result);
        
        // Verify rollback was called
        _uowMock.Verify(u => u.Rollback(), Times.Once);
        
        // Verify error was logged
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Failed to delete existing image file")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()!),
            Times.Once);
    }

    /// <summary>
    /// Helper method to create a mock IFormFile
    /// </summary>
    private IFormFile CreateMockFormFile(string fileName, string contentType, string content)
    {
        var bytes = Encoding.UTF8.GetBytes(content);
        
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.FileName).Returns(fileName);
        fileMock.Setup(f => f.ContentType).Returns(contentType);
        fileMock.Setup(f => f.Length).Returns(bytes.Length);
        fileMock.Setup(f => f.OpenReadStream()).Returns(() => new MemoryStream(bytes));
        
        // Setup CopyTo to write bytes to the target stream
        fileMock.Setup(f => f.CopyTo(It.IsAny<Stream>()))
            .Callback<Stream>(s => s.Write(bytes, 0, bytes.Length));
        
        fileMock.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .Callback<Stream, CancellationToken>((s, ct) => s.Write(bytes, 0, bytes.Length))
            .Returns(Task.CompletedTask);

        return fileMock.Object;
    }
}
