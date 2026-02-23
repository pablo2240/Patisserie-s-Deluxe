namespace Pastisserie.Domain.Enums;

/// <summary>
/// Tipos de resolución para reportes de entrega fallida
/// </summary>
public enum ResolutionType
{
    /// <summary>Devolución de dinero en efectivo al cliente</summary>
    DevolucionPago = 1,
    
    /// <summary>Devolución del producto y reprogramación de entrega</summary>
    DevolucionCompra = 2
}
