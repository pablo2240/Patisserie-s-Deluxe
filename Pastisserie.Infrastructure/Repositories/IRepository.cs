using System.Linq.Expressions;

namespace Pastisserie.Infrastructure.Repositories;

/// <summary>
/// Interfaz genérica base para repositorios
/// </summary>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Obtiene una entidad por su ID
    /// </summary>
    Task<T?> GetByIdAsync(int id);

    /// <summary>
    /// Obtiene todas las entidades
    /// </summary>
    Task<IEnumerable<T>> GetAllAsync();

    /// <summary>
    /// Encuentra entidades que coinciden con una expresión
    /// </summary>
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> expression);

    /// <summary>
    /// Agrega una nueva entidad
    /// </summary>
    Task<T> AddAsync(T entity);

    /// <summary>
    /// Actualiza una entidad existente
    /// </summary>
    Task UpdateAsync(T entity);

    /// <summary>
    /// Elimina una entidad por su ID
    /// </summary>
    Task DeleteAsync(int id);

    /// <summary>
    /// Verifica si existe una entidad
    /// </summary>
    Task<bool> ExistsAsync(int id);

    /// <summary>
    /// Cuenta el número de entidades
    /// </summary>
    Task<int> CountAsync();

    /// <summary>
    /// Cuenta entidades que coinciden con una expresión
    /// </summary>
    Task<int> CountAsync(Expression<Func<T, bool>> expression);
}
