using BusinessLayer.DTOs.Address;
using BusinessLayer.Services.Address;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace Tests.Services
{
    public class AddressServiceTests : IDisposable
    {
        private MusicoStoreDBContext _dbContext;
        private AddressService _addressService;
        private Mock<ILogger<AddressService>> _mockLogger;

        public AddressServiceTests()
        {
            var options = new DbContextOptionsBuilder<MusicoStoreDBContext>()
                .UseInMemoryDatabase(databaseName: $"TestDb_{Guid.NewGuid()}")
                .ConfigureWarnings(x => x.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            _dbContext = new MusicoStoreDBContext(options);
            _mockLogger = new Mock<ILogger<AddressService>>();
            _addressService = new AddressService(_dbContext, _mockLogger.Object);
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }

        #region GetAllAsync Tests

        [Fact]
        public async Task GetAllAsync_FiltersInactiveAddresses()
        {
            // Arrange
            var addresses = new List<Address>
            {
                new Address { Street = "Main St", HouseNumber = "123", City = "TestCity", PostCode = 12345, State = "TestState", IsActive = true, Created = DateTime.UtcNow },
                new Address { Street = "Old St", HouseNumber = "789", City = "OldCity", PostCode = 99999, State = "OldState", IsActive = false, Created = DateTime.UtcNow }
            };
            _dbContext.Addresses.AddRange(addresses);
            await _dbContext.SaveChangesAsync();

            // Act - without inactive
            var activeOnly = await _addressService.GetAllAsync(false, CancellationToken.None);
            // Act - with inactive
            var all = await _addressService.GetAllAsync(true, CancellationToken.None);

            // Assert
            Assert.Single(activeOnly);
            Assert.True(activeOnly[0].IsActive);
            Assert.Equal(2, all.Count);
        }

        #endregion

        #region GetAsync Tests

        [Fact]
        public async Task GetAsync_ReturnsAddressOrNull()
        {
            // Arrange
            var address = new Address
            {
                Street = "Main St",
                HouseNumber = "123",
                City = "TestCity",
                PostCode = 12345,
                State = "TestState",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Addresses.Add(address);
            await _dbContext.SaveChangesAsync();

            // Act
            var found = await _addressService.GetAsync(address.Id, CancellationToken.None);
            var notFound = await _addressService.GetAsync(999, CancellationToken.None);

            // Assert
            Assert.NotNull(found);
            Assert.Equal("Main St", found.Street);
            Assert.Null(notFound);
        }

        #endregion

        #region CreateAsync Tests

        [Fact]
        public async Task CreateAsync_WithValidDto_CreatesAddress()
        {
            // Arrange
            var dto = new AddressCreateDTO
            {
                Street = "New St",
                HouseNumber = "100",
                City = "NewCity",
                PostCode = 11111,
                State = "NewState"
            };

            // Act
            var id = await _addressService.CreateAsync(dto, CancellationToken.None);

            // Assert
            Assert.True(id > 0);
            var address = await _dbContext.Addresses.FindAsync(id);
            Assert.NotNull(address);
            Assert.Equal("New St", address.Street);
            Assert.Equal("100", address.HouseNumber);
            Assert.Equal("NewCity", address.City);
            Assert.Equal(11111, address.PostCode);
            Assert.Equal("NewState", address.State);
            Assert.True(address.IsActive);
            Assert.False(address.IsDefault); // No user, so should not be default
        }

        [Fact]
        public async Task CreateAsync_WithUserId_ValidatesUserExists()
        {
            // Arrange
            var dto = new AddressCreateDTO
            {
                Street = "Test St",
                HouseNumber = "200",
                City = "TestCity",
                PostCode = 22222,
                State = "TestState",
                UserId = 999
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _addressService.CreateAsync(dto, CancellationToken.None));
        }

        [Fact]
        public async Task CreateAsync_FirstAddressForUser_AutomaticallySetAsDefault()
        {
            // Arrange
            var user = new User
            {
                Username = "testuser",
                Email = "test@example.com",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            var dto = new AddressCreateDTO
            {
                Street = "First St",
                HouseNumber = "1",
                City = "FirstCity",
                PostCode = 11111,
                State = "FirstState",
                UserId = user.Id,
                IsDefault = false // Explicitly set to false
            };

            // Act
            var id = await _addressService.CreateAsync(dto, CancellationToken.None);

            // Assert
            var address = await _dbContext.Addresses.FindAsync(id);
            Assert.NotNull(address);
            Assert.True(address.IsDefault); // Should be automatically set to true
            Assert.Equal("First St", address.Street);
            Assert.Equal("1", address.HouseNumber);
            Assert.Equal("FirstCity", address.City);
            Assert.Equal(11111, address.PostCode);
            Assert.Equal("FirstState", address.State);
            Assert.Equal(user.Id, address.UserId);
            Assert.True(address.IsActive);
        }

        [Fact]
        public async Task CreateAsync_WithIsDefaultTrue_UnsetsOtherDefaults()
        {
            // Arrange
            var user = new User
            {
                Username = "testuser",
                Email = "test@example.com",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            var firstAddress = new Address
            {
                Street = "First St",
                HouseNumber = "1",
                City = "FirstCity",
                PostCode = 11111,
                State = "FirstState",
                UserId = user.Id,
                IsDefault = true,
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Addresses.Add(firstAddress);
            await _dbContext.SaveChangesAsync();

            var dto = new AddressCreateDTO
            {
                Street = "Second St",
                HouseNumber = "2",
                City = "SecondCity",
                PostCode = 22222,
                State = "SecondState",
                UserId = user.Id,
                IsDefault = true
            };

            // Act
            var id = await _addressService.CreateAsync(dto, CancellationToken.None);

            // Assert
            var newAddress = await _dbContext.Addresses.FindAsync(id);
            var oldAddress = await _dbContext.Addresses.FindAsync(firstAddress.Id);

            Assert.NotNull(newAddress);
            Assert.True(newAddress.IsDefault);
            Assert.False(oldAddress!.IsDefault); // Old default should be unset
        }

        [Fact]
        public async Task CreateAsync_WithNullDto_ThrowsArgumentNullException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(
                async () => await _addressService.CreateAsync(null!, CancellationToken.None));
        }

        #endregion

        #region UpdateAsync Tests

        [Fact]
        public async Task UpdateAsync_WithValidDto_UpdatesAddress()
        {
            // Arrange
            var address = new Address
            {
                Street = "Old St",
                HouseNumber = "1",
                City = "OldCity",
                PostCode = 11111,
                State = "OldState",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Addresses.Add(address);
            await _dbContext.SaveChangesAsync();

            var dto = new AddressUpdateDTO
            {
                Street = "New St",
                HouseNumber = "2",
                City = "NewCity",
                PostCode = 22222,
                State = "NewState"
            };

            // Act
            var resultId = await _addressService.UpdateAsync(address.Id, dto, CancellationToken.None);

            // Assert
            Assert.Equal(address.Id, resultId);
            var updated = await _dbContext.Addresses.FindAsync(address.Id);
            Assert.NotNull(updated);
            Assert.Equal("New St", updated.Street);
            Assert.Equal("NewCity", updated.City);
            Assert.NotNull(updated.Updated);
        }

        [Fact]
        public async Task UpdateAsync_WithInvalidId_ThrowsInvalidOperationException()
        {
            // Arrange
            var dto = new AddressUpdateDTO
            {
                Street = "Test St",
                HouseNumber = "1",
                City = "TestCity",
                PostCode = 11111,
                State = "TestState"
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _addressService.UpdateAsync(999, dto, CancellationToken.None));
        }

        [Fact]
        public async Task UpdateAsync_WithNullDto_ThrowsArgumentNullException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(
                async () => await _addressService.UpdateAsync(1, null!, CancellationToken.None));
        }

        #endregion

        #region SoftDeleteAsync Tests

        [Fact]
        public async Task SoftDeleteAsync_DeactivatesAddress()
        {
            // Arrange
            var address = new Address
            {
                Street = "Test St",
                HouseNumber = "1",
                City = "TestCity",
                PostCode = 11111,
                State = "TestState",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Addresses.Add(address);
            await _dbContext.SaveChangesAsync();

            // Act
            var success = await _addressService.SoftDeleteAsync(address.Id, CancellationToken.None);
            var failure = await _addressService.SoftDeleteAsync(999, CancellationToken.None);

            // Assert
            Assert.True(success);
            Assert.False(failure);
            var deleted = await _dbContext.Addresses.FindAsync(address.Id);
            Assert.False(deleted!.IsActive);
        }

        #endregion

        #region GetUserAddressesAsync Tests

        [Fact]
        public async Task GetUserAddressesAsync_ReturnsUserAddresses()
        {
            // Arrange
            var user = new User
            {
                Username = "testuser",
                Email = "test@example.com",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            var addresses = new List<Address>
            {
                new Address { Street = "First St", HouseNumber = "1", City = "City1", PostCode = 11111, State = "State1", UserId = user.Id, IsActive = true, Created = DateTime.UtcNow },
                new Address { Street = "Second St", HouseNumber = "2", City = "City2", PostCode = 22222, State = "State2", UserId = user.Id, IsActive = true, Created = DateTime.UtcNow }
            };
            _dbContext.Addresses.AddRange(addresses);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _addressService.GetUserAddressesAsync(user.Id, CancellationToken.None);

            // Assert
            Assert.Equal(2, result.Count);
            Assert.All(result, a => Assert.Equal(user.Id, a.UserId));
        }

        #endregion

        #region SetDefaultAddressAsync Tests

        [Fact]
        public async Task SetDefaultAddressAsync_UnsetsOldDefault()
        {
            // Arrange
            var user = new User
            {
                Username = "testuser",
                Email = "test@example.com",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            var addresses = new List<Address>
            {
                new Address { Street = "First St", HouseNumber = "1", City = "City1", PostCode = 11111, State = "State1", UserId = user.Id, IsDefault = true, IsActive = true, Created = DateTime.UtcNow },
                new Address { Street = "Second St", HouseNumber = "2", City = "City2", PostCode = 22222, State = "State2", UserId = user.Id, IsDefault = false, IsActive = true, Created = DateTime.UtcNow }
            };
            _dbContext.Addresses.AddRange(addresses);
            await _dbContext.SaveChangesAsync();

            // Act
            await _addressService.SetDefaultAddressAsync(user.Id, addresses[1].Id, CancellationToken.None);

            // Assert
            var oldDefault = await _dbContext.Addresses.FindAsync(addresses[0].Id);
            var newDefault = await _dbContext.Addresses.FindAsync(addresses[1].Id);
            Assert.False(oldDefault!.IsDefault);
            Assert.True(newDefault!.IsDefault);
        }

        #endregion
    }
}
