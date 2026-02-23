using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Enums;

namespace Pastisserie.Domain.Interfaces;

/// <summary>
/// Interfaz para el repositorio de pedidos
/// </summary>
public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int id);
    Task<Order?> GetByIdWithItemsAsync(int id);
    Task<Order?> GetByTransactionIdAsync(string transactionId);
    Task<IEnumerable<Order>> GetByClientIdAsync(int clientId);
    Task<IEnumerable<Order>> GetByDeliveryPersonIdAsync(int deliveryPersonId);
    Task<IEnumerable<Order>> GetByStatusAsync(OrderStatus status);
    Task<IEnumerable<Order>> GetAllAsync();
    Task<Order> AddAsync(Order order);
    Task UpdateAsync(Order order);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
