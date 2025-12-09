using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Interfaces.IServices;
using SEP490_G161_Fall2025_HRMS.Models;
using SEP490_G161_Fall2025_HRMS.Repositories;
using Xunit;

namespace SEP490_G161_Fall2025_HRMS.Tests.Repositories;

public class UserRepositoryTests
{
    private static string HashPasswordSHA512(string password)
    {
        using var sha512 = SHA512.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hashBytes = sha512.ComputeHash(bytes);
        return Convert.ToBase64String(hashBytes);
    }

    private class FakeCurrentUserService : ICurrentUserService
    {
        public string? UserId => "test-user";
        public string? IpAddress => "127.0.0.1";
        public string? UserAgent => "unit-test";
    }

    private static HrmContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<HrmContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new HrmContext(options, new FakeCurrentUserService());
    }

    [Fact]
    public async Task Login_ReturnsUser_WhenEmailPasswordCorrectAndActive()
    {
        // Arrange
        var ctx = CreateContext(nameof(Login_ReturnsUser_WhenEmailPasswordCorrectAndActive));
        var password = "Abcd1234!";
        var user = new User
        {
            Username = "active.user",
            Email = "user1@example.com",
            PasswordHash = HashPasswordSHA512(password),
            Status = "Active"
        };
        ctx.Users.Add(user);
        await ctx.SaveChangesAsync();

        var repo = new UserRepository(ctx);

        // Act
        var result = await repo.Login(user.Email!, password);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(user.Email, result!.Email);
    }

    [Fact]
    public async Task Login_ReturnsNull_WhenPasswordIncorrect()
    {
        // Arrange
        var ctx = CreateContext(nameof(Login_ReturnsNull_WhenPasswordIncorrect));
        var user = new User
        {
            Username = "wrong.pass",
            Email = "user2@example.com",
            PasswordHash = HashPasswordSHA512("CorrectPass1!"),
            Status = "Active"
        };
        ctx.Users.Add(user);
        await ctx.SaveChangesAsync();
        var repo = new UserRepository(ctx);

        // Act
        var result = await repo.Login(user.Email!, "WrongPass!");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task Login_ReturnsNull_WhenUserInactive()
    {
        // Arrange
        var ctx = CreateContext(nameof(Login_ReturnsNull_WhenUserInactive));
        var user = new User
        {
            Username = "inactive.user",
            Email = "user3@example.com",
            PasswordHash = HashPasswordSHA512("Abcd1234!"),
            Status = "Disable"
        };
        ctx.Users.Add(user);
        await ctx.SaveChangesAsync();
        var repo = new UserRepository(ctx);

        // Act
        var result = await repo.Login(user.Email!, "Abcd1234!");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task Login_ReturnsNull_WhenEmailNotFound()
    {
        // Arrange
        var ctx = CreateContext(nameof(Login_ReturnsNull_WhenEmailNotFound));
        var repo = new UserRepository(ctx);

        // Act
        var result = await repo.Login("notfound@example.com", "SomePass1!");

        // Assert
        Assert.Null(result);
    }
}

