using Microsoft.EntityFrameworkCore;
using Pastisserie.Domain.Entities;
using Pastisserie.Infrastructure.Persistence;
using Pastisserie.Infrastructure.Repositories;
using Xunit;
using FluentAssertions;

namespace Pastisserie.Infrastructure.Tests.Repositories;

/// <summary>
/// Tests para CategoryRepository usando base de datos en memoria
/// </summary>
public class CategoryRepositoryTests
{
    private PastisserieDbContext CreateInMemoryContext(string databaseName)
    {
        var options = new DbContextOptionsBuilder<PastisserieDbContext>()
            .UseInMemoryDatabase(databaseName: databaseName)
            .Options;

        return new PastisserieDbContext(options);
    }

    [Fact]
    public async Task GetByIdAsync_WhenCategoryExists_ReturnsCategory()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new CategoryRepository(context);
        
        var category = Category.Create("Tortas", "Deliciosas tortas");
        await repository.AddAsync(category);

        // Act
        var result = await repository.GetByIdAsync(category.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Tortas");
    }

    [Fact]
    public async Task GetByIdAsync_WhenCategoryDoesNotExist_ReturnsNull()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new CategoryRepository(context);

        // Act
        var result = await repository.GetByIdAsync(999);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllCategories()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new CategoryRepository(context);

        await repository.AddAsync(Category.Create("Tortas"));
        await repository.AddAsync(Category.Create("Postres"));
        await repository.AddAsync(Category.Create("Bebidas"));

        // Act
        var result = await repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetActiveAsync_ReturnsOnlyActiveCategories()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new CategoryRepository(context);

        var activeCategory = Category.Create("Tortas");
        var inactiveCategory = Category.Create("Postres");
        inactiveCategory.Deactivate();

        await repository.AddAsync(activeCategory);
        await repository.AddAsync(inactiveCategory);

        // Act
        var result = await repository.GetActiveAsync();

        // Assert
        result.Should().HaveCount(1);
        result.First().Name.Should().Be("Tortas");
    }

    [Fact]
    public async Task AddAsync_SavesCategorySuccessfully()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new CategoryRepository(context);

        var category = Category.Create("Tortas", "Descripción de ejemplo");

        // Act
        var result = await repository.AddAsync(category);

        // Assert
        result.Id.Should().BeGreaterThan(0);
        result.Name.Should().Be("Tortas");
        
        // Verify it was saved
        var savedCategory = await repository.GetByIdAsync(result.Id);
        savedCategory.Should().NotBeNull();
    }

    [Fact]
    public async Task UpdateAsync_UpdatesCategorySuccessfully()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new CategoryRepository(context);

        var category = Category.Create("Tortas Antiguas");
        await repository.AddAsync(category);

        // Act
        category.Update("Tortas Nuevas", "Nueva descripción", null, 1);
        await repository.UpdateAsync(category);

        // Assert
        var updatedCategory = await repository.GetByIdAsync(category.Id);
        updatedCategory.Should().NotBeNull();
        updatedCategory!.Name.Should().Be("Tortas Nuevas");
    }

    [Fact]
    public async Task DeleteAsync_RemovesCategorySuccessfully()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new CategoryRepository(context);

        var category = Category.Create("Tortas");
        await repository.AddAsync(category);
        var categoryId = category.Id;

        // Act
        await repository.DeleteAsync(categoryId);

        // Assert
        var result = await repository.GetByIdAsync(categoryId);
        result.Should().BeNull();
    }

    [Fact]
    public async Task ExistsAsync_ReturnsTrueForExistingCategory()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new CategoryRepository(context);

        var category = Category.Create("Tortas");
        await repository.AddAsync(category);

        // Act
        var result = await repository.ExistsAsync(category.Id);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task ExistsAsync_ReturnsFalseForNonExistingCategory()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new CategoryRepository(context);

        // Act
        var result = await repository.ExistsAsync(999);

        // Assert
        result.Should().BeFalse();
    }
}
