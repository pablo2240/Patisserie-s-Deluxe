using Pastisserie.Domain.Enums;

namespace Pastisserie.Domain.Entities;

/// <summary>
/// Entidad que representa un pedido del cliente.
/// Es el agregado raíz del bounded context de pedidos.
/// </summary>
public class Order
{
    public int Id { get; set; }

    /// <summary>Código único del pedido (PAT-YYYY-XXXXX)</summary>
    public string OrderCode { get; private set; } = string.Empty;

    /// <summary>ID del cliente que realizó el pedido</summary>
    public int ClienteId { get; set; }

    /// <summary>ID del domiciliario asignado (nullable)</summary>
    public int? DomiciliarioId { get; set; }

    /// <summary>Estado actual del pedido</summary>
    public OrderStatus Status { get; private set; }

    /// <summary>Subtotal de los productos</summary>
    public decimal Subtotal { get; private set; }

    /// <summary>Costo de envío calculado</summary>
    public decimal ShippingCost { get; private set; }

    /// <summary>Total del pedido (Subtotal + ShippingCost)</summary>
    public decimal Total { get; private set; }

    /// <summary>Distancia en kilómetros desde la pastelería</summary>
    public decimal DistanceKm { get; private set; }

    /// <summary>Dirección de entrega</summary>
    public string DeliveryAddress { get; private set; } = string.Empty;

    /// <summary>Teléfono de contacto del cliente</summary>
    public string ClientPhone { get; private set; } = string.Empty;

    /// <summary>ID de transacción de Mercado Pago</summary>
    public string? TransactionId { get; private set; }

    /// <summary>URL de pago de Mercado Pago</summary>
    public string? PaymentUrl { get; private set; }

    /// <summary>Notas adicionales del pedido</summary>
    public string? Notes { get; private set; }

    /// <summary>Fecha de creación del pedido</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Fecha de última actualización</summary>
    public DateTime? UpdatedAt { get; private set; }

    // Navegación
    public User? Cliente { get; private set; }
    public User? Domiciliario { get; private set; }
    public ICollection<OrderItem> Items { get; private set; } = new List<OrderItem>();
    public ICollection<OrderStateHistory> StatusHistory { get; private set; } = new List<OrderStateHistory>();
    public Invoice? Invoice { get; private set; }
    public OrderReport? Report { get; private set; }

    // Constructor para EF Core
    private Order() { }

    /// <summary>
    /// Crea un nuevo pedido (estado PendientePago)
    /// </summary>
    public static Order Create(
        int clienteId,
        decimal subtotal,
        decimal shippingCost,
        decimal distanceKm,
        string deliveryAddress,
        string clientPhone,
        string? notes = null)
    {
        if (clienteId <= 0)
            throw new ArgumentException("El ID del cliente es requerido", nameof(clienteId));

        if (string.IsNullOrWhiteSpace(deliveryAddress))
            throw new ArgumentException("La dirección de entrega es requerida", nameof(deliveryAddress));

        var order = new Order
        {
            ClienteId = clienteId,
            Status = OrderStatus.PendientePago,
            Subtotal = subtotal,
            ShippingCost = shippingCost,
            DistanceKm = distanceKm,
            Total = subtotal + shippingCost,
            DeliveryAddress = deliveryAddress.Trim(),
            ClientPhone = clientPhone?.Trim() ?? string.Empty,
            Notes = notes?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        // Generar código de pedido
        order.GenerateOrderCode();

        // Registrar historial inicial
        order.AddStatusHistory(OrderStatus.PendientePago, "Pedido creado");

        return order;
    }

    /// <summary>
    /// Genera el código único del pedido
    /// </summary>
    private void GenerateOrderCode()
    {
        var year = DateTime.UtcNow.Year;
        var random = new Random();
        var sequence = random.Next(1, 99999).ToString("D5");
        OrderCode = $"PAT-{year}-{sequence}";
    }

    /// <summary>
    /// Agrega un item al pedido
    /// </summary>
    public void AddItem(OrderItem item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        // Validar que no exceda el límite por producto
        var existingItem = Items.FirstOrDefault(i => i.ProductId == item.ProductId);
        if (existingItem != null)
        {
            var newQuantity = existingItem.Quantity + item.Quantity;
            if (newQuantity > 10)
                throw new InvalidOperationException($"Máximo 10 unidades por producto. Actualmente tienes {existingItem.Quantity}");
        }

        // Validar que no exceda el límite total
        var totalItems = Items.Sum(i => i.Quantity) + item.Quantity;
        if (totalItems > 20)
            throw new InvalidOperationException("Máximo 20 unidades por pedido");

        if (existingItem != null)
        {
            existingItem.AddQuantity(item.Quantity);
        }
        else
        {
            Items.Add(item);
        }

        RecalculateTotal();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Recalcula el total del pedido
    /// </summary>
    private void RecalculateTotal()
    {
        Subtotal = Items.Sum(i => i.TotalPrice);
        Total = Subtotal + ShippingCost;
    }

    /// <summary>
    /// Establece la información de pago
    /// </summary>
    public void SetPaymentInfo(string transactionId, string paymentUrl)
    {
        if (string.IsNullOrWhiteSpace(transactionId))
            throw new ArgumentException("El ID de transacción es requerido", nameof(transactionId));

        TransactionId = transactionId;
        PaymentUrl = paymentUrl;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Confirma el pago (cambia a Pagado)
    /// </summary>
    public void ConfirmPayment()
    {
        if (Status != OrderStatus.PendientePago)
            throw new InvalidOperationException($"No se puede confirmar pago en estado {Status}");

        ChangeStatus(OrderStatus.Pagado, "Pago confirmado vía Wompi");
    }

    /// <summary>
    /// Rechaza el pago
    /// </summary>
    public void RejectPayment(string reason)
    {
        if (Status != OrderStatus.PendientePago)
            throw new InvalidOperationException($"No se puede rechazar pago en estado {Status}");

        ChangeStatus(OrderStatus.PagoRechazado, reason);
    }

    /// <summary>
    /// Inicia la preparación del pedido (Admin)
    /// </summary>
    public void StartPreparation()
    {
        if (Status != OrderStatus.Pagado)
            throw new InvalidOperationException($"No se puede iniciar preparación en estado {Status}");

        ChangeStatus(OrderStatus.EnPreparacion, "Pedido en preparación");
    }

    /// <summary>
    /// Marca el pedido como listo para entrega (Admin)
    /// </summary>
    public void MarkAsReadyForDelivery()
    {
        if (Status != OrderStatus.EnPreparacion)
            throw new InvalidOperationException($"No se puede marcar como listo en estado {Status}");

        ChangeStatus(OrderStatus.ListoParaEntrega, "Pedido listo para entrega");
    }

    /// <summary>
    /// Asigna un domiciliario al pedido (Admin)
    /// </summary>
    public void AssignDeliveryPerson(int domiciliarioId)
    {
        if (domiciliarioId <= 0)
            throw new ArgumentException("ID de domiciliario inválido", nameof(domiciliarioId));

        if (Status != OrderStatus.ListoParaEntrega)
            throw new InvalidOperationException($"No se puede asignar domiciliario en estado {Status}");

        DomiciliarioId = domiciliarioId;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Marca el pedido como en camino (Domiciliario)
    /// </summary>
    public void StartDelivery()
    {
        if (DomiciliarioId == null)
            throw new InvalidOperationException("El pedido no tiene domiciliario asignado");

        if (Status != OrderStatus.ListoParaEntrega)
            throw new InvalidOperationException($"No se puede iniciar entrega en estado {Status}");

        ChangeStatus(OrderStatus.EnCamino, "Pedido en camino");
    }

    /// <summary>
    /// Marca el pedido como entregado (Domiciliario)
    /// </summary>
    public void MarkAsDelivered()
    {
        if (Status != OrderStatus.EnCamino)
            throw new InvalidOperationException($"No se puede marcar como entregado en estado {Status}");

        ChangeStatus(OrderStatus.Entregado, "Pedido entregado exitosamente");
    }

    /// <summary>
    /// Marca el pedido como no entregado (Domiciliario)
    /// </summary>
    public void MarkAsNotDelivered(string reason)
    {
        if (Status != OrderStatus.EnCamino)
            throw new InvalidOperationException($"No se puede marcar como no entregado en estado {Status}");

        ChangeStatus(OrderStatus.NoEntregado, reason ?? "Cliente no encontrado");
    }

    /// <summary>
    /// Genera un reporte para pedido no entregado (Admin)
    /// </summary>
    public void GenerateReport()
    {
        if (Status != OrderStatus.NoEntregado)
            throw new InvalidOperationException($"No se puede generar reporte en estado {Status}");

        ChangeStatus(OrderStatus.ReporteGenerado, "Reporte generado para gestión");
    }

    /// <summary>
    /// Cierra el pedido (después de 3 días de entregado)
    /// </summary>
    public void Close()
    {
        if (Status != OrderStatus.Entregado)
            throw new InvalidOperationException($"No se puede cerrar en estado {Status}");

        ChangeStatus(OrderStatus.Cerrado, "Pedido cerrado automáticamente");
    }

    /// <summary>
    /// Cancela el pedido
    /// </summary>
    public void Cancel(string reason)
    {
        // Solo se puede cancelar en estados iniciales
        if (Status != OrderStatus.PendientePago && Status != OrderStatus.Pagado)
            throw new InvalidOperationException($"No se puede cancelar en estado {Status}");

        ChangeStatus(OrderStatus.Cancelado, reason);
    }

    /// <summary>
    /// Cambia el estado del pedido y registra el historial
    /// </summary>
    private void ChangeStatus(OrderStatus newStatus, string reason)
    {
        Status = newStatus;
        AddStatusHistory(newStatus, reason);
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Agrega un registro al historial de estados
    /// </summary>
    private void AddStatusHistory(OrderStatus status, string reason)
    {
        StatusHistory.Add(OrderStateHistory.Create(Id, status, reason));
    }

    /// <summary>
    /// Verifica si el pedido está en un estado específico
    /// </summary>
    public bool IsInStatus(OrderStatus status) => Status == status;

    /// <summary>
    /// Verifica si el pedido puede cambiar a un nuevo estado
    /// </summary>
    public bool CanTransitionTo(OrderStatus newStatus)
    {
        return (Status, newStatus) switch
        {
            (OrderStatus.PendientePago, OrderStatus.Pagado) => true,
            (OrderStatus.PendientePago, OrderStatus.PagoRechazado) => true,
            (OrderStatus.Pagado, OrderStatus.EnPreparacion) => true,
            (OrderStatus.EnPreparacion, OrderStatus.ListoParaEntrega) => true,
            (OrderStatus.ListoParaEntrega, OrderStatus.EnCamino) => true,
            (OrderStatus.EnCamino, OrderStatus.Entregado) => true,
            (OrderStatus.EnCamino, OrderStatus.NoEntregado) => true,
            (OrderStatus.NoEntregado, OrderStatus.ReporteGenerado) => true,
            (OrderStatus.Entregado, OrderStatus.Cerrado) => true,
            (OrderStatus.PendientePago or OrderStatus.Pagado, OrderStatus.Cancelado) => true,
            _ => false
        };
    }
}
