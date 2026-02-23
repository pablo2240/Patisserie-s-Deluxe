using Microsoft.EntityFrameworkCore;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Enums;
using Pastisserie.Infrastructure.Persistence;
using Pastisserie.Infrastructure.Repositories;
using Xunit;
using FluentAssertions;

namespace Pastisserie.Infrastructure.Tests.Repositories;

/// <summary>
/// Tests para ProductRepository usando base de datos en memoria
/// </summary>
public class ProductRepositoryTests
{
    private PastisserieDbContext CreateInMemoryContext(string databaseName)
    {
        var options = new DbContextOptionsBuilder<PastisserieDbContext>()
            .UseInMemoryDatabase(databaseName: databaseName)
            .Options;

        return new PastisserieDbContext(options);
    }

    private async Task<Category> CreateTestCategoryAsync(PastisserieDbContext context, string name)
    {
        var category = Category.Create(name);
        context.Categories.Add(category);
        await context.SaveChangesAsync();
        return category;
    }

    [Fact]
    public async Task GetActiveAsync_ReturnsOnlyActiveProducts()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new ProductRepository(context);
        
        var category = await CreateTestCategoryAsync(context, "Tortas");
        
        var activeProduct = Product.Create("Torta de Chocolate", 25000m, 10, category.Id);
        var inactiveProduct = Product.Create("Torta de Vainilla", 20000m, 5, category.Id);
        inactiveProduct.Deactivate();

        await repository.AddAsync(activeProduct);
        await repository.AddAsync(inactiveProduct);

        // Act
        var result = await repository.GetActiveAsync();

        // Assert
        result.Should().HaveCount(1);
        result.First().Name.Should().Be("Torta de Chocolate");
    }

    [Fact]
    public async Task GetByCategoryAsync_ReturnsProductsOfSpecificCategory()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new ProductRepository(context);
        
        var category1 = await CreateTestCategoryAsync(context, "Tortas");
        var category2 = await CreateTestCategoryAsync(context, "Postres");

        await repository.AddAsync(Product.Create("Torta de Chocolate", 25000m, 10, category1.Id));
        await repository.AddAsync(Product.Create("Postre de Fresa", 15000m, 20, category2.Id));

        // Act
        var result = await repository.GetByCategoryAsync(category1.Id);

        // Assert
        result.Should().HaveCount(1);
        result.First().CategoryId.Should().Be(category1.Id);
    }

    [Fact]
    public async Task SearchAsync_FindsProductsByName()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new ProductRepository(context);
        
        var category = await CreateTestCategoryAsync(context, "Tortas");

        await repository.AddAsync(Product.Create("Torta de Chocolate", 25000m, 10, category.Id));
        await repository.AddAsync(Product.Create("Torta de Vainilla", 20000m, 5, category.Id));
        await repository.AddAsync(Product.Create("Cupcake", 5000m, 50, category.Id));

        // Act
        var result = await repository.SearchAsync("Chocolate");

        // Assert
        result.Should().HaveCount(1);
        result.First().Name.Should().Contain("Chocolate");
    }

    [Fact]
    public async Task SearchAsync_ReturnsAllActive_WhenSearchTermIsEmpty()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new ProductRepository(context);
        
        var category = await CreateTestCategoryAsync(context, "Tortas");

        await repository.AddAsync(Product.Create("Torta 1", 25000m, 10, category.Id));
        await repository.AddAsync(Product.Create("Torta 2", 20000m, 5, category.Id));

        // Act
        var result = await repository.SearchAsync("");

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task SearchAsync_FindsProductsByDescription()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new ProductRepository(context);
        
        var category = await CreateTestCategoryAsync(context, "Tortas");

        var product = Product.Create("Torta Especial", 30000m, 5, category.Id);
        product.Update("Torta Especial", 30000m, "Deliciosa torta con crema", null, 10, null, null);
        await repository.AddAsync(product);

        // Act
        var result = await repository.SearchAsync("crema");

        // Assert
        result.Should().HaveCount(1);
    }

    [Fact]
    public async Task AddAsync_SavesProductWithCategory()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new ProductRepository(context);
        
        var category = await CreateTestCategoryAsync(context, "Tortas");
        
        var product = Product.Create("Torta de Chocolate", 25000m, 10, category.Id);

        // Act
        var result = await repository.AddAsync(product);

        // Assert
        result.Id.Should().BeGreaterThan(0);
        
        var savedProduct = await repository.GetByIdAsync(result.Id);
        savedProduct.Should().NotBeNull();
        savedProduct!.Category.Should().NotBeNull();
        savedProduct.Category.Name.Should().Be("Tortas");
    }

    [Fact]
    public async Task UpdateAsync_UpdatesProductSuccessfully()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new ProductRepository(context);
        
        var category = await CreateTestCategoryAsync(context, "Tortas");
        
        var product = Product.Create("Torta Antigua", 20000m, 10, category.Id);
        await repository.AddAsync(product);

        // Act
        product.Update("Torta Nueva", 25000m, "Nueva descripción", null, 5, null, null);
        await repository.UpdateAsync(product);

        // Assert
        var updatedProduct = await repository.GetByIdAsync(product.Id);
        updatedProduct.Should().NotBeNull();
        updatedProduct!.Name.Should().Be("Torta Nueva");
    }

    [Fact]
    public async Task DeleteAsync_RemovesProductSuccessfully()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new ProductRepository(context);
        
        var category = await CreateTestCategoryAsync(context, "Tortas");
        
        var product = Product.Create("Torta", 20000m, 10, category.Id);
        await repository.AddAsync(product);
        var productId = product.Id;

        // Act
        await repository.DeleteAsync(productId);

        // Assert
        var result = await repository.GetByIdAsync(productId);
        result.Should().BeNull();
    }

    [Fact]
    public async Task ExistsAsync_ReturnsTrueForExistingProduct()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new ProductRepository(context);
        
        var category = await CreateTestCategoryAsync(context, "Tortas");
        
        var product = Product.Create("Torta", 20000m, 10, category.Id);
        await repository.AddAsync(product);

        // Act
        var result = await repository.ExistsAsync(product.Id);

        // Assert
        result.Should().BeTrue();
    }
}
