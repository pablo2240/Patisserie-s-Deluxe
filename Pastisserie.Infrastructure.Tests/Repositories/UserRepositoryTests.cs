using Microsoft.EntityFrameworkCore;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Enums;
using Pastisserie.Infrastructure.Persistence;
using Pastisserie.Infrastructure.Repositories;
using Xunit;
using FluentAssertions;

namespace Pastisserie.Infrastructure.Tests.Repositories;

/// <summary>
/// Tests para UserRepository usando base de datos en memoria
/// </summary>
public class UserRepositoryTests
{
    private PastisserieDbContext CreateInMemoryContext(string databaseName)
    {
        var options = new DbContextOptionsBuilder<PastisserieDbContext>()
            .UseInMemoryDatabase(databaseName: databaseName)
            .Options;

        return new PastisserieDbContext(options);
    }

    [Fact]
    public async Task GetByEmailAsync_WhenUserExists_ReturnsUser()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new UserRepository(context);
        
        var user = User.Create("test@example.com", "hashedpassword", "Test User", "3001234567", UserRole.Cliente);
        await repository.AddAsync(user);

        // Act
        var result = await repository.GetByEmailAsync("test@example.com");

        // Assert
        result.Should().NotBeNull();
        result!.Email.Should().Be("test@example.com");
    }

    [Fact]
    public async Task GetByEmailAsync_IsCaseInsensitive()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new UserRepository(context);
        
        var user = User.Create("test@example.com", "hashedpassword", "Test User", "3001234567", UserRole.Cliente);
        await repository.AddAsync(user);

        // Act
        var result = await repository.GetByEmailAsync("TEST@EXAMPLE.COM");

        // Assert
        result.Should().NotBeNull();
    }

    [Fact]
    public async Task GetByEmailAsync_WhenUserDoesNotExist_ReturnsNull()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new UserRepository(context);

        // Act
        var result = await repository.GetByEmailAsync("nonexistent@example.com");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByEmailAsync_ReturnsNullForEmptyEmail()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new UserRepository(context);

        // Act
        var result = await repository.GetByEmailAsync("");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByRoleAsync_ReturnsUsersWithSpecificRole()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new UserRepository(context);

        await repository.AddAsync(User.Create("admin@test.com", "hash", "Admin", "3001111111", UserRole.Administrador));
        await repository.AddAsync(User.Create("client@test.com", "hash", "Client", "3002222222", UserRole.Cliente));
        await repository.AddAsync(User.Create("delivery@test.com", "hash", "Delivery", "3003333333", UserRole.Domiciliario));

        // Act
        var result = await repository.GetByRoleAsync(UserRole.Cliente);

        // Assert
        result.Should().HaveCount(1);
        result.First().Role.Should().Be(UserRole.Cliente);
    }

    [Fact]
    public async Task GetByRoleAsync_ExcludesInactiveUsers()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new UserRepository(context);

        var activeClient = User.Create("active@test.com", "hash", "Active Client", "3001111111", UserRole.Cliente);
        var inactiveClient = User.Create("inactive@test.com", "hash", "Inactive Client", "3002222222", UserRole.Cliente);
        inactiveClient.Deactivate();

        await repository.AddAsync(activeClient);
        await repository.AddAsync(inactiveClient);

        // Act
        var result = await repository.GetByRoleAsync(UserRole.Cliente);

        // Assert
        result.Should().HaveCount(1);
    }

    [Fact]
    public async Task EmailExistsAsync_ReturnsTrueForExistingEmail()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new UserRepository(context);

        var user = User.Create("test@example.com", "hash", "Test User", "3001234567", UserRole.Cliente);
        await repository.AddAsync(user);

        // Act
        var result = await repository.EmailExistsAsync("test@example.com");

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task EmailExistsAsync_ReturnsFalseForNonExistingEmail()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new UserRepository(context);

        // Act
        var result = await repository.EmailExistsAsync("nonexistent@example.com");

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task EmailExistsAsync_IsCaseInsensitive()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new UserRepository(context);

        var user = User.Create("test@example.com", "hash", "Test User", "3001234567", UserRole.Cliente);
        await repository.AddAsync(user);

        // Act
        var result = await repository.EmailExistsAsync("TEST@EXAMPLE.COM");

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task AddAsync_SavesUserSuccessfully()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new UserRepository(context);

        var user = User.Create("test@example.com", "hashedpassword", "Test User", "3001234567", UserRole.Cliente);

        // Act
        var result = await repository.AddAsync(user);

        // Assert
        result.Id.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesUserSuccessfully()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new UserRepository(context);

        var user = User.Create("test@example.com", "hashedpassword", "Old Name", "3001234567", UserRole.Cliente);
        await repository.AddAsync(user);

        // Act
        user.UpdateProfile("New Name", "3009876543");
        await repository.UpdateAsync(user);

        // Assert
        var updatedUser = await repository.GetByIdAsync(user.Id);
        updatedUser.Should().NotBeNull();
        updatedUser!.FullName.Should().Be("New Name");
    }

    [Fact]
    public async Task DeleteAsync_RemovesUserSuccessfully()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new UserRepository(context);

        var user = User.Create("test@example.com", "hashedpassword", "Test User", "3001234567", UserRole.Cliente);
        await repository.AddAsync(user);
        var userId = user.Id;

        // Act
        await repository.DeleteAsync(userId);

        // Assert
        var result = await repository.GetByIdAsync(userId);
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsUserWithAddress()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new UserRepository(context);
        
        var user = User.Create("test@example.com", "hashedpassword", "Test User", "3001234567", UserRole.Cliente);
        await repository.AddAsync(user);
        
        var address = Address.Create(user.Id, "Calle 123", 1, 6.2476, -75.5658);
        user.AssignAddress(address);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetByIdAsync(user.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Address.Should().NotBeNull();
    }
}
