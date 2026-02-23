using Microsoft.EntityFrameworkCore;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Enums;
using Pastisserie.Domain.Interfaces;
using Pastisserie.Infrastructure.Persistence;

namespace Pastisserie.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de usuarios
/// </summary>
public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(PastisserieDbContext context) : base(context)
    {
    }

    /// <inheritdoc/>
    public async Task<User?> GetByEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        return await _dbSet
            .Include(u => u.Address)
                .ThenInclude(a => a!.Barrio)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<User>> GetByRoleAsync(UserRole role)
    {
        return await _dbSet
            .Where(u => u.Role == role && u.IsActive)
            .OrderBy(u => u.FullName)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<bool> EmailExistsAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        return await _dbSet.AnyAsync(u => u.Email.ToLower() == email.ToLower());
    }

    /// <summary>
    /// Override para incluir la dirección al obtener un usuario
    /// </summary>
    public override async Task<User?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(u => u.Address)
                .ThenInclude(a => a!.Barrio)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    /// <summary>
    /// Override para agregar el usuario
    /// </summary>
    public override async Task<User> AddAsync(User user)
    {
        await _dbSet.AddAsync(user);
        await _context.SaveChangesAsync();
        return user;
    }

    /// <summary>
    /// Override para actualizar el usuario
    /// </summary>
    public override async Task UpdateAsync(User user)
    {
        _dbSet.Update(user);
        await _context.SaveChangesAsync();
    }
}
