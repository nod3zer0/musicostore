using BusinessLayer.DTOs.Category;
using BusinessLayer.Services.Category;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;

namespace Tests.Services
{
    public class CategoryServiceTests : IDisposable
    {
        private readonly MusicoStoreDBContext _dbContext;
        private readonly CategoryService _categoryService;
        private readonly Mock<ILogger<CategoryService>> _mockLogger;
        private readonly IMemoryCache _cache;

        public CategoryServiceTests()
        {
            var options = new DbContextOptionsBuilder<MusicoStoreDBContext>()
                .UseInMemoryDatabase($"CategoryTestDb_{Guid.NewGuid()}")
                .Options;

            _dbContext = new MusicoStoreDBContext(options);
            _mockLogger = new Mock<ILogger<CategoryService>>();
            _cache = new MemoryCache(new MemoryCacheOptions());
            _categoryService = new CategoryService(_dbContext, _mockLogger.Object, _cache);
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }


        [Fact]
        public async Task GetAllAsync_WithCategories_ReturnsAll()
        {
            var categories = new List<Category>
            {
                new Category { Name = "Guitars", IsActive = true, Created = DateTime.UtcNow },
                new Category { Name = "Keyboards", IsActive = true, Created = DateTime.UtcNow }
            };

            _dbContext.Categories.AddRange(categories);
            await _dbContext.SaveChangesAsync();

            var result = await _categoryService.GetAllAsync(CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Equal("Guitars", result[0].Name);
            Assert.Equal("Keyboards", result[1].Name);
        }

        [Fact]
        public async Task GetAllAsync_WithNoCategories_ReturnsEmpty()
        {
            var result = await _categoryService.GetAllAsync(CancellationToken.None);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllActiveAsync_ReturnsOnlyActive()
        {
            var categories = new List<Category>
            {
                new Category { Name = "Active1", IsActive = true, Created = DateTime.UtcNow },
                new Category { Name = "Inactive", IsActive = false, Created = DateTime.UtcNow },
                new Category { Name = "Active2", IsActive = true, Created = DateTime.UtcNow }
            };

            _dbContext.Categories.AddRange(categories);
            await _dbContext.SaveChangesAsync();

            var result = await _categoryService.GetAllActiveAsync(CancellationToken.None);

            Assert.Equal(2, result.Count);
            Assert.All(result, c => Assert.True(c.IsActive));
        }

        [Fact]
        public async Task GetAllActiveAsync_WhenAllInactive_ReturnsEmpty()
        {
            var categories = new List<Category>
            {
                new Category { Name = "C1", IsActive = false, Created = DateTime.UtcNow },
                new Category { Name = "C2", IsActive = false, Created = DateTime.UtcNow }
            };

            _dbContext.Categories.AddRange(categories);
            await _dbContext.SaveChangesAsync();

            var result = await _categoryService.GetAllActiveAsync(CancellationToken.None);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetActiveDetailAsync_WithActiveCategory_ReturnsDetail()
        {
            var category = new Category
            {
                Name = "Strings",
                Description = "String instruments",
                IsActive = true,
                Created = DateTime.UtcNow,
                SubCategories = new List<Category>()
            };

            _dbContext.Categories.Add(category);
            await _dbContext.SaveChangesAsync();

            var result = await _categoryService.GetActiveDetailAsync(category.Id, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(category.Id, result.Id);
            Assert.Equal("Strings", result.Name);
        }

        [Fact]
        public async Task GetActiveDetailAsync_InactiveCategory_ReturnsNull()
        {
            var category = new Category
            {
                Name = "Hidden",
                IsActive = false,
                Created = DateTime.UtcNow
            };

            _dbContext.Categories.Add(category);
            await _dbContext.SaveChangesAsync();

            var result = await _categoryService.GetActiveDetailAsync(category.Id, CancellationToken.None);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetActiveDetailAsync_InvalidId_ReturnsNull()
        {
            var result = await _categoryService.GetActiveDetailAsync(999, CancellationToken.None);

            Assert.Null(result);
        }

        [Fact]
        public async Task CreateAsync_WithValidDto_ReturnsIdAndCreatesCategory()
        {
            var dto = new CategoryCreateDTO
            {
                Name = "Percussion",
                Description = "Drums & Percussion"
            };

            var id = await _categoryService.CreateAsync(dto, CancellationToken.None);

            Assert.True(id > 0);

            var created = await _dbContext.Categories.FindAsync(id);
            Assert.NotNull(created);
            Assert.Equal("Percussion", created.Name);
            Assert.True(created.IsActive);
        }

        [Fact]
        public async Task CreateAsync_DatabaseFailure_LogsError()
        {
            var dto = new CategoryCreateDTO
            {
                Name = "Something",
                Description = "Test"
            };

            _dbContext.Dispose();

            await Assert.ThrowsAsync<ObjectDisposedException>(() =>
                _categoryService.CreateAsync(dto, CancellationToken.None));

            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.IsAny<It.IsAnyType>(),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_WithValidId_UpdatesCategory()
        {
            var category = new Category
            {
                Name = "Wind",
                Description = "Woodwind",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Categories.Add(category);
            await _dbContext.SaveChangesAsync();

            var dto = new CategoryUpdateDTO
            {
                Name = "Wind Updated",
                Description = "Updated Desc",
                IsActive = true
            };

            var result = await _categoryService.UpdateAsync(category.Id, dto, false, CancellationToken.None);

            Assert.True(result);

            var updated = await _dbContext.Categories.FindAsync(category.Id);
            Assert.NotNull(updated);
            Assert.Equal("Wind Updated", updated.Name);
            Assert.Equal("Updated Desc", updated.Description);
        }

        [Fact]
        public async Task UpdateAsync_InvalidId_ReturnsFalse()
        {
            var dto = new CategoryUpdateDTO { Name = "Updated", IsActive = true };

            var result = await _categoryService.UpdateAsync(999, dto, false, CancellationToken.None);

            Assert.False(result);
        }

        [Fact]
        public async Task UpdateAsync_InactiveAndAllowInactiveFalse_ReturnsFalse()
        {
            var category = new Category
            {
                Name = "Inactive",
                IsActive = false,
                Created = DateTime.UtcNow
            };
            _dbContext.Categories.Add(category);
            await _dbContext.SaveChangesAsync();

            var dto = new CategoryUpdateDTO { Name = "Update", IsActive = false };

            var result = await _categoryService.UpdateAsync(category.Id, dto, false, CancellationToken.None);

            Assert.False(result);
        }

        [Fact]
        public async Task UpdateAsync_InactiveButAllowInactiveTrue_Updates()
        {
            var category = new Category
            {
                Name = "Inactive",
                IsActive = false,
                Created = DateTime.UtcNow
            };
            _dbContext.Categories.Add(category);
            await _dbContext.SaveChangesAsync();

            var dto = new CategoryUpdateDTO { Name = "Updated Inactive", IsActive = false };

            var result = await _categoryService.UpdateAsync(category.Id, dto, true, CancellationToken.None);

            Assert.True(result);
        }

        [Fact]
        public async Task SoftDeleteAsync_ValidActiveCategory_SoftDeletes()
        {
            var category = new Category
            {
                Name = "Delete Me",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Categories.Add(category);
            await _dbContext.SaveChangesAsync();

            var result = await _categoryService.SoftDeleteAsync(category.Id, CancellationToken.None);

            Assert.True(result);

            var deleted = await _dbContext.Categories.FindAsync(category.Id);
            Assert.NotNull(deleted);
            Assert.False(deleted.IsActive);
        }

        [Fact]
        public async Task SoftDeleteAsync_InvalidId_ReturnsFalse()
        {
            var result = await _categoryService.SoftDeleteAsync(999, CancellationToken.None);

            Assert.False(result);
        }

        [Fact]
        public async Task SoftDeleteAsync_AlreadyInactive_ReturnsFalse()
        {
            var category = new Category
            {
                Name = "Already Deleted",
                IsActive = false,
                Created = DateTime.UtcNow
            };
            _dbContext.Categories.Add(category);
            await _dbContext.SaveChangesAsync();

            var result = await _categoryService.SoftDeleteAsync(category.Id, CancellationToken.None);

            Assert.False(result);
        }

        [Fact]
        public async Task SoftDeleteAsync_UpdatesTimestamp()
        {
            var oldTime = DateTime.UtcNow.AddHours(-1);

            var category = new Category
            {
                Name = "Timestamp",
                IsActive = true,
                Created = oldTime,
                Updated = oldTime
            };

            _dbContext.Categories.Add(category);
            await _dbContext.SaveChangesAsync();

            await _categoryService.SoftDeleteAsync(category.Id, CancellationToken.None);

            var updated = await _dbContext.Categories.FindAsync(category.Id);
            Assert.NotNull(updated);
            Assert.True(updated.Updated > oldTime);
        }

        [Fact]
        public async Task GetActiveDetailAsync_ReturnsParentAndSubcategories()
        {
            // Arrange
            var parent = new Category
            {
                Name = "Parent",
                IsActive = true,
                Created = DateTime.UtcNow
            };

            var child1 = new Category
            {
                Name = "Child1",
                IsActive = true,
                ParentCategory = parent,
                Created = DateTime.UtcNow
            };

            var child2 = new Category
            {
                Name = "Child2",
                IsActive = true,
                ParentCategory = parent,
                Created = DateTime.UtcNow
            };

            _dbContext.Categories.AddRange(parent, child1, child2);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _categoryService.GetActiveDetailAsync(parent.Id, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.SubCategoryCount);
            Assert.Equal("Parent", result.Name);
            Assert.NotNull(result.SubCategories);
            Assert.Equal(2, result.SubCategories!.Count);
        }


        [Fact]
        public async Task UpdateAsync_SettingCategoryAsOwnParent_ReturnsFalse()
        {
            // Arrange
            var category = new Category
            {
                Name = "Self",
                IsActive = true,
                Created = DateTime.UtcNow
            };

            _dbContext.Categories.Add(category);
            await _dbContext.SaveChangesAsync();

            var dto = new CategoryUpdateDTO
            {
                Name = "Self",
                ParentCategoryID = category.Id,
                IsActive = true
            };

            // Act
            var result = await _categoryService.UpdateAsync(category.Id, dto, true, CancellationToken.None);

            // Assert
            Assert.False(result);
        }


        [Fact]
        public async Task CompleteLifecycle_WorksAsExpected()
        {
            // CREATE
            var createDto = new CategoryCreateDTO
            {
                Name = "Lifecycle",
                Description = "Root category"
            };

            var id = await _categoryService.CreateAsync(createDto, CancellationToken.None);
            Assert.True(id > 0);

            // READ
            var detail = await _categoryService.GetActiveDetailAsync(id, CancellationToken.None);
            Assert.NotNull(detail);
            Assert.Equal("Lifecycle", detail.Name);

            // UPDATE
            var updateDto = new CategoryUpdateDTO
            {
                Name = "Lifecycle Updated",
                Description = "Updated",
                IsActive = true
            };

            var updateResult = await _categoryService.UpdateAsync(id, updateDto, false, CancellationToken.None);
            Assert.True(updateResult);

            var updated = await _categoryService.GetActiveDetailAsync(id, CancellationToken.None);
            Assert.NotNull(updated);
            Assert.Equal("Lifecycle Updated", updated.Name);

            // DELETE
            var deleteResult = await _categoryService.SoftDeleteAsync(id, CancellationToken.None);
            Assert.True(deleteResult);

            var deleted = await _categoryService.GetActiveDetailAsync(id, CancellationToken.None);
            Assert.Null(deleted);
        }

        // *** CACHING TESTS ***

        [Fact]
        public async Task GetAllActiveAsync_CachesResults_OnFirstCall()
        {
            // Arrange
            var category = new Category
            {
                Name = "TestCategory",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Categories.Add(category);
            await _dbContext.SaveChangesAsync();

            // Act - First call
            var result1 = await _categoryService.GetAllActiveAsync(CancellationToken.None);

            // Act - Second call (should use cache)
            var result2 = await _categoryService.GetAllActiveAsync(CancellationToken.None);

            // Assert - Same instance = cached
            Assert.Same(result1, result2);
        }

        [Fact]
        public async Task GetActiveDetailAsync_CachesResults_OnFirstCall()
        {
            // Arrange
            var category = new Category
            {
                Name = "DetailTest",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Categories.Add(category);
            await _dbContext.SaveChangesAsync();

            // Act - First call
            var result1 = await _categoryService.GetActiveDetailAsync(category.Id, CancellationToken.None);

            // Act - Second call (should use cache)
            var result2 = await _categoryService.GetActiveDetailAsync(category.Id, CancellationToken.None);

            // Assert - Same instance = cached
            Assert.Same(result1, result2);
        }

        [Fact]
        public async Task CreateAsync_InvalidatesCache()
        {
            // Arrange - Populate cache with initial data
            var initialCategory = new Category
            {
                Name = "Initial",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Categories.Add(initialCategory);
            await _dbContext.SaveChangesAsync();

            // Populate cache by calling GetAllActiveAsync
            var cachedResult = await _categoryService.GetAllActiveAsync(CancellationToken.None);
            Assert.Single(cachedResult); // Verify we have 1 category cached

            // Act - Create new category (should invalidate cache)
            var createDto = new CategoryCreateDTO
            {
                Name = "NewCategory",
                Description = "Test"
            };
            await _categoryService.CreateAsync(createDto, CancellationToken.None);

            // Act - Call GetAllActiveAsync again
            var result = await _categoryService.GetAllActiveAsync(CancellationToken.None);

            // Assert - Result should be different instance (cache was invalidated)
            Assert.NotSame(cachedResult, result);
            // And should now contain 2 categories
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task UpdateAsync_InvalidatesCache()
        {
            // Arrange - Create a category
            var category = new Category
            {
                Name = "Original",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Categories.Add(category);
            await _dbContext.SaveChangesAsync();

            // Populate both list cache and detail cache
            var cachedList = await _categoryService.GetAllActiveAsync(CancellationToken.None);
            var cachedDetail = await _categoryService.GetActiveDetailAsync(category.Id, CancellationToken.None);
            Assert.NotNull(cachedDetail);

            // Act - Update category (should invalidate caches)
            var updateDto = new CategoryUpdateDTO
            {
                Name = "Updated",
                Description = "Updated Desc",
                IsActive = true
            };
            await _categoryService.UpdateAsync(category.Id, updateDto, false, CancellationToken.None);

            // Act - Call again
            var newList = await _categoryService.GetAllActiveAsync(CancellationToken.None);
            var newDetail = await _categoryService.GetActiveDetailAsync(category.Id, CancellationToken.None);

            // Assert - Results should be different instances (caches were invalidated)
            Assert.NotSame(cachedList, newList);
            Assert.NotSame(cachedDetail, newDetail);
            // And should have updated data
            Assert.Equal("Updated", newDetail!.Name);
        }

        [Fact]
        public async Task SoftDeleteAsync_InvalidatesCache()
        {
            // Arrange - Create two categories
            var category1 = new Category
            {
                Name = "ToDelete",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            var category2 = new Category
            {
                Name = "ToKeep",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Categories.AddRange(category1, category2);
            await _dbContext.SaveChangesAsync();

            // Populate caches
            var cachedList = await _categoryService.GetAllActiveAsync(CancellationToken.None);
            Assert.Equal(2, cachedList.Count);

            // Act - Soft delete one category (should invalidate caches)
            await _categoryService.SoftDeleteAsync(category1.Id, CancellationToken.None);

            // Act - Call GetAllActiveAsync again
            var newList = await _categoryService.GetAllActiveAsync(CancellationToken.None);

            // Assert - Result should be different instance (cache was invalidated)
            Assert.NotSame(cachedList, newList);
            // And should now contain only 1 active category
            Assert.Single(newList);
            Assert.Equal("ToKeep", newList[0].Name);
        }
    }
}
