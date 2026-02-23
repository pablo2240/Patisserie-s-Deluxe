using Pastisserie.Domain.Entities;

namespace Pastisserie.Domain.Interfaces;

/// <summary>
/// Interfaz para el repositorio de promociones
/// </summary>
public interface IPromotionRepository
{
    Task<Promotion?> GetByIdAsync(int id);
    Task<IEnumerable<Promotion>> GetAllAsync();
    Task<IEnumerable<Promotion>> GetActiveAsync();
    Task<IEnumerable<Promotion>> GetByProductIdAsync(int productId);
    Task<Promotion> AddAsync(Promotion promotion);
    Task UpdateAsync(Promotion promotion);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
