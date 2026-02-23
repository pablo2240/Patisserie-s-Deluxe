using Microsoft.EntityFrameworkCore;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Interfaces;
using Pastisserie.Infrastructure.Persistence;

namespace Pastisserie.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de categorías
/// </summary>
public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(PastisserieDbContext context) : base(context)
    {
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Category>> GetActiveAsync()
    {
        return await _dbSet
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .ToListAsync();
    }

    /// <summary>
    /// Override para agregar lógica de guardado específica
    /// </summary>
    public override async Task<Category> AddAsync(Category category)
    {
        await _dbSet.AddAsync(category);
        await _context.SaveChangesAsync();
        return category;
    }

    /// <summary>
    /// Override para actualizar
    /// </summary>
    public override async Task UpdateAsync(Category category)
    {
        _dbSet.Update(category);
        await _context.SaveChangesAsync();
    }
}
