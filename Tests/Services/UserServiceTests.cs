using BusinessLayer.DTOs.User;
using BusinessLayer.Services.User;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace Tests.Services
{
    public class UserServiceTests : IDisposable
    {
        private MusicoStoreDBContext _dbContext;
        private UserService _userService;
        private Mock<ILogger<UserService>> _mockLogger;

        public UserServiceTests()
        {
            var options = new DbContextOptionsBuilder<MusicoStoreDBContext>()
                .UseInMemoryDatabase(databaseName: $"TestDb_{Guid.NewGuid()}")
                .Options;

            _dbContext = new MusicoStoreDBContext(options);
            _mockLogger = new Mock<ILogger<UserService>>();
            _userService = new UserService(_dbContext, _mockLogger.Object);
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }

        #region GetAllAsync Tests

        [Fact]
        public async Task GetAllAsync_WithUsers_ReturnsAllUsersOrderedById()
        {
            // Arrange
            var users = new List<User>
            {
                new User { Username = "john_doe", Email = "john@example.com", FirstName = "John", LastName = "Doe", IsActive = true, Created = DateTime.UtcNow },
                new User { Username = "jane_smith", Email = "jane@example.com", FirstName = "Jane", LastName = "Smith", IsActive = true, Created = DateTime.UtcNow }
            };
            _dbContext.Users.AddRange(users);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _userService.GetAllAsync(CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Equal("john_doe", result[0].Username);
            Assert.Equal("jane_smith", result[1].Username);
        }

        [Fact]
        public async Task GetAllAsync_WithNoUsers_ReturnsEmptyList()
        {
            // Act
            var result = await _userService.GetAllAsync(CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region GetAllActiveAsync Tests

        [Fact]
        public async Task GetAllActiveAsync_WithActiveAndInactiveUsers_ReturnsOnlyActive()
        {
            // Arrange
            var users = new List<User>
            {
                new User { Username = "active_user1", Email = "active1@example.com", IsActive = true, Created = DateTime.UtcNow },
                new User { Username = "inactive_user", Email = "inactive@example.com", IsActive = false, Created = DateTime.UtcNow },
                new User { Username = "active_user2", Email = "active2@example.com", IsActive = true, Created = DateTime.UtcNow }
            };
            _dbContext.Users.AddRange(users);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _userService.GetAllActiveAsync(CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.All(result, u => Assert.True(u.IsActive));
        }

        [Fact]
        public async Task GetAllActiveAsync_WithAllInactiveUsers_ReturnsEmptyList()
        {
            // Arrange
            var users = new List<User>
            {
                new User { Username = "inactive1", Email = "inactive1@example.com", IsActive = false, Created = DateTime.UtcNow },
                new User { Username = "inactive2", Email = "inactive2@example.com", IsActive = false, Created = DateTime.UtcNow }
            };
            _dbContext.Users.AddRange(users);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _userService.GetAllActiveAsync(CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region GetDetailAsync Tests

        [Fact]
        public async Task GetDetailAsync_WithValidIdAndActive_ReturnsUserDetail()
        {
            // Arrange
            var user = new User
            {
                Username = "detail_user",
                Email = "detail@example.com",
                FirstName = "Detail",
                LastName = "User",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _userService.GetDetailAsync(user.Id, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(user.Id, result.Id);
            Assert.Equal("detail_user", result.Username);
            Assert.Equal("detail@example.com", result.Email);
            Assert.Equal("Detail", result.FirstName);
            Assert.Equal("User", result.LastName);
        }

        [Fact]
        public async Task GetDetailAsync_WithValidIdButInactive_ReturnsNull()
        {
            // Arrange
            var user = new User
            {
                Username = "inactive_detail_user",
                Email = "inactive_detail@example.com",
                IsActive = false,
                Created = DateTime.UtcNow
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _userService.GetDetailAsync(user.Id, CancellationToken.None);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetDetailAsync_WithInvalidId_ReturnsNull()
        {
            // Act
            var result = await _userService.GetDetailAsync(999, CancellationToken.None);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region CreateAsync Tests

        [Fact]
        public async Task CreateAsync_WithValidDto_CreatesUserAndReturnsId()
        {
            // Arrange
            var dto = new UserCreateDto
            {
                Username = "new_user",
                Email = "newuser@example.com",
                FirstName = "New",
                LastName = "User"
            };

            // Act
            var result = await _userService.CreateAsync(dto, CancellationToken.None);

            // Assert
            Assert.True(result > 0);
            var created = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == result);
            Assert.NotNull(created);
            Assert.Equal("new_user", created.Username);
            Assert.Equal("newuser@example.com", created.Email);
            Assert.True(created.IsActive);
        }

        [Fact]
        public async Task CreateAsync_WithMinimalData_CreatesUserSuccessfully()
        {
            // Arrange
            var dto = new UserCreateDto
            {
                Username = "minimal_user",
                Email = "minimal@example.com"
            };

            // Act
            var result = await _userService.CreateAsync(dto, CancellationToken.None);

            // Assert
            Assert.True(result > 0);
            var created = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == result);
            Assert.NotNull(created);
            Assert.Equal("minimal_user", created.Username);
            Assert.Null(created.FirstName);
            Assert.Null(created.LastName);
        }

        [Fact]
        public async Task CreateAsync_WithEmptyUsername_ThrowsException()
        {
            // Arrange
            var dto = new UserCreateDto
            {
                Username = "  ",
                Email = "test@example.com"
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _userService.CreateAsync(dto, CancellationToken.None));
        }

        [Fact]
        public async Task CreateAsync_WithEmptyEmail_ThrowsException()
        {
            // Arrange
            var dto = new UserCreateDto
            {
                Username = "test_user",
                Email = "  "
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _userService.CreateAsync(dto, CancellationToken.None));
        }

        [Fact]
        public async Task CreateAsync_WithNullDto_ThrowsArgumentNullException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() =>
                _userService.CreateAsync(null!, CancellationToken.None));
        }

        [Fact]
        public async Task CreateAsync_OnError_LogsException()
        {
            // Arrange
            var dto = new UserCreateDto
            {
                Username = "valid_user",
                Email = "valid@example.com"
            };

            // Simulate a database error by using a disposed context
            _dbContext.Dispose();

            // Act & Assert
            await Assert.ThrowsAsync<ObjectDisposedException>(() =>
                _userService.CreateAsync(dto, CancellationToken.None));

            // Verify error logging was called
            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v != null && v.ToString()!.Contains("Failed to create user")),
                    It.IsAny<Exception?>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }

        #endregion

        #region UpdateAsync Tests

        [Fact]
        public async Task UpdateAsync_WithValidIdAndActiveUser_UpdatesAndReturnsTrue()
        {
            // Arrange
            var user = new User
            {
                Username = "original_user",
                Email = "original@example.com",
                FirstName = "Original",
                LastName = "User",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            var dto = new UserUpdateDto
            {
                Username = "updated_user",
                Email = "updated@example.com",
                FirstName = "Updated",
                LastName = "User",
                IsActive = true
            };

            // Act
            var result = await _userService.UpdateAsync(user.Id, dto, false, CancellationToken.None);

            // Assert
            Assert.True(result);
            var updated = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
            Assert.NotNull(updated);
            Assert.Equal("updated_user", updated.Username);
            Assert.Equal("updated@example.com", updated.Email);
            Assert.Equal("Updated", updated.FirstName);
            Assert.Equal("User", updated.LastName);
        }

        [Fact]
        public async Task UpdateAsync_WithInvalidId_ReturnsFalse()
        {
            // Arrange
            var dto = new UserUpdateDto
            {
                Username = "updated_user",
                Email = "updated@example.com"
            };

            // Act
            var result = await _userService.UpdateAsync(999, dto, false, CancellationToken.None);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateAsync_WithInactiveUserAndAllowInactiveFalse_ReturnsFalse()
        {
            // Arrange
            var user = new User
            {
                Username = "inactive_user",
                Email = "inactive@example.com",
                IsActive = false,
                Created = DateTime.UtcNow
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            var dto = new UserUpdateDto
            {
                Username = "updated",
                Email = "updated@example.com"
            };

            // Act
            var result = await _userService.UpdateAsync(user.Id, dto, false, CancellationToken.None);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateAsync_WithInactiveUserAndAllowInactiveTrue_UpdatesAndReturnsTrue()
        {
            // Arrange
            var user = new User
            {
                Username = "inactive_user",
                Email = "inactive@example.com",
                IsActive = false,
                Created = DateTime.UtcNow
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            var dto = new UserUpdateDto
            {
                Username = "updated_inactive",
                Email = "updated@example.com",
                IsActive = false
            };

            // Act
            var result = await _userService.UpdateAsync(user.Id, dto, true, CancellationToken.None);

            // Assert
            Assert.True(result);
            var updated = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
            Assert.NotNull(updated);
            Assert.Equal("updated_inactive", updated.Username);
        }

        [Fact]
        public async Task UpdateAsync_WithEmptyUsername_ThrowsException()
        {
            // Arrange
            var user = new User
            {
                Username = "test_user",
                Email = "test@example.com",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            var dto = new UserUpdateDto
            {
                Username = "  ",
                Email = "updated@example.com"
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _userService.UpdateAsync(user.Id, dto, false, CancellationToken.None));
        }

        [Fact]
        public async Task UpdateAsync_WithEmptyEmail_ThrowsException()
        {
            // Arrange
            var user = new User
            {
                Username = "test_user",
                Email = "test@example.com",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            var dto = new UserUpdateDto
            {
                Username = "updated_user",
                Email = "  "
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _userService.UpdateAsync(user.Id, dto, false, CancellationToken.None));
        }

        #endregion

        #region SoftDeleteAsync Tests

        [Fact]
        public async Task SoftDeleteAsync_WithValidActiveUser_SetsInactiveAndReturnsTrue()
        {
            // Arrange
            var user = new User
            {
                Username = "to_delete",
                Email = "delete@example.com",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _userService.SoftDeleteAsync(user.Id, CancellationToken.None);

            // Assert
            Assert.True(result);
            var deleted = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
            Assert.NotNull(deleted);
            Assert.False(deleted.IsActive);
        }

        [Fact]
        public async Task SoftDeleteAsync_WithInvalidId_ReturnsFalse()
        {
            // Act
            var result = await _userService.SoftDeleteAsync(999, CancellationToken.None);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task SoftDeleteAsync_WithAlreadyInactiveUser_ReturnsFalse()
        {
            // Arrange
            var user = new User
            {
                Username = "already_inactive",
                Email = "inactive@example.com",
                IsActive = false,
                Created = DateTime.UtcNow
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _userService.SoftDeleteAsync(user.Id, CancellationToken.None);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task SoftDeleteAsync_UpdatesTimestampOnDelete()
        {
            // Arrange
            var originalTime = DateTime.UtcNow.AddHours(-1);
            var user = new User
            {
                Username = "timestamp_test",
                Email = "timestamp@example.com",
                IsActive = true,
                Created = originalTime,
                Updated = originalTime
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            // Act
            await _userService.SoftDeleteAsync(user.Id, CancellationToken.None);

            // Assert
            var deleted = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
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
            var createDto = new UserCreateDto
            {
                Username = "lifecycle_user",
                Email = "lifecycle@example.com",
                FirstName = "Lifecycle",
                LastName = "Test"
            };

            // Act - Create
            var id = await _userService.CreateAsync(createDto, CancellationToken.None);
            Assert.True(id > 0);

            // Act - Retrieve
            var detail = await _userService.GetDetailAsync(id, CancellationToken.None);
            Assert.NotNull(detail);
            Assert.Equal("lifecycle_user", detail.Username);

            // Act - Update
            var updateDto = new UserUpdateDto
            {
                Username = "updated_lifecycle_user",
                Email = "updated_lifecycle@example.com",
                FirstName = "Updated",
                LastName = "Lifecycle",
                IsActive = true
            };
            var updateResult = await _userService.UpdateAsync(id, updateDto, false, CancellationToken.None);
            Assert.True(updateResult);

            // Act - Verify Update
            var updated = await _userService.GetDetailAsync(id, CancellationToken.None);
            Assert.NotNull(updated);
            Assert.Equal("updated_lifecycle_user", updated.Username);
            Assert.Equal("updated_lifecycle@example.com", updated.Email);
            Assert.Equal("Updated", updated.FirstName);

            // Act - Delete
            var deleteResult = await _userService.SoftDeleteAsync(id, CancellationToken.None);
            Assert.True(deleteResult);

            // Act - Verify Delete (should return null since it's inactive)
            var deleted = await _userService.GetDetailAsync(id, CancellationToken.None);
            Assert.Null(deleted);

            // Assert - Verify in GetAllActive
            var allActive = await _userService.GetAllActiveAsync(CancellationToken.None);
            Assert.DoesNotContain(allActive, u => u.Id == id);
        }

        [Fact]
        public async Task GetAllActiveAsync_DoesNotReturnDeletedUsers()
        {
            // Arrange
            var users = new List<User>
            {
                new User { Username = "user1", Email = "user1@example.com", IsActive = true, Created = DateTime.UtcNow },
                new User { Username = "user2", Email = "user2@example.com", IsActive = true, Created = DateTime.UtcNow },
                new User { Username = "user3", Email = "user3@example.com", IsActive = true, Created = DateTime.UtcNow }
            };
            _dbContext.Users.AddRange(users);
            await _dbContext.SaveChangesAsync();

            // Act - Delete one user
            var deleteResult = await _userService.SoftDeleteAsync(users[1].Id, CancellationToken.None);
            Assert.True(deleteResult);

            // Act - Get all active
            var result = await _userService.GetAllActiveAsync(CancellationToken.None);

            // Assert
            Assert.Equal(2, result.Count);
            Assert.DoesNotContain(result, u => u.Username == "user2");
        }

        [Fact]
        public async Task CreateAsync_SetsCreatedTimestampAutomatically()
        {
            // Arrange
            var beforeTime = DateTime.UtcNow;
            var dto = new UserCreateDto
            {
                Username = "timestamp_user",
                Email = "timestamp@example.com"
            };

            // Act
            var id = await _userService.CreateAsync(dto, CancellationToken.None);
            var afterTime = DateTime.UtcNow;

            // Assert
            var created = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id);
            Assert.NotNull(created);
            Assert.True(created.Created >= beforeTime && created.Created <= afterTime);
        }

        #endregion

        #region Address Integration Tests

        [Fact]
        public async Task GetDetailAsync_WithUserHavingAddresses_ReturnsAllAddresses()
        {
            // Arrange
            var user = new User
            {
                Username = "user_with_addresses",
                Email = "user_with_addresses@example.com",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            var addresses = new List<Address>
            {
                new Address
                {
                    UserId = user.Id,
                    Street = "Main Street",
                    HouseNumber = "123",
                    City = "Prague",
                    PostCode = 11000,
                    State = "Czech Republic",
                    IsDefault = true,
                    IsActive = true,
                    Created = DateTime.UtcNow
                },
                new Address
                {
                    UserId = user.Id,
                    Street = "Secondary Street",
                    HouseNumber = "456",
                    City = "Brno",
                    PostCode = 60200,
                    State = "Czech Republic",
                    IsDefault = false,
                    IsActive = true,
                    Created = DateTime.UtcNow
                }
            };
            _dbContext.Addresses.AddRange(addresses);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _userService.GetDetailAsync(user.Id, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Addresses.Count);
            Assert.Contains(result.Addresses, a => a.Street == "Main Street" && a.IsDefault);
            Assert.Contains(result.Addresses, a => a.Street == "Secondary Street" && !a.IsDefault);
        }

        [Fact]
        public async Task GetDetailAsync_WithUserHavingInactiveAddresses_ExcludesInactiveAddresses()
        {
            // Arrange
            var user = new User
            {
                Username = "user_with_mixed_addresses",
                Email = "user_with_mixed@example.com",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            var addresses = new List<Address>
            {
                new Address
                {
                    UserId = user.Id,
                    Street = "Active Street",
                    HouseNumber = "100",
                    City = "Prague",
                    PostCode = 11000,
                    State = "Czech Republic",
                    IsActive = true,
                    Created = DateTime.UtcNow
                },
                new Address
                {
                    UserId = user.Id,
                    Street = "Inactive Street",
                    HouseNumber = "200",
                    City = "Brno",
                    PostCode = 60200,
                    State = "Czech Republic",
                    IsActive = false,
                    Created = DateTime.UtcNow
                },
                new Address
                {
                    UserId = user.Id,
                    Street = "Another Active Street",
                    HouseNumber = "300",
                    City = "Plzen",
                    PostCode = 30100,
                    State = "Czech Republic",
                    IsActive = true,
                    Created = DateTime.UtcNow
                }
            };
            _dbContext.Addresses.AddRange(addresses);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _userService.GetDetailAsync(user.Id, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Addresses.Count);
            Assert.All(result.Addresses, a => Assert.True(a.IsActive));
            Assert.DoesNotContain(result.Addresses, a => a.Street == "Inactive Street");
        }

        [Fact]
        public async Task GetDetailAsync_WithUserHavingNoAddresses_ReturnsEmptyAddressList()
        {
            // Arrange
            var user = new User
            {
                Username = "user_no_addresses",
                Email = "user_no_addresses@example.com",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _userService.GetDetailAsync(user.Id, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result.Addresses);
        }

        [Fact]
        public async Task GetDetailAsync_WithUserHavingOnlyInactiveAddresses_ReturnsEmptyAddressList()
        {
            // Arrange
            var user = new User
            {
                Username = "user_only_inactive_addresses",
                Email = "user_only_inactive@example.com",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            var inactiveAddresses = new List<Address>
            {
                new Address
                {
                    UserId = user.Id,
                    Street = "Deleted Address 1",
                    HouseNumber = "100",
                    City = "Prague",
                    PostCode = 11000,
                    State = "Czech Republic",
                    IsActive = false,
                    Created = DateTime.UtcNow
                },
                new Address
                {
                    UserId = user.Id,
                    Street = "Deleted Address 2",
                    HouseNumber = "200",
                    City = "Brno",
                    PostCode = 60200,
                    State = "Czech Republic",
                    IsActive = false,
                    Created = DateTime.UtcNow
                }
            };
            _dbContext.Addresses.AddRange(inactiveAddresses);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _userService.GetDetailAsync(user.Id, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result.Addresses);
        }

        [Fact]
        public async Task GetDetailAsync_ReturnsAddressMetadata_IncludingIsDefault()
        {
            // Arrange
            var user = new User
            {
                Username = "user_address_metadata",
                Email = "user_metadata@example.com",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            var defaultAddress = new Address
            {
                UserId = user.Id,
                Street = "Default Address Street",
                HouseNumber = "100",
                City = "Prague",
                PostCode = 11000,
                State = "Czech Republic",
                IsDefault = true,
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Addresses.Add(defaultAddress);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _userService.GetDetailAsync(user.Id, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result.Addresses);
            var address = result.Addresses.First();
            Assert.True(address.IsDefault);
            Assert.Equal("Default Address Street", address.Street);
            Assert.Equal("100", address.HouseNumber);
            Assert.Equal(11000, address.PostCode);
            Assert.Equal("Prague", address.City);
            Assert.Equal("Czech Republic", address.State);
        }

        [Fact]
        public async Task CompleteLifecycle_WithAddresses_ReturnsAddressesOnDetail()
        {
            // Arrange - Create user
            var createDto = new UserCreateDto
            {
                Username = "user_with_lifecycle_addresses",
                Email = "lifecycle_addresses@example.com",
                FirstName = "Address",
                LastName = "Lifecycle"
            };

            // Act - Create
            var userId = await _userService.CreateAsync(createDto, CancellationToken.None);
            Assert.True(userId > 0);

            // Act - Add addresses
            var address1 = new Address
            {
                UserId = userId,
                Street = "Lifecycle Street 1",
                HouseNumber = "100",
                City = "Prague",
                PostCode = 11000,
                State = "Czech Republic",
                IsDefault = true,
                IsActive = true,
                Created = DateTime.UtcNow
            };
            var address2 = new Address
            {
                UserId = userId,
                Street = "Lifecycle Street 2",
                HouseNumber = "200",
                City = "Brno",
                PostCode = 60200,
                State = "Czech Republic",
                IsDefault = false,
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Addresses.AddRange(address1, address2);
            await _dbContext.SaveChangesAsync();

            // Act - Get detail
            var result = await _userService.GetDetailAsync(userId, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Addresses.Count);
            Assert.Equal("user_with_lifecycle_addresses", result.Username);
            Assert.Contains(result.Addresses, a => a.Street == "Lifecycle Street 1" && a.IsDefault);
            Assert.Contains(result.Addresses, a => a.Street == "Lifecycle Street 2" && !a.IsDefault);
        }

        #endregion
    }
}
