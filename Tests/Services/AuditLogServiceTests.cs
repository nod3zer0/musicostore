using BusinessLayer.DTOs.AuditLog;
using BusinessLayer.QueryObjects.AuditLog;
using BusinessLayer.Services.AuditLog;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace Tests.Services;

/// <summary>
/// Tests for AuditLogService covering logging, filtering, and overview functionality
/// </summary>
public class AuditLogServiceTests : IDisposable
{
    private readonly MusicoStoreDBContext _context;
    private readonly Mock<ILogger<AuditLogService>> _loggerMock;
    private readonly AuditLogService _auditLogService;

    public AuditLogServiceTests()
    {
        var options = new DbContextOptionsBuilder<MusicoStoreDBContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new MusicoStoreDBContext(options);
        _loggerMock = new Mock<ILogger<AuditLogService>>();
        _auditLogService = new AuditLogService(_context, _loggerMock.Object);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [Fact]
    public async Task LogAsync_WithValidDTO_CreatesAuditLog()
    {
        // Arrange
        var dto = new AuditLogCreateDTO
        {
            EntityId = 1,
            EditedBy = "test-user",
            EntityJson = "{\"name\":\"Test Product\"}"
        };

        // Act
        await _auditLogService.LogAsync(dto, CancellationToken.None);

        // Assert
        var logs = await _context.AuditLogs.ToListAsync();
        Assert.Single(logs);
        Assert.Equal(1, logs[0].EntityId);
        Assert.Equal("test-user", logs[0].EditedBy);
        Assert.Equal("{\"name\":\"Test Product\"}", logs[0].EntityJson);
    }

    [Fact]
    public async Task LogAsync_SetsEditedAtTimestamp()
    {
        // Arrange
        var beforeTime = DateTime.UtcNow.AddSeconds(-1);
        var dto = new AuditLogCreateDTO
        {
            EntityId = 1,
            EditedBy = "test-user",
            EntityJson = "{}"
        };

        // Act
        await _auditLogService.LogAsync(dto, CancellationToken.None);

        // Assert
        var log = await _context.AuditLogs.FirstAsync();
        Assert.True(log.EditedAt >= beforeTime);
        Assert.True(log.EditedAt <= DateTime.UtcNow.AddSeconds(1));
    }

    [Fact]
    public async Task GetFilteredAsync_WithEntityIdFilter_ReturnsMatchingLogs()
    {
        // Arrange
        await SeedAuditLogs();
        var filter = new AuditLogFilterDTO { EntityId = 1 };

        // Act
        var result = await _auditLogService.GetFilteredAsync(filter, CancellationToken.None);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, log => Assert.Equal(1, log.EntityId));
    }

    [Fact]
    public async Task GetFilteredAsync_WithEditedByFilter_ReturnsMatchingLogs()
    {
        // Arrange
        await SeedAuditLogs();
        var filter = new AuditLogFilterDTO { EditedBy = "user-1" };

        // Act
        var result = await _auditLogService.GetFilteredAsync(filter, CancellationToken.None);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, log => Assert.Equal("user-1", log.EditedBy));
    }

    [Fact]
    public async Task GetFilteredAsync_WithDateRangeFilter_ReturnsLogsInRange()
    {
        // Arrange
        await SeedAuditLogs();
        var fromDate = DateTime.UtcNow.AddDays(-2);
        var toDate = DateTime.UtcNow.AddDays(-1);
        var filter = new AuditLogFilterDTO 
        { 
            EditedFrom = fromDate,
            EditedTo = toDate 
        };

        // Act
        var result = await _auditLogService.GetFilteredAsync(filter, CancellationToken.None);

        // Assert
        Assert.All(result, log => 
        {
            Assert.True(log.EditedAt >= fromDate);
            Assert.True(log.EditedAt <= toDate);
        });
    }

    [Fact]
    public async Task GetFilteredAsync_ReturnsLogsOrderedByEditedAtDescending()
    {
        // Arrange
        await SeedAuditLogs();
        var filter = new AuditLogFilterDTO();

        // Act
        var result = await _auditLogService.GetFilteredAsync(filter, CancellationToken.None);

        // Assert
        Assert.True(result.Count > 1);
        for (int i = 0; i < result.Count - 1; i++)
        {
            Assert.True(result[i].EditedAt >= result[i + 1].EditedAt);
        }
    }

    [Fact]
    public async Task GetOverviewAsync_WithExistingLogs_ReturnsOverview()
    {
        // Arrange
        await SeedAuditLogs();
        var entityId = 1;

        // Act
        var result = await _auditLogService.GetOverviewAsync(entityId, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(entityId, result.EntityId);
        Assert.Equal(2, result.ChangeCount);
        Assert.NotEmpty(result.LastEditedBy);
        Assert.NotEmpty(result.LastEntityJson);
    }

    [Fact]
    public async Task GetOverviewAsync_WithNoLogs_ReturnsNull()
    {
        // Arrange
        var entityId = 999;

        // Act
        var result = await _auditLogService.GetOverviewAsync(entityId, CancellationToken.None);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetOverviewAsync_ReturnsLatestEditInformation()
    {
        // Arrange
        var entityId = 1;
        var oldLog = new AuditLog
        {
            EntityId = entityId,
            EditedBy = "old-user",
            EditedAt = DateTime.UtcNow.AddDays(-2),
            EntityJson = "{\"old\":\"data\"}"
        };
        var newLog = new AuditLog
        {
            EntityId = entityId,
            EditedBy = "new-user",
            EditedAt = DateTime.UtcNow,
            EntityJson = "{\"new\":\"data\"}"
        };
        _context.AuditLogs.AddRange(oldLog, newLog);
        await _context.SaveChangesAsync();

        // Act
        var result = await _auditLogService.GetOverviewAsync(entityId, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("new-user", result.LastEditedBy);
        Assert.Equal("{\"new\":\"data\"}", result.LastEntityJson);
        Assert.True(result.LastEditedAt >= DateTime.UtcNow.AddSeconds(-5));
    }

    [Fact]
    public async Task LogAsync_MultipleLogs_AllPersisted()
    {
        // Arrange
        var dto1 = new AuditLogCreateDTO { EntityId = 1, EditedBy = "user-1", EntityJson = "{}" };
        var dto2 = new AuditLogCreateDTO { EntityId = 2, EditedBy = "user-2", EntityJson = "{}" };
        var dto3 = new AuditLogCreateDTO { EntityId = 1, EditedBy = "user-1", EntityJson = "{}" };

        // Act
        await _auditLogService.LogAsync(dto1, CancellationToken.None);
        await _auditLogService.LogAsync(dto2, CancellationToken.None);
        await _auditLogService.LogAsync(dto3, CancellationToken.None);

        // Assert
        var logs = await _context.AuditLogs.ToListAsync();
        Assert.Equal(3, logs.Count);
    }

    [Fact]
    public async Task GetFilteredAsync_WithMultipleFilters_ReturnsCorrectLogs()
    {
        // Arrange
        await SeedAuditLogs();
        var filter = new AuditLogFilterDTO 
        { 
            EntityId = 1,
            EditedBy = "user-1"
        };

        // Act
        var result = await _auditLogService.GetFilteredAsync(filter, CancellationToken.None);

        // Assert
        Assert.All(result, log => 
        {
            Assert.Equal(1, log.EntityId);
            Assert.Equal("user-1", log.EditedBy);
        });
    }

    [Fact]
    public async Task GetOverviewAsync_CalculatesCorrectEditCount()
    {
        // Arrange
        var entityId = 1;
        for (int i = 0; i < 5; i++)
        {
            _context.AuditLogs.Add(new AuditLog
            {
                EntityId = entityId,
                EditedBy = $"user-{i}",
                EditedAt = DateTime.UtcNow.AddHours(-i),
                EntityJson = "{}"
            });
        }
        await _context.SaveChangesAsync();

        // Act
        var result = await _auditLogService.GetOverviewAsync(entityId, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(5, result.ChangeCount);
    }

    /// <summary>
    /// Helper method to seed test audit logs
    /// </summary>
    private async Task SeedAuditLogs()
    {
        var logs = new[]
        {
            new AuditLog
            {
                EntityId = 1,
                EditedBy = "user-1",
                EditedAt = DateTime.UtcNow.AddDays(-3),
                EntityJson = "{\"version\":1}"
            },
            new AuditLog
            {
                EntityId = 1,
                EditedBy = "user-1",
                EditedAt = DateTime.UtcNow.AddDays(-1),
                EntityJson = "{\"version\":2}"
            },
            new AuditLog
            {
                EntityId = 2,
                EditedBy = "user-2",
                EditedAt = DateTime.UtcNow.AddDays(-2),
                EntityJson = "{\"version\":1}"
            },
            new AuditLog
            {
                EntityId = 3,
                EditedBy = "user-2",
                EditedAt = DateTime.UtcNow,
                EntityJson = "{\"version\":1}"
            }
        };

        _context.AuditLogs.AddRange(logs);
        await _context.SaveChangesAsync();
    }
}
