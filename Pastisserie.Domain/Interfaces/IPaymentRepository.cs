using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Enums;

namespace Pastisserie.Domain.Interfaces;

/// <summary>
/// Interfaz para el repositorio de pagos
/// </summary>
public interface IPaymentRepository
{
    /// <summary>
    /// Obtiene un pago por su ID
    /// </summary>
    Task<Payment?> GetByIdAsync(int id);

    /// <summary>
    /// Obtiene un pago por el ID de la orden
    /// </summary>
    Task<Payment?> GetByOrderIdAsync(int orderId);

    /// <summary>
    /// Obtiene un pago por el ID de transacción de Mercado Pago
    /// </summary>
    Task<Payment?> GetByTransactionIdAsync(string transactionId);

    /// <summary>
    /// Obtiene todos los pagos de una orden
    /// </summary>
    Task<IEnumerable<Payment>> GetByOrderIdAllAsync(int orderId);

    /// <summary>
    /// Obtiene pagos por estado
    /// </summary>
    Task<IEnumerable<Payment>> GetByStatusAsync(PaymentStatus status);

    /// <summary>
    /// Agrega un nuevo pago
    /// </summary>
    Task<Payment> AddAsync(Payment payment);

    /// <summary>
    /// Actualiza un pago existente
    /// </summary>
    Task UpdateAsync(Payment payment);

    /// <summary>
    /// Verifica si existe un pago para una orden
    /// </summary>
    Task<bool> ExistsForOrderAsync(int orderId);

    /// <summary>
    /// Verifica si existe un pago por ID de transacción
    /// </summary>
    Task<bool> ExistsByTransactionIdAsync(string transactionId);
}
