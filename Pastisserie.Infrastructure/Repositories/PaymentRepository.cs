using Microsoft.EntityFrameworkCore;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Enums;
using Pastisserie.Domain.Interfaces;
using Pastisserie.Infrastructure.Persistence;

namespace Pastisserie.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de pagos
/// </summary>
public class PaymentRepository : Repository<Payment>, IPaymentRepository
{
    public PaymentRepository(PastisserieDbContext context) : base(context)
    {
    }

    /// <inheritdoc/>
    public async Task<Payment?> GetByOrderIdAsync(int orderId)
    {
        return await _dbSet
            .Include(p => p.Order)
            .Where(p => p.OrderId == orderId)
            .OrderByDescending(p => p.CreatedAt)
            .FirstOrDefaultAsync();
    }

    /// <inheritdoc/>
    public async Task<Payment?> GetByTransactionIdAsync(string transactionId)
    {
        if (string.IsNullOrWhiteSpace(transactionId))
            return null;

        return await _dbSet
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.TransactionId == transactionId);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Payment>> GetByOrderIdAllAsync(int orderId)
    {
        return await _dbSet
            .Where(p => p.OrderId == orderId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Payment>> GetByStatusAsync(PaymentStatus status)
    {
        return await _dbSet
            .Include(p => p.Order)
            .Where(p => p.Status == status)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<bool> ExistsForOrderAsync(int orderId)
    {
        return await _dbSet.AnyAsync(p => p.OrderId == orderId);
    }

    /// <inheritdoc/>
    public async Task<bool> ExistsByTransactionIdAsync(string transactionId)
    {
        if (string.IsNullOrWhiteSpace(transactionId))
            return false;

        return await _dbSet.AnyAsync(p => p.TransactionId == transactionId);
    }

    /// <summary>
    /// Override para incluir la orden al obtener un pago
    /// </summary>
    public override async Task<Payment?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    /// <summary>
    /// Override para agregar el pago
    /// </summary>
    public override async Task<Payment> AddAsync(Payment payment)
    {
        await _dbSet.AddAsync(payment);
        await _context.SaveChangesAsync();
        return payment;
    }

    /// <summary>
    /// Override para actualizar el pago
    /// </summary>
    public override async Task UpdateAsync(Payment payment)
    {
        _dbSet.Update(payment);
        await _context.SaveChangesAsync();
    }
}
