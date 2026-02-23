namespace Pastisserie.Domain.Entities;

/// <summary>
/// Entidad que representa un ítem dentro de un pedido.
/// </summary>
public class OrderItem
{
    public int Id { get; set; }

    /// <summary>ID del pedido al que pertenece</summary>
    public int OrderId { get; set; }

    /// <summary>ID del producto</summary>
    public int ProductId { get; set; }

    /// <summary>Nombre del producto al momento de la compra (histórico)</summary>
    public string ProductName { get; private set; } = string.Empty;

    /// <summary>Cantidad solicitada</summary>
    public int Quantity { get; private set; }

    /// <summary>Precio unitario al momento de la compra (histórico - inmutable)</summary>
    public decimal UnitPrice { get; private set; }

    /// <summary>Precio total (Quantity * UnitPrice)</summary>
    public decimal TotalPrice => Quantity * UnitPrice;

    /// <summary>Fecha de creación</summary>
    public DateTime CreatedAt { get; private set; }

    // Navegación
    public Order? Order { get; private set; }
    public Product? Product { get; private set; }

    // Constructor para EF Core
    private OrderItem() { }

    /// <summary>
    /// Crea un nuevo item de pedido
    /// </summary>
    public static OrderItem Create(int orderId, Product product, int quantity)
    {
        if (orderId <= 0)
            throw new ArgumentException("ID de pedido inválido", nameof(orderId));

        if (product == null)
            throw new ArgumentNullException(nameof(product));

        if (quantity <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero", nameof(quantity));

        if (!product.HasStock(quantity))
            throw new InvalidOperationException($"Stock insuficiente para {product.Name}");

        return new OrderItem
        {
            OrderId = orderId,
            ProductId = product.Id,
            ProductName = product.Name,
            UnitPrice = product.Price, // Precio histórico - inmutable
            Quantity = quantity,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Agrega más cantidad al item
    /// </summary>
    public void AddQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero", nameof(quantity));

        Quantity += quantity;
    }

    /// <summary>
    /// Actualiza la cantidad
    /// </summary>
    public void UpdateQuantity(int newQuantity)
    {
        if (newQuantity <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero", nameof(newQuantity));

        Quantity = newQuantity;
    }
}
