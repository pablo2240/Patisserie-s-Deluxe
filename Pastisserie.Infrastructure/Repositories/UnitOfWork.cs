using Microsoft.EntityFrameworkCore.Storage;
using Pastisserie.Domain.Interfaces;
using Pastisserie.Infrastructure.Persistence;

namespace Pastisserie.Infrastructure.Repositories;

/// <summary>
/// Implementación del Unit of Work para gestionar transacciones de base de datos
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly PastisserieDbContext _context;
    private IDbContextTransaction? _transaction;

    private ICategoryRepository? _categories;
    private IProductRepository? _products;
    private IUserRepository? _users;
    private IOrderRepository? _orders;

    /// <summary>
    /// Constructor del Unit of Work
    /// </summary>
    public UnitOfWork(PastisserieDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc/>
    public ICategoryRepository Categories
    {
        get => _categories ??= new CategoryRepository(_context);
    }

    /// <inheritdoc/>
    public IProductRepository Products
    {
        get => _products ??= new ProductRepository(_context);
    }

    /// <inheritdoc/>
    public IUserRepository Users
    {
        get => _users ??= new UserRepository(_context);
    }

    /// <inheritdoc/>
    public IOrderRepository Orders
    {
        get => _orders ??= new OrderRepository(_context);
    }

    /// <inheritdoc/>
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    /// <inheritdoc/>
    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    /// <inheritdoc/>
    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    /// <summary>
    /// Libera los recursos
    /// </summary>
    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
