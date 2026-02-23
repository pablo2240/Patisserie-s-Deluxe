namespace Pastisserie.Domain.Entities;

/// <summary>
/// Entidad que representa una reseña de un producto.
/// </summary>
public class Review
{
    public int Id { get; set; }

    /// <summary>ID del cliente que hace la reseña</summary>
    public int ClientId { get; set; }

    /// <summary>ID del producto reseñado</summary>
    public int ProductId { get; set; }

    /// <summary>ID del pedido relacionado</summary>
    public int OrderId { get; set; }

    /// <summary>Cliente que hizo la reseña</summary>
    public User? Client { get; private set; }

    /// <summary>Producto reseñado</summary>
    public Product? Product { get; private set; }

    /// <summary>Pedido relacionado</summary>
    public Order? Order { get; private set; }

    /// <summary>Calificación (1-5)</summary>
    public int Rating { get; private set; }

    /// <summary>Comentario de la reseña</summary>
    public string? Comment { get; private set; }

    /// <summary>Indica si la reseña está activa (no ha sido eliminada)</summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>Fecha de creación</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Fecha de última actualización</summary>
    public DateTime? UpdatedAt { get; private set; }

    // Constructor para EF Core
    private Review() { }

    /// <summary>
    /// Crea una nueva reseña
    /// </summary>
    public static Review Create(int clientId, int productId, int orderId, int rating, string? comment)
    {
        if (clientId <= 0)
            throw new ArgumentException("ID de cliente inválido", nameof(clientId));

        if (productId <= 0)
            throw new ArgumentException("ID de producto inválido", nameof(productId));

        if (orderId <= 0)
            throw new ArgumentException("ID de pedido inválido", nameof(orderId));

        if (rating < 1 || rating > 5)
            throw new ArgumentException("La calificación debe estar entre 1 y 5", nameof(rating));

        var review = new Review
        {
            ClientId = clientId,
            ProductId = productId,
            OrderId = orderId,
            Rating = rating,
            Comment = comment?.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        return review;
    }

    /// <summary>
    /// Actualiza la reseña
    /// </summary>
    public void Update(int rating, string? comment)
    {
        if (rating < 1 || rating > 5)
            throw new ArgumentException("La calificación debe estar entre 1 y 5", nameof(rating));

        Rating = rating;
        Comment = comment?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Elimina la reseña (soft delete)
    /// </summary>
    public void Delete()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Reactiva la reseña
    /// </summary>
    public void Restore()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
