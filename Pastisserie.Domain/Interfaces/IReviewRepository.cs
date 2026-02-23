using Pastisserie.Domain.Entities;

namespace Pastisserie.Domain.Interfaces;

/// <summary>
/// Interfaz para el repositorio de reseñas
/// </summary>
public interface IReviewRepository
{
    Task<Review?> GetByIdAsync(int id);
    Task<IEnumerable<Review>> GetAllAsync();
    Task<IEnumerable<Review>> GetByProductIdAsync(int productId);
    Task<IEnumerable<Review>> GetByClientIdAsync(int clientId);
    Task<IEnumerable<Review>> GetPendingAsync();
    Task<IEnumerable<Review>> GetApprovedAsync();
    Task<Review> AddAsync(Review review);
    Task UpdateAsync(Review review);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
