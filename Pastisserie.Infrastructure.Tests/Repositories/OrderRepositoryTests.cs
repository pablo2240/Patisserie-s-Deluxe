using Microsoft.EntityFrameworkCore;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Enums;
using Pastisserie.Infrastructure.Persistence;
using Pastisserie.Infrastructure.Repositories;
using Xunit;
using FluentAssertions;

namespace Pastisserie.Infrastructure.Tests.Repositories;

/// <summary>
/// Tests para OrderRepository usando base de datos en memoria
/// </summary>
public class OrderRepositoryTests
{
    private PastisserieDbContext CreateInMemoryContext(string databaseName)
    {
        var options = new DbContextOptionsBuilder<PastisserieDbContext>()
            .UseInMemoryDatabase(databaseName: databaseName)
            .Options;

        return new PastisserieDbContext(options);
    }

    private async Task<(User client, User delivery)> CreateTestUsersAsync(PastisserieDbContext context)
    {
        var client = User.Create("client@test.com", "hash", "Test Client", "3001234567", UserRole.Cliente);
        var delivery = User.Create("delivery@test.com", "hash", "Test Delivery", "3009876543", UserRole.Domiciliario);
        
        context.Users.Add(client);
        context.Users.Add(delivery);
        await context.SaveChangesAsync();
        
        return (client, delivery);
    }

    [Fact]
    public async Task GetByIdWithItemsAsync_ReturnsOrderWithItems()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new OrderRepository(context);
        
        var (client, _) = await CreateTestUsersAsync(context);
        
        var order = Order.Create(client.Id, 50000m, 5000m, 2.5m, "Calle 123", "3001234567");
        
        // Create category and product
        var category = Category.Create("Tortas");
        context.Categories.Add(category);
        await context.SaveChangesAsync();
        
        var product = Product.Create("Torta de Chocolate", 25000m, 10, category.Id);
        context.Products.Add(product);
        await context.SaveChangesAsync();
        
        // Add item
        var orderItem = OrderItem.Create(order.Id, product, 2);
        order.Items.Add(orderItem);
        
        await repository.AddAsync(order);

        // Act
        var result = await repository.GetByIdWithItemsAsync(order.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Items.Should().NotBeEmpty();
        result.Items.First().ProductName.Should().Be("Torta de Chocolate");
    }

    [Fact]
    public async Task GetByTransactionIdAsync_WhenOrderExists_ReturnsOrder()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new OrderRepository(context);
        
        var (client, _) = await CreateTestUsersAsync(context);
        
        var order = Order.Create(client.Id, 50000m, 5000m, 2.5m, "Calle 123", "3001234567");
        order.SetPaymentInfo("TXN_123456", "https://payment.url");
        
        await repository.AddAsync(order);

        // Act
        var result = await repository.GetByTransactionIdAsync("TXN_123456");

        // Assert
        result.Should().NotBeNull();
        result!.TransactionId.Should().Be("TXN_123456");
    }

    [Fact]
    public async Task GetByTransactionIdAsync_WhenOrderDoesNotExist_ReturnsNull()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new OrderRepository(context);

        // Act
        var result = await repository.GetByTransactionIdAsync("TXN_NONEXISTENT");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByClientIdAsync_ReturnsOrdersForSpecificClient()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new OrderRepository(context);
        
        var (client, _) = await CreateTestUsersAsync(context);
        
        var order1 = Order.Create(client.Id, 50000m, 5000m, 2.5m, "Calle 123", "3001234567");
        var order2 = Order.Create(client.Id, 30000m, 4000m, 1.5m, "Calle 456", "3001234567");
        
        await repository.AddAsync(order1);
        await repository.AddAsync(order2);

        // Act
        var result = await repository.GetByClientIdAsync(client.Id);

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetByDeliveryPersonIdAsync_ReturnsOrdersForSpecificDelivery()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new OrderRepository(context);
        
        var (client, delivery) = await CreateTestUsersAsync(context);
        
        var order = Order.Create(client.Id, 50000m, 5000m, 2.5m, "Calle 123", "3001234567");
        order.AssignDeliveryPerson(delivery.Id);
        
        await repository.AddAsync(order);

        // Act
        var result = await repository.GetByDeliveryPersonIdAsync(delivery.Id);

        // Assert
        result.Should().HaveCount(1);
        result.First().DomiciliarioId.Should().Be(delivery.Id);
    }

    [Fact]
    public async Task GetByStatusAsync_ReturnsOrdersWithSpecificStatus()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new OrderRepository(context);
        
        var (client, _) = await CreateTestUsersAsync(context);
        
        var pendingOrder = Order.Create(client.Id, 50000m, 5000m, 2.5m, "Calle 123", "3001234567");
        var paidOrder = Order.Create(client.Id, 30000m, 4000m, 1.5m, "Calle 456", "3001234567");
        paidOrder.ConfirmPayment();
        
        await repository.AddAsync(pendingOrder);
        await repository.AddAsync(paidOrder);

        // Act
        var result = await repository.GetByStatusAsync(OrderStatus.Pagado);

        // Assert
        result.Should().HaveCount(1);
        result.First().Status.Should().Be(OrderStatus.Pagado);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllOrders()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new OrderRepository(context);
        
        var (client, _) = await CreateTestUsersAsync(context);
        
        await repository.AddAsync(Order.Create(client.Id, 50000m, 5000m, 2.5m, "Calle 123", "3001234567"));
        await repository.AddAsync(Order.Create(client.Id, 30000m, 4000m, 1.5m, "Calle 456", "3001234567"));

        // Act
        var result = await repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task AddAsync_SavesOrderWithStatusHistory()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new OrderRepository(context);
        
        var (client, _) = await CreateTestUsersAsync(context);
        
        var order = Order.Create(client.Id, 50000m, 5000m, 2.5m, "Calle 123", "3001234567", "Test notes");

        // Act
        var result = await repository.AddAsync(order);

        // Assert
        result.Id.Should().BeGreaterThan(0);
        result.StatusHistory.Should().NotBeEmpty();
    }

    [Fact]
    public async Task ExistsAsync_ReturnsTrueForExistingOrder()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new OrderRepository(context);
        
        var (client, _) = await CreateTestUsersAsync(context);
        
        var order = Order.Create(client.Id, 50000m, 5000m, 2.5m, "Calle 123", "3001234567");
        await repository.AddAsync(order);

        // Act
        var result = await repository.ExistsAsync(order.Id);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteAsync_RemovesOrderSuccessfully()
    {
        // Arrange
        var context = CreateInMemoryContext($"TestDB_{Guid.NewGuid():N}");
        var repository = new OrderRepository(context);
        
        var (client, _) = await CreateTestUsersAsync(context);
        
        var order = Order.Create(client.Id, 50000m, 5000m, 2.5m, "Calle 123", "3001234567");
        await repository.AddAsync(order);
        var orderId = order.Id;

        // Act
        await repository.DeleteAsync(orderId);

        // Assert
        var result = await repository.GetByIdAsync(orderId);
        result.Should().BeNull();
    }
}
