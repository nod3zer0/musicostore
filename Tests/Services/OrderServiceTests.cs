using BusinessLayer.DTOs.Order;
using BusinessLayer.Services.Order;
using DataAccessLayer.Data;
using DataAccessLayer.Enums;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace Tests.Services
{
    public class OrderServiceTests : IDisposable
    {
        private MusicoStoreDBContext _dbContext;
        private OrderService _orderService;
        private Mock<ILogger<OrderService>> _mockLogger;

        public OrderServiceTests()
        {
            var options = new DbContextOptionsBuilder<MusicoStoreDBContext>()
                .UseInMemoryDatabase(databaseName: $"TestDb_{Guid.NewGuid()}")
                .ConfigureWarnings(x => x.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            _dbContext = new MusicoStoreDBContext(options);
            _mockLogger = new Mock<ILogger<OrderService>>();
            _orderService = new OrderService(_dbContext, _mockLogger.Object);
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }

        #region Helper Methods

        private async Task<User> CreateTestUser(string username = "testuser")
        {
            var user = new User
            {
                Username = username,
                Email = $"{username}@example.com",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();
            return user;
        }

        private async Task<Product> CreateTestProduct(string name = "TestProduct", decimal price = 100, int stock = 10)
        {
            var product = new Product
            {
                Name = name,
                Price = price,
                Stock = stock,
                ImageUrl = "test.jpg",
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Products.Add(product);
            await _dbContext.SaveChangesAsync();
            return product;
        }

        private async Task<Address> CreateTestAddress(int userId)
        {
            var address = new Address
            {
                Street = "Test St",
                HouseNumber = "123",
                City = "TestCity",
                PostCode = 12345,
                State = "TestState",
                UserId = userId,
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.Addresses.Add(address);
            await _dbContext.SaveChangesAsync();
            return address;
        }

        #endregion

        #region GetAllAsync Tests

        [Fact]
        public async Task GetAllAsync_FiltersOrdersCorrectly()
        {
            // Arrange
            var user1 = await CreateTestUser("user1");
            var user2 = await CreateTestUser("user2");
            var now = DateTime.UtcNow;

            var orders = new List<Order>
            {
                new Order { UserId = user1.Id, TotalAmount = 50, Status = OrderStatus.Pending, IsActive = true, OrderDate = now.AddDays(-5), Created = DateTime.UtcNow },
                new Order { UserId = user1.Id, TotalAmount = 150, Status = OrderStatus.Processing, IsActive = true, OrderDate = now.AddDays(-2), Created = DateTime.UtcNow },
                new Order { UserId = user2.Id, TotalAmount = 250, Status = OrderStatus.Shipped, IsActive = true, OrderDate = now, Created = DateTime.UtcNow },
                new Order { UserId = user1.Id, TotalAmount = 300, Status = OrderStatus.Cancelled, IsActive = false, OrderDate = DateTime.UtcNow, Created = DateTime.UtcNow }
            };
            _dbContext.Orders.AddRange(orders);
            await _dbContext.SaveChangesAsync();

            // Act & Assert - No filter returns all active
            var allActive = await _orderService.GetAllAsync(new OrderFilterDTO(), CancellationToken.None);
            Assert.Equal(3, allActive.Count);

            // User filter
            var user1Orders = await _orderService.GetAllAsync(new OrderFilterDTO { UserId = user1.Id }, CancellationToken.None);
            Assert.Equal(2, user1Orders.Count);
            Assert.All(user1Orders, o => Assert.Equal(user1.Id, o.UserId));

            // Status filter
            var pendingOrders = await _orderService.GetAllAsync(new OrderFilterDTO { Status = OrderStatus.Pending }, CancellationToken.None);
            Assert.Single(pendingOrders);
            Assert.Equal(OrderStatus.Pending, pendingOrders[0].Status);

            // Date range filter
            var dateFiltered = await _orderService.GetAllAsync(new OrderFilterDTO { FromDate = now.AddDays(-3), ToDate = now.AddDays(1) }, CancellationToken.None);
            Assert.Equal(2, dateFiltered.Count);

            // Amount range filter
            var amountFiltered = await _orderService.GetAllAsync(new OrderFilterDTO { MinAmount = 100, MaxAmount = 200 }, CancellationToken.None);
            Assert.Single(amountFiltered);
            Assert.Equal(150, amountFiltered[0].TotalAmount);
        }

        #endregion

        #region GetDetailAsync Tests

        [Fact]
        public async Task GetDetailAsync_ReturnsOrderDetailOrNull()
        {
            // Arrange
            var user = await CreateTestUser();
            var product = await CreateTestProduct();
            var activeOrder = new Order
            {
                UserId = user.Id,
                TotalAmount = 100,
                Status = OrderStatus.Pending,
                IsActive = true,
                OrderDate = DateTime.UtcNow,
                Created = DateTime.UtcNow
            };
            var inactiveOrder = new Order
            {
                UserId = user.Id,
                TotalAmount = 100,
                Status = OrderStatus.Cancelled,
                IsActive = false,
                OrderDate = DateTime.UtcNow,
                Created = DateTime.UtcNow
            };
            _dbContext.Orders.AddRange(activeOrder, inactiveOrder);
            await _dbContext.SaveChangesAsync();

            var orderItem = new OrderItem
            {
                OrderId = activeOrder.Id,
                ProductId = product.Id,
                Quantity = 1,
                PriceAtPurchase = 100,
                IsActive = true,
                Created = DateTime.UtcNow
            };
            _dbContext.OrderItems.Add(orderItem);
            await _dbContext.SaveChangesAsync();

            // Act & Assert - Valid order returns detail
            var validResult = await _orderService.GetDetailAsync(activeOrder.Id, CancellationToken.None);
            Assert.NotNull(validResult);
            Assert.Equal(activeOrder.Id, validResult.Id);
            Assert.Single(validResult.OrderItems);
            Assert.Equal(product.Id, validResult.OrderItems[0].ProductId);

            // Invalid ID returns null
            var invalidResult = await _orderService.GetDetailAsync(999, CancellationToken.None);
            Assert.Null(invalidResult);

            // Inactive order returns null
            var inactiveResult = await _orderService.GetDetailAsync(inactiveOrder.Id, CancellationToken.None);
            Assert.Null(inactiveResult);
        }

        #endregion

        #region CreateAsync Tests

        [Fact]
        public async Task CreateAsync_WithValidData_CreatesOrder()
        {
            // Arrange
            var user = await CreateTestUser();
            var product = await CreateTestProduct(price: 100, stock: 10);

            var dto = new OrderCreateDTO
            {
                UserId = user.Id,
                Items = new List<OrderItemCreateDTO>
                {
                    new OrderItemCreateDTO { ProductId = product.Id, Quantity = 2 }
                }
            };

            // Act
            var orderId = await _orderService.CreateAsync(dto, CancellationToken.None);

            // Assert
            Assert.True(orderId > 0);
            var order = await _dbContext.Orders.Include(o => o.OrderItems).FirstAsync(o => o.Id == orderId);
            Assert.NotNull(order);
            Assert.Equal(200, order.TotalAmount); // 2 * 100
            Assert.Equal(OrderStatus.Pending, order.Status);
            Assert.Single(order.OrderItems);

            // Verify stock was reduced
            var updatedProduct = await _dbContext.Products.FindAsync(product.Id);
            Assert.Equal(8, updatedProduct!.Stock); // 10 - 2
        }

        [Fact]
        public async Task CreateAsync_WithDefaultAddress_UsesDefaultAddress()
        {
            // Arrange
            var user = await CreateTestUser();
            var address = await CreateTestAddress(user.Id);
            address.IsDefault = true;
            await _dbContext.SaveChangesAsync();

            var product = await CreateTestProduct();

            var dto = new OrderCreateDTO
            {
                UserId = user.Id,
                Items = new List<OrderItemCreateDTO>
                {
                    new OrderItemCreateDTO { ProductId = product.Id, Quantity = 1 }
                }
            };

            // Act
            var orderId = await _orderService.CreateAsync(dto, CancellationToken.None);

            // Assert
            var order = await _dbContext.Orders.FindAsync(orderId);
            Assert.NotNull(order);
            Assert.Equal(address.Id, order.AddressId);
        }

        [Fact]
        public async Task CreateAsync_ValidatesInputAndCalculatesTotal()
        {
            // Arrange
            var user = await CreateTestUser();
            var product = await CreateTestProduct(stock: 5);
            var product2 = await CreateTestProduct("Product2", price: 50, stock: 20);

            // Act & Assert - Invalid user ID throws
            var invalidUserDto = new OrderCreateDTO
            {
                UserId = 999,
                Items = new List<OrderItemCreateDTO> { new OrderItemCreateDTO { ProductId = product.Id, Quantity = 1 } }
            };
            await Assert.ThrowsAsync<InvalidOperationException>(async () => await _orderService.CreateAsync(invalidUserDto, CancellationToken.None));

            // Invalid product ID throws
            var invalidProductDto = new OrderCreateDTO
            {
                UserId = user.Id,
                Items = new List<OrderItemCreateDTO> { new OrderItemCreateDTO { ProductId = 999, Quantity = 1 } }
            };
            await Assert.ThrowsAsync<InvalidOperationException>(async () => await _orderService.CreateAsync(invalidProductDto, CancellationToken.None));

            // Insufficient stock throws
            var insufficientStockDto = new OrderCreateDTO
            {
                UserId = user.Id,
                Items = new List<OrderItemCreateDTO> { new OrderItemCreateDTO { ProductId = product.Id, Quantity = 10 } }
            };
            await Assert.ThrowsAsync<InvalidOperationException>(async () => await _orderService.CreateAsync(insufficientStockDto, CancellationToken.None));

            // Invalid address ID throws
            var invalidAddressDto = new OrderCreateDTO
            {
                UserId = user.Id,
                AddressId = 999,
                Items = new List<OrderItemCreateDTO> { new OrderItemCreateDTO { ProductId = product.Id, Quantity = 1 } }
            };
            await Assert.ThrowsAsync<InvalidOperationException>(async () => await _orderService.CreateAsync(invalidAddressDto, CancellationToken.None));

            // Valid multiple items calculates correct total
            var validDto = new OrderCreateDTO
            {
                UserId = user.Id,
                Items = new List<OrderItemCreateDTO>
                {
                    new OrderItemCreateDTO { ProductId = product.Id, Quantity = 2 },
                    new OrderItemCreateDTO { ProductId = product2.Id, Quantity = 3 }
                }
            };
            var orderId = await _orderService.CreateAsync(validDto, CancellationToken.None);
            var order = await _dbContext.Orders.FindAsync(orderId);
            Assert.NotNull(order);
            Assert.Equal(350, order.TotalAmount); // (2*100) + (3*50)
        }

        #endregion

        #region UpdateStatusAsync Tests

        [Fact]
        public async Task UpdateStatusAsync_ValidatesTransitionsAndUpdatesStatus()
        {
            // Arrange
            var user = await CreateTestUser();
            var pendingOrder = new Order { UserId = user.Id, TotalAmount = 100, Status = OrderStatus.Pending, IsActive = true, OrderDate = DateTime.UtcNow, Created = DateTime.UtcNow };
            var deliveredOrder = new Order { UserId = user.Id, TotalAmount = 100, Status = OrderStatus.Delivered, IsActive = true, OrderDate = DateTime.UtcNow, Created = DateTime.UtcNow };
            _dbContext.Orders.AddRange(pendingOrder, deliveredOrder);
            await _dbContext.SaveChangesAsync();

            // Act & Assert - Valid transition updates status
            var result = await _orderService.UpdateStatusAsync(pendingOrder.Id, new OrderUpdateDTO { Status = OrderStatus.Processing }, CancellationToken.None);
            Assert.True(result);
            var updated = await _dbContext.Orders.FindAsync(pendingOrder.Id);
            Assert.Equal(OrderStatus.Processing, updated!.Status);
            Assert.NotNull(updated.Updated);

            // Invalid transition throws
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _orderService.UpdateStatusAsync(pendingOrder.Id, new OrderUpdateDTO { Status = OrderStatus.Delivered }, CancellationToken.None));

            // Delivered order cannot be updated
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _orderService.UpdateStatusAsync(deliveredOrder.Id, new OrderUpdateDTO { Status = OrderStatus.Processing }, CancellationToken.None));

            // Invalid ID returns false
            var invalidResult = await _orderService.UpdateStatusAsync(999, new OrderUpdateDTO { Status = OrderStatus.Processing }, CancellationToken.None);
            Assert.False(invalidResult);
        }

        #endregion

        #region CancelOrderAsync Tests

        [Fact]
        public async Task CancelOrderAsync_CancelsAndRestoresStock()
        {
            // Arrange
            var user = await CreateTestUser();
            var product1 = await CreateTestProduct("Product1", stock: 10);
            var product2 = await CreateTestProduct("Product2", stock: 20);

            var order = new Order
            {
                UserId = user.Id,
                TotalAmount = 300,
                Status = OrderStatus.Pending,
                IsActive = true,
                OrderDate = DateTime.UtcNow,
                Created = DateTime.UtcNow
            };
            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync();

            var orderItems = new List<OrderItem>
            {
                new OrderItem { OrderId = order.Id, ProductId = product1.Id, Quantity = 2, PriceAtPurchase = 100, IsActive = true, Created = DateTime.UtcNow },
                new OrderItem { OrderId = order.Id, ProductId = product2.Id, Quantity = 3, PriceAtPurchase = 50, IsActive = true, Created = DateTime.UtcNow }
            };
            _dbContext.OrderItems.AddRange(orderItems);

            // Reduce stock as if order was created
            product1.Stock -= 2;
            product2.Stock -= 3;
            await _dbContext.SaveChangesAsync();

            // Act & Assert - Valid cancel restores all stock
            var result = await _orderService.CancelOrderAsync(order.Id, CancellationToken.None);
            Assert.True(result);
            var cancelled = await _dbContext.Orders.FindAsync(order.Id);
            Assert.Equal(OrderStatus.Cancelled, cancelled!.Status);
            Assert.False(cancelled.IsActive);

            var updatedProduct1 = await _dbContext.Products.FindAsync(product1.Id);
            var updatedProduct2 = await _dbContext.Products.FindAsync(product2.Id);
            Assert.Equal(10, updatedProduct1!.Stock);
            Assert.Equal(20, updatedProduct2!.Stock);

            // Invalid ID returns false
            var invalidResult = await _orderService.CancelOrderAsync(999, CancellationToken.None);
            Assert.False(invalidResult);
        }

        #endregion

        #region GetUserOrdersAsync Tests

        [Fact]
        public async Task GetUserOrdersAsync_ReturnsUserOrdersOrEmpty()
        {
            // Arrange
            var user1 = await CreateTestUser("user1");
            var user2 = await CreateTestUser("user2");

            var orders = new List<Order>
            {
                new Order { UserId = user1.Id, TotalAmount = 100, Status = OrderStatus.Pending, IsActive = true, OrderDate = DateTime.UtcNow, Created = DateTime.UtcNow },
                new Order { UserId = user1.Id, TotalAmount = 200, Status = OrderStatus.Processing, IsActive = true, OrderDate = DateTime.UtcNow, Created = DateTime.UtcNow },
                new Order { UserId = user2.Id, TotalAmount = 300, Status = OrderStatus.Shipped, IsActive = true, OrderDate = DateTime.UtcNow, Created = DateTime.UtcNow }
            };
            _dbContext.Orders.AddRange(orders);
            await _dbContext.SaveChangesAsync();

            // Act & Assert - Returns user's orders
            var result = await _orderService.GetUserOrdersAsync(user1.Id, CancellationToken.None);
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.All(result, o => Assert.Equal(user1.Id, o.UserId));

            // No orders returns empty list
            var noOrdersResult = await _orderService.GetUserOrdersAsync(999, CancellationToken.None);
            Assert.NotNull(noOrdersResult);
            Assert.Empty(noOrdersResult);
        }

        #endregion

        #region GetUserTotalSpentAsync Tests

        [Fact]
        public async Task GetUserTotalSpentAsync_CalculatesTotalOrReturnsZero()
        {
            // Arrange
            var user = await CreateTestUser();
            var orders = new List<Order>
            {
                new Order { UserId = user.Id, TotalAmount = 100, Status = OrderStatus.Delivered, IsActive = true, OrderDate = DateTime.UtcNow, Created = DateTime.UtcNow },
                new Order { UserId = user.Id, TotalAmount = 200, Status = OrderStatus.Delivered, IsActive = true, OrderDate = DateTime.UtcNow, Created = DateTime.UtcNow },
                new Order { UserId = user.Id, TotalAmount = 150, Status = OrderStatus.Shipped, IsActive = true, OrderDate = DateTime.UtcNow, Created = DateTime.UtcNow }
            };
            _dbContext.Orders.AddRange(orders);
            await _dbContext.SaveChangesAsync();

            // Act & Assert - With orders returns correct total
            var result = await _orderService.GetUserTotalSpentAsync(user.Id, CancellationToken.None);
            Assert.Equal(450, result);

            // No orders returns zero
            var zeroResult = await _orderService.GetUserTotalSpentAsync(999, CancellationToken.None);
            Assert.Equal(0, zeroResult);
        }

        #endregion

        #region UpdateOrderAddressAsync Tests

        [Fact]
        public async Task UpdateOrderAddressAsync_ValidatesStatusAndUpdatesAddress()
        {
            // Arrange
            var user = await CreateTestUser();
            var address1 = await CreateTestAddress(user.Id);
            var address2 = await CreateTestAddress(user.Id);

            var pendingOrder = new Order { UserId = user.Id, AddressId = address1.Id, TotalAmount = 100, Status = OrderStatus.Pending, IsActive = true, OrderDate = DateTime.UtcNow, Created = DateTime.UtcNow };
            var shippedOrder = new Order { UserId = user.Id, AddressId = address1.Id, TotalAmount = 100, Status = OrderStatus.Shipped, IsActive = true, OrderDate = DateTime.UtcNow, Created = DateTime.UtcNow };
            _dbContext.Orders.AddRange(pendingOrder, shippedOrder);
            await _dbContext.SaveChangesAsync();

            // Act & Assert - Pending order can be updated
            var result = await _orderService.UpdateOrderAddressAsync(pendingOrder.Id, address2.Id, CancellationToken.None);
            Assert.True(result);
            var updated = await _dbContext.Orders.FindAsync(pendingOrder.Id);
            Assert.Equal(address2.Id, updated!.AddressId);
            Assert.NotNull(updated.Updated);

            // Shipped order cannot be updated
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _orderService.UpdateOrderAddressAsync(shippedOrder.Id, address2.Id, CancellationToken.None));

            // Invalid address throws
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _orderService.UpdateOrderAddressAsync(pendingOrder.Id, 999, CancellationToken.None));

            // Invalid order ID returns false
            var invalidResult = await _orderService.UpdateOrderAddressAsync(999, address2.Id, CancellationToken.None);
            Assert.False(invalidResult);
        }

        #endregion
    }
}
