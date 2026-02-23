using Microsoft.EntityFrameworkCore;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Enums;
using Pastisserie.Domain.Interfaces;
using Pastisserie.Infrastructure.Persistence;

namespace Pastisserie.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de pedidos
/// </summary>
public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(PastisserieDbContext context) : base(context)
    {
    }

    /// <inheritdoc/>
    public async Task<Order?> GetByIdWithItemsAsync(int id)
    {
        return await _dbSet
            .Include(o => o.Items)
                .ThenInclude(oi => oi.Product)
            .Include(o => o.Cliente)
            .Include(o => o.Domiciliario)
            .Include(o => o.StatusHistory)
            .Include(o => o.Invoice)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    /// <inheritdoc/>
    public async Task<Order?> GetByTransactionIdAsync(string transactionId)
    {
        if (string.IsNullOrWhiteSpace(transactionId))
            return null;

        return await _dbSet
            .FirstOrDefaultAsync(o => o.TransactionId == transactionId);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Order>> GetByClientIdAsync(int clientId)
    {
        return await _dbSet
            .Include(o => o.Items)
                .ThenInclude(oi => oi.Product)
            .Include(o => o.Domiciliario)
            .Include(o => o.StatusHistory)
            .Where(o => o.ClienteId == clientId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Order>> GetByDeliveryPersonIdAsync(int deliveryPersonId)
    {
        return await _dbSet
            .Include(o => o.Items)
                .ThenInclude(oi => oi.Product)
            .Include(o => o.Cliente)
            .Include(o => o.StatusHistory)
            .Where(o => o.DomiciliarioId == deliveryPersonId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Order>> GetByStatusAsync(OrderStatus status)
    {
        return await _dbSet
            .Include(o => o.Items)
                .ThenInclude(oi => oi.Product)
            .Include(o => o.Cliente)
            .Include(o => o.Domiciliario)
            .Include(o => o.StatusHistory)
            .Where(o => o.Status == status)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public override async Task<Order?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(o => o.Items)
                .ThenInclude(oi => oi.Product)
            .Include(o => o.Cliente)
            .Include(o => o.Domiciliario)
            .Include(o => o.StatusHistory)
            .Include(o => o.Invoice)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    /// <summary>
    /// Override para agregar un pedido con sus relaciones
    /// </summary>
    public override async Task<Order> AddAsync(Order order)
    {
        await _dbSet.AddAsync(order);
        
        // Agregar el historial de estados
        foreach (var history in order.StatusHistory)
        {
            _context.Entry(history).State = EntityState.Added;
        }
        
        await _context.SaveChangesAsync();
        return order;
    }

    /// <summary>
    /// Override para actualizar el pedido
    /// </summary>
    public override async Task UpdateAsync(Order order)
    {
        // Obtener las entidades relacionadas existentes
        var existingOrder = await _dbSet
            .Include(o => o.StatusHistory)
            .FirstOrDefaultAsync(o => o.Id == order.Id);

        if (existingOrder != null)
        {
            // Sincronizar el historial de estados
            _context.Entry(existingOrder).CurrentValues.SetValues(order);
            
            // Actualizar la colección de historial
            foreach (var existingHistory in existingOrder.StatusHistory.ToList())
            {
                if (!order.StatusHistory.Any(h => h.Id == existingHistory.Id))
                {
                    _context.Entry(existingHistory).State = EntityState.Deleted;
                }
            }

            foreach (var newHistory in order.StatusHistory)
            {
                var existingHistory = existingOrder.StatusHistory
                    .FirstOrDefault(h => h.Id == newHistory.Id);
                
                if (existingHistory != null)
                {
                    _context.Entry(existingHistory).CurrentValues.SetValues(newHistory);
                }
                else
                {
                    existingOrder.StatusHistory.Add(newHistory);
                    _context.Entry(newHistory).State = EntityState.Added;
                }
            }
        }

        _dbSet.Update(order);
        await _context.SaveChangesAsync();
    }
}
