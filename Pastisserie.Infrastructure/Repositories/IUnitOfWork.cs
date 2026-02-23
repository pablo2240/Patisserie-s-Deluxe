using Pastisserie.Domain.Interfaces;

namespace Pastisserie.Infrastructure.Repositories;

/// <summary>
/// Interfaz del Unit of Work para gestionar transacciones de base de datos
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Repositorio de categorías
    /// </summary>
    ICategoryRepository Categories { get; }

    /// <summary>
    /// Repositorio de productos
    /// </summary>
    IProductRepository Products { get; }

    /// <summary>
    /// Repositorio de usuarios
    /// </summary>
    IUserRepository Users { get; }

    /// <summary>
    /// Repositorio de pedidos
    /// </summary>
    IOrderRepository Orders { get; }

    /// <summary>
    /// Guarda todos los cambios pendientes de forma asíncrona
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Inicia una nueva transacción de forma asíncrona
    /// </summary>
    Task BeginTransactionAsync();

    /// <summary>
    /// Confirma la transacción actual de forma asíncrona
    /// </summary>
    Task CommitTransactionAsync();

    /// <summary>
    /// Revierte la transacción actual de forma asíncrona
    /// </summary>
    Task RollbackTransactionAsync();
}
