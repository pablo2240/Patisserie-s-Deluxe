namespace Pastisserie.Domain.Enums;

/// <summary>
/// Estados de reporte de entrega fallida
/// </summary>
public enum ReportStatus
{
    /// <summary>Reporte pendiente de resolución</summary>
    Pendiente = 1,
    
    /// <summary>Reporte resuelto por el administrador</summary>
    Resuelto = 2,
    
    /// <summary>Reporte expirado (3 días sin resolución)</summary>
    Expirado = 3
}
