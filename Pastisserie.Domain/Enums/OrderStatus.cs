namespace Pastisserie.Domain.Enums;

/// <summary>
/// Estados del pedido en el sistema
/// </summary>
public enum OrderStatus
{
    /// <summary>Esperando confirmación de pago</summary>
    PendientePago = 1,
    
    /// <summary>Pago confirmado, esperando preparación</summary>
    Pagado = 2,
    
    /// <summary>Pago rechazado o fallido</summary>
    PagoRechazado = 3,
    
    /// <summary>En preparación en la pastelería</summary>
    EnPreparacion = 4,
    
    /// <summary>Listo para ser recogido por domiciliario</summary>
    ListoParaEntrega = 5,
    
    /// <summary>En camino hacia el cliente</summary>
    EnCamino = 6,
    
    /// <summary>Entregado exitosamente al cliente</summary>
    Entregado = 7,
    
    /// <summary>No se pudo entregar (cliente no ubicado)</summary>
    NoEntregado = 8,
    
    /// <summary>Reporte generado para entrega fallida</summary>
    ReporteGenerado = 9,
    
    /// <summary>Cerrado después de 3 días de entregado</summary>
    Cerrado = 10,
    
    /// <summary>Cancelado por el cliente o sistema</summary>
    Cancelado = 11
}
