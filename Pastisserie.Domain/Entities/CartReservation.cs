namespace Pastisserie.Domain.Entities;

/// <summary>
/// Entidad que representa una reserva temporal de stock en el carrito.
/// </summary>
public class CartReservation
{
    public int Id { get; set; }

    /// <summary>ID del usuario que tiene la reserva</summary>
    public int UserId { get; set; }

    /// <summary>ID del producto reservado</summary>
    public int ProductId { get; set; }

    /// <summary>Producto reservado</summary>
    public Product? Product { get; private set; }

    /// <summary>Cantidad reservada</summary>
    public int Quantity { get; private set; }

    /// <summary>Fecha en que se hizo la reserva</summary>
    public DateTime ReservedAt { get; private set; }

    /// <summary>Fecha de expiración de la reserva</summary>
    public DateTime ExpiresAt { get; private set; }

    /// <summary>Indica si la reserva está activa</summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>Usuario que hizo la reserva</summary>
    public User? User { get; private set; }

    // Constructor para EF Core
    private CartReservation() { }

    /// <summary>
    /// Crea una nueva reserva de carrito
    /// </summary>
    public static CartReservation Create(int userId, Product product, int quantity)
    {
        if (userId <= 0)
            throw new ArgumentException("ID de usuario inválido", nameof(userId));

        if (product == null)
            throw new ArgumentNullException(nameof(product));

        if (quantity <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero", nameof(quantity));

        if (!product.HasStock(quantity))
            throw new InvalidOperationException($"Stock insuficiente para {product.Name}");

        var now = DateTime.UtcNow;

        return new CartReservation
        {
            UserId = userId,
            ProductId = product.Id,
            Quantity = quantity,
            ReservedAt = now,
            ExpiresAt = now.AddMinutes(5), // 5 minutos de reserva
            IsActive = true
        };
    }

    /// <summary>
    /// Verifica si la reserva ha expirado
    /// </summary>
    public bool IsExpired()
    {
        return IsActive && DateTime.UtcNow > ExpiresAt;
    }

    /// <summary>
    /// Verifica si la reserva está vigente
    /// </summary>
    public bool IsValid()
    {
        return IsActive && DateTime.UtcNow <= ExpiresAt;
    }

    /// <summary>
    /// Confirma la reserva (al pagarse el pedido)
    /// </summary>
    public void Confirm()
    {
        if (!IsValid())
            throw new InvalidOperationException("La reserva ha expirado");

        IsActive = false;
    }

    /// <summary>
    /// Cancela la reserva
    /// </summary>
    public void Cancel()
    {
        IsActive = false;
    }

    /// <summary>
    /// Renueva la reserva (extiende el tiempo)
    /// </summary>
    public void Renew()
    {
        if (!IsActive)
            throw new InvalidOperationException("No se puede renovar una reserva inactiva");

        ExpiresAt = DateTime.UtcNow.AddMinutes(5);
    }
}
