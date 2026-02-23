using Microsoft.EntityFrameworkCore;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Interfaces;
using Pastisserie.Infrastructure.Persistence;

namespace Pastisserie.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de promociones
/// </summary>
public class PromotionRepository : Repository<Promotion>, IPromotionRepository
{
    public PromotionRepository(PastisserieDbContext context) : base(context)
    {
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Promotion>> GetActiveAsync()
    {
        var now = DateTime.UtcNow;
        return await _dbSet
            .Include(p => p.Product)
            .Where(p => p.IsActive && p.StartDate <= now && (p.EndDate == null || p.EndDate >= now))
            .OrderBy(p => p.StartDate)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Promotion>> GetByProductIdAsync(int productId)
    {
        return await _dbSet
            .Include(p => p.Product)
            .Where(p => p.ProductId == productId && p.IsActive)
            .OrderByDescending(p => p.StartDate)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public override async Task<Promotion?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(p => p.Product)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}
