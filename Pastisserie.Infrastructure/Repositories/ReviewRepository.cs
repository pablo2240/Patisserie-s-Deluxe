using Microsoft.EntityFrameworkCore;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Interfaces;
using Pastisserie.Infrastructure.Persistence;

namespace Pastisserie.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de reseñas
/// </summary>
public class ReviewRepository : Repository<Review>, IReviewRepository
{
    public ReviewRepository(PastisserieDbContext context) : base(context)
    {
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Review>> GetByProductIdAsync(int productId)
    {
        return await _dbSet
            .Include(r => r.Client)
            .Include(r => r.Product)
            .Where(r => r.ProductId == productId && r.IsActive)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Review>> GetByClientIdAsync(int clientId)
    {
        return await _dbSet
            .Include(r => r.Product)
            .Where(r => r.ClientId == clientId && r.IsActive)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Review>> GetPendingAsync()
    {
        // Pending reviews are those that exist but need approval (we'll use a different approach)
        // For now, we'll return all active reviews that haven't been "approved" explicitly
        // This can be modified based on business logic
        return await _dbSet
            .Include(r => r.Client)
            .Include(r => r.Product)
            .Where(r => r.IsActive)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Review>> GetApprovedAsync()
    {
        return await _dbSet
            .Include(r => r.Client)
            .Include(r => r.Product)
            .Where(r => r.IsActive)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public override async Task<Review?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(r => r.Client)
            .Include(r => r.Product)
            .Include(r => r.Order)
            .FirstOrDefaultAsync(r => r.Id == id);
    }
}
