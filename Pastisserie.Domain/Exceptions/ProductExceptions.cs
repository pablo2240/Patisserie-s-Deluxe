namespace Pastisserie.Domain.Exceptions;

/// <summary>
/// Excepción lanzada cuando un producto no se encuentra
/// </summary>
public class ProductNotFoundException : DomainException
{
    public int ProductId { get; }

    public ProductNotFoundException(int productId) 
        : base("PRODUCT_NOT_FOUND", $"Producto con ID {productId} no encontrado")
    {
        ProductId = productId;
    }
}

/// <summary>
/// Excepción lanzada cuando no hay suficiente inventario
/// </summary>
public class InsufficientInventoryException : DomainException
{
    public int ProductId { get; }
    public int RequestedQuantity { get; }
    public int AvailableQuantity { get; }

    public InsufficientInventoryException(int productId, int requestedQuantity, int availableQuantity)
        : base("INSUFFICIENT_INVENTORY", $"Stock insuficiente. Solicitado: {requestedQuantity}, Disponible: {availableQuantity}")
    {
        ProductId = productId;
        RequestedQuantity = requestedQuantity;
        AvailableQuantity = availableQuantity;
    }
}

/// <summary>
/// Excepción cuando el producto está inactivo
/// </summary>
public class ProductNotAvailableException : DomainException
{
    public int ProductId { get; }

    public ProductNotAvailableException(int productId)
        : base("PRODUCT_NOT_AVAILABLE", $"El producto con ID {productId} no está disponible actualmente")
    {
        ProductId = productId;
    }
}
