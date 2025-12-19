using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Moq;
using SEP490_G161_Fall2025_HRMS.Interfaces.IServices;
using SEP490_G161_Fall2025_HRMS.Models;
using SEP490_G161_Fall2025_HRMS.Services;
using Xunit;

namespace SEP490_G161_Fall2025_HRMS.Tests.Services;

public class AuditLogServiceTests
{
    private static HrmContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<HrmContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        // Note: We need a mock ICurrentUserService for the HrmContext itself if it uses it
        var mockCurrentUserService = new Mock<ICurrentUserService>();
        return new HrmContext(options, mockCurrentUserService.Object);
    }

    [Fact]
    public async Task LogAsync_SavesCorrectData()
    {
        // Arrange
        var dbName = Guid.NewGuid().ToString();
        var context = CreateContext(dbName);
        
        var mockCurrentUserService = new Mock<ICurrentUserService>();
        mockCurrentUserService.Setup(s => s.UserId).Returns("123");
        mockCurrentUserService.Setup(s => s.IpAddress).Returns("127.0.0.1");
        mockCurrentUserService.Setup(s => s.UserAgent).Returns("TestAgent");

        var service = new AuditLogService(context, mockCurrentUserService.Object);
        var newData = new { Name = "New Name" };

        // Act
        await service.LogAsync("UPDATE", "Employees", "E001", newData, "Old Name");

        // Assert
        var log = await context.AuditLogs.FirstOrDefaultAsync();
        Assert.NotNull(log);
        Assert.Equal(123, log.UserId);
        Assert.Equal("UPDATE", log.Action);
        Assert.Equal("Employees", log.TableName);
        Assert.Equal("E001", log.EntityId);
        Assert.Equal("127.0.0.1", log.IpAddress);
        Assert.Equal("TestAgent", log.UserAgent);
        Assert.Equal(JsonSerializer.Serialize(newData), log.NewValues);
        Assert.Equal("Old Name", log.OldValues);
    }

    [Fact]
    public async Task LogAsync_UsesSpecificUserId_WhenProvided()
    {
        // Arrange
        var dbName = Guid.NewGuid().ToString();
        var context = CreateContext(dbName);
        
        var mockCurrentUserService = new Mock<ICurrentUserService>();
        mockCurrentUserService.Setup(s => s.UserId).Returns("123"); // Should be ignored

        var service = new AuditLogService(context, mockCurrentUserService.Object);

        // Act
        await service.LogAsync("LOGIN", specificUserId: 999);

        // Assert
        var log = await context.AuditLogs.FirstOrDefaultAsync();
        Assert.NotNull(log);
        Assert.Equal(999, log.UserId);
    }
}

