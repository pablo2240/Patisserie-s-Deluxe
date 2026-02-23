using Microsoft.EntityFrameworkCore;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Interfaces;
using Pastisserie.Infrastructure.Persistence;

namespace Pastisserie.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de productos
/// </summary>
public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(PastisserieDbContext context) : base(context)
    {
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Product>> GetActiveAsync()
    {
        return await _dbSet
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId)
    {
        return await _dbSet
            .Include(p => p.Category)
            .Where(p => p.CategoryId == categoryId && p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Product>> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetActiveAsync();

        var term = searchTerm.ToLower().Trim();
        
        return await _dbSet
            .Include(p => p.Category)
            .Where(p => p.IsActive && 
                (p.Name.ToLower().Contains(term) || 
                 (p.Description != null && p.Description.ToLower().Contains(term))))
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    /// <summary>
    /// Override para agregar el producto con sus relaciones
    /// </summary>
    public override async Task<Product> AddAsync(Product product)
    {
        await _dbSet.AddAsync(product);
        await _context.SaveChangesAsync();
        return product;
    }

    /// <summary>
    /// Override para actualizar el producto
    /// </summary>
    public override async Task UpdateAsync(Product product)
    {
        _dbSet.Update(product);
        await _context.SaveChangesAsync();
    }
}
