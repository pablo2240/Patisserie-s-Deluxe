using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pastisserie.Application.DTOs.Requests;
using Pastisserie.Application.DTOs.Responses;
using Pastisserie.Application.Interfaces;
using Pastisserie.Domain.Enums;
using Pastisserie.Domain.Interfaces;

namespace Pastisserie.API.Controllers;

/// <summary>
/// Controlador para la gestión de pagos con Mercado Pago
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentGatewayService _paymentGateway;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IConfiguration _configuration;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(
        IPaymentGatewayService paymentGateway,
        IPaymentRepository paymentRepository,
        IOrderRepository orderRepository,
        IConfiguration configuration,
        ILogger<PaymentsController> logger)
    {
        _paymentGateway = paymentGateway;
        _paymentRepository = paymentRepository;
        _orderRepository = orderRepository;
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// Crea un nuevo pago en Mercado Pago para una orden existente
    /// </summary>
    /// <param name="request">Datos del pago</param>
    /// <returns>Resultado del pago creado</returns>
    /// <response code="201">Pago creado exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    /// <response code="404">Orden no encontrada</response>
    /// <response code="409">Ya existe un pago para esta orden</response>
    [HttpPost]
    [ProducesResponseType(typeof(PaymentOperationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(PaymentOperationResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(PaymentOperationResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(PaymentOperationResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentRequest request)
    {
        try
        {
            // Validar datos requeridos
            if (request.OrderId <= 0)
            {
                return BadRequest(new PaymentOperationResponse
                {
                    Success = false,
                    Message = "El ID de orden es requerido"
                });
            }

            if (request.Amount <= 0)
            {
                return BadRequest(new PaymentOperationResponse
                {
                    Success = false,
                    Message = "El monto debe ser mayor a cero"
                });
            }

            // Verificar que la orden existe
            var order = await _orderRepository.GetByIdAsync(request.OrderId);
            if (order == null)
            {
                return NotFound(new PaymentOperationResponse
                {
                    Success = false,
                    Message = "Orden no encontrada"
                });
            }

            // Verificar que no existe ya un pago para esta orden
            var existingPayment = await _paymentRepository.GetByOrderIdAsync(request.OrderId);
            if (existingPayment != null && existingPayment.Status == PaymentStatus.Pending)
            {
                return Conflict(new PaymentOperationResponse
                {
                    Success = false,
                    Message = "Ya existe un pago pendiente para esta orden"
                });
            }

            // Preparar datos para Mercado Pago
            var currency = request.Currency?.ToUpperInvariant() ?? "COP";
            var reference = order.OrderCode;
            var description = request.Description ?? $"Pago orden {reference}";

            // Obtener URL de notificación
            var notificationUrl = _configuration["MercadoPago:WebhookUrl"];

            // Crear el pago en Mercado Pago
            var paymentResult = await _paymentGateway.CreateTransactionAsync(
                request.Amount,
                currency,
                reference);

            if (!paymentResult.Success)
            {
                _logger.LogError("Error al crear pago en Mercado Pago: {Message}", paymentResult.Message);
                return BadRequest(new PaymentOperationResponse
                {
                    Success = false,
                    Message = "Error al procesar el pago: " + paymentResult.Message
                });
            }

            // IMPORTANTE: Solo guardar TransactionId y Status - NO guardar tokens
            // CUMPLIMIENTO PCI-DSS
            var payment = Domain.Entities.Payment.Create(
                request.OrderId,
                request.Amount,
                currency,
                paymentResult.TransactionId!);

            // Guardar el pago en la base de datos
            await _paymentRepository.AddAsync(payment);

            // Actualizar la orden con el ID de transacción
            order.SetPaymentInfo(paymentResult.TransactionId!, paymentResult.PaymentUrl ?? string.Empty);
            await _orderRepository.UpdateAsync(order);

            _logger.LogInformation(
                "Pago creado exitosamente. OrderId: {OrderId}, TransactionId: {TransactionId}",
                request.OrderId, paymentResult.TransactionId);

            return CreatedAtAction(nameof(GetPaymentByOrder), new { orderId = request.OrderId }, new PaymentOperationResponse
            {
                Success = true,
                PaymentId = payment.Id,
                TransactionId = paymentResult.TransactionId,
                PaymentUrl = paymentResult.PaymentUrl,
                Status = payment.Status,
                Message = "Pago creado exitosamente"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear pago para orden {OrderId}", request.OrderId);
            return StatusCode(500, new PaymentOperationResponse
            {
                Success = false,
                Message = "Error al crear el pago"
            });
        }
    }

    /// <summary>
    /// Obtiene el pago asociado a una orden
    /// </summary>
    /// <param name="orderId">ID de la orden</param>
    /// <returns>Detalles del pago</returns>
    /// <response code="200">Pago encontrado</response>
    /// <response code="404">Pago no encontrado</response>
    [HttpGet("order/{orderId}")]
    [ProducesResponseType(typeof(PaymentDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PaymentOperationResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPaymentByOrder(int orderId)
    {
        try
        {
            var payment = await _paymentRepository.GetByOrderIdAsync(orderId);

            if (payment == null)
            {
                return NotFound(new PaymentOperationResponse
                {
                    Success = false,
                    Message = "Pago no encontrado para esta orden"
                });
            }

            return Ok(MapToPaymentDetailResponse(payment));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener pago para orden {OrderId}", orderId);
            return StatusCode(500, new PaymentOperationResponse
            {
                Success = false,
                Message = "Error al obtener el pago"
            });
        }
    }

    /// <summary>
    /// Obtiene un pago por su ID
    /// </summary>
    /// <param name="id">ID del pago</param>
    /// <returns>Detalles del pago</returns>
    /// <response code="200">Pago encontrado</response>
    /// <response code="404">Pago no encontrado</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PaymentDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PaymentOperationResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPaymentById(int id)
    {
        try
        {
            var payment = await _paymentRepository.GetByIdAsync(id);

            if (payment == null)
            {
                return NotFound(new PaymentOperationResponse
                {
                    Success = false,
                    Message = "Pago no encontrado"
                });
            }

            return Ok(MapToPaymentDetailResponse(payment));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener pago {PaymentId}", id);
            return StatusCode(500, new PaymentOperationResponse
            {
                Success = false,
                Message = "Error al obtener el pago"
            });
        }
    }

    /// <summary>
    /// Consulta el estado de un pago en Mercado Pago
    /// </summary>
    /// <param name="paymentId">ID del pago</param>
    /// <returns>Estado actualizado del pago</returns>
    /// <response code="200">Estado obtenido exitosamente</response>
    /// <response code="404">Pago no encontrado</response>
    [HttpGet("{paymentId}/status")]
    [ProducesResponseType(typeof(PaymentStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PaymentOperationResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPaymentStatus(int paymentId)
    {
        try
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId);

            if (payment == null)
            {
                return NotFound(new PaymentOperationResponse
                {
                    Success = false,
                    Message = "Pago no encontrado"
                });
            }

            // Consultar estado en Mercado Pago
            var statusResult = await _paymentGateway.GetTransactionStatusAsync(payment.TransactionId);

            if (!statusResult.Success)
            {
                return Ok(new PaymentStatusResponse
                {
                    Success = true,
                    TransactionId = payment.TransactionId,
                    Status = payment.Status,
                    Amount = payment.Amount,
                    Message = "Estado local: " + payment.StatusMessage
                });
            }

            // Actualizar el estado local si hay cambios
            var newStatus = MapMercadoPagoStatus(statusResult.Status);
            if (newStatus != payment.Status)
            {
                payment.UpdateStatus(newStatus, $"Estado actualizado desde MP: {statusResult.Status}");
                await _paymentRepository.UpdateAsync(payment);

                // Si el pago fue aprobado, actualizar la orden
                if (newStatus == PaymentStatus.Approved)
                {
                    var order = await _orderRepository.GetByIdAsync(payment.OrderId);
                    if (order != null)
                    {
                        order.ConfirmPayment();
                        await _orderRepository.UpdateAsync(order);
                    }
                }
            }

            return Ok(new PaymentStatusResponse
            {
                Success = true,
                TransactionId = payment.TransactionId,
                MercadoPagoStatus = statusResult.Status,
                Status = payment.Status,
                Amount = statusResult.Amount > 0 ? statusResult.Amount : payment.Amount,
                Message = "Estado consultado exitosamente"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar estado del pago {PaymentId}", paymentId);
            return StatusCode(500, new PaymentStatusResponse
            {
                Success = false,
                Message = "Error al consultar el estado del pago"
            });
        }
    }

    /// <summary>
    /// Procesa el webhook de Mercado Pago para actualizaciones de pago
    /// </summary>
    /// <returns>Resultado del procesamiento</returns>
    /// <response code="200">Webhook procesado exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    [HttpPost("webhook")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(WebhookResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(WebhookResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ProcessWebhook()
    {
        try
        {
            // Leer el body del request
            using var reader = new StreamReader(Request.Body);
            var payload = await reader.ReadToEndAsync();

            if (string.IsNullOrEmpty(payload))
            {
                return BadRequest(new WebhookResponse
                {
                    Success = false,
                    Message = "Payload vacío"
                });
            }

            // Obtener headers
            var signature = Request.Headers["X-Signature"].FirstOrDefault() ?? string.Empty;
            var resourceId = Request.Headers["X-Resource-Id"].FirstOrDefault();

            _logger.LogInformation(
                "Webhook recibido. ResourceId: {ResourceId}, Signature: {HasSignature}",
                resourceId, !string.IsNullOrEmpty(signature));

            // Procesar el webhook
            var processed = await _paymentGateway.ProcessWebhookAsync(payload, signature);

            if (!processed)
            {
                return BadRequest(new WebhookResponse
                {
                    Success = false,
                    Message = "Error al procesar webhook"
                });
            }

            // Intentar extraer información del pago del payload
            // El formato típico del webhook de Mercado Pago contiene: type, data.id
            try
            {
                var webhookData = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(payload);
                
                if (webhookData.TryGetProperty("type", out var typeElement))
                {
                    var type = typeElement.GetString();
                    
                    if (type == "payment" && webhookData.TryGetProperty("data", out var dataElement) 
                        && dataElement.TryGetProperty("id", out var idElement))
                    {
                        var paymentIdMp = idElement.GetInt64();
                        
                        // Buscar el pago en nuestra base de datos
                        var payment = await _paymentRepository.GetByTransactionIdAsync(paymentIdMp.ToString());
                        
                        if (payment != null)
                        {
                            // Obtener detalles actualizados de Mercado Pago
                            var details = await _paymentGateway.GetPaymentDetailAsync(paymentIdMp.ToString());
                            
                            if (details != null)
                            {
                                var newStatus = MapMercadoPagoStatus(details.Status);
                                
                                if (newStatus != payment.Status && payment.CanTransitionTo(newStatus))
                                {
                                    payment.UpdateStatus(newStatus, $"Actualizado por webhook: {details.StatusDetail}");
                                    await _paymentRepository.UpdateAsync(payment);

                                    // Si el pago fue aprobado, actualizar la orden
                                    if (newStatus == PaymentStatus.Approved)
                                    {
                                        var order = await _orderRepository.GetByIdAsync(payment.OrderId);
                                        if (order != null)
                                        {
                                            order.ConfirmPayment();
                                            await _orderRepository.UpdateAsync(order);
                                            
                                            _logger.LogInformation(
                                                "Orden {OrderId} confirmada automáticamente por webhook",
                                                order.Id);
                                        }
                                    }

                                    return Ok(new WebhookResponse
                                    {
                                        Success = true,
                                        Message = "Pago actualizado por webhook",
                                        PaymentId = payment.Id,
                                        NewStatus = newStatus
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error al procesar datos del webhook");
                // No fallar el webhook por error de parsing
            }

            return Ok(new WebhookResponse
            {
                Success = true,
                Message = "Webhook procesado"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al procesar webhook");
            return StatusCode(500, new WebhookResponse
            {
                Success = false,
                Message = "Error interno al procesar webhook"
            });
        }
    }

    /// <summary>
    /// Confirma manualmente un pago (para casos de prueba o recovery)
    /// </summary>
    /// <param name="request">Datos de confirmación</param>
    /// <returns>Resultado de la confirmación</returns>
    /// <response code="200">Pago confirmado</response>
    /// <response code="400">Error en la confirmación</response>
    [HttpPost("confirm")]
    [ProducesResponseType(typeof(PaymentOperationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PaymentOperationResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ConfirmPayment([FromBody] ConfirmPaymentByIdRequest request)
    {
        try
        {
            var payment = await _paymentRepository.GetByIdAsync(request.PaymentId);

            if (payment == null)
            {
                return BadRequest(new PaymentOperationResponse
                {
                    Success = false,
                    Message = "Pago no encontrado"
                });
            }

            if (payment.TransactionId != request.TransactionId)
            {
                return BadRequest(new PaymentOperationResponse
                {
                    Success = false,
                    Message = "El ID de transacción no coincide"
                });
            }

            // Actualizar estado
            payment.Approve("Confirmación manual");
            await _paymentRepository.UpdateAsync(payment);

            // Actualizar orden
            var order = await _orderRepository.GetByIdAsync(payment.OrderId);
            if (order != null)
            {
                order.ConfirmPayment();
                await _orderRepository.UpdateAsync(order);
            }

            _logger.LogInformation(
                "Pago confirmado manualmente. PaymentId: {PaymentId}, TransactionId: {TransactionId}",
                request.PaymentId, request.TransactionId);

            return Ok(new PaymentOperationResponse
            {
                Success = true,
                PaymentId = payment.Id,
                TransactionId = payment.TransactionId,
                Status = payment.Status,
                Message = "Pago confirmado exitosamente"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al confirmar pago {PaymentId}", request.PaymentId);
            return StatusCode(500, new PaymentOperationResponse
            {
                Success = false,
                Message = "Error al confirmar el pago"
            });
        }
    }

    #region Private Methods

    /// <summary>
    /// Mapea el estado de Mercado Pago al estado interno
    /// </summary>
    private static PaymentStatus MapMercadoPagoStatus(string mercadoPagoStatus)
    {
        return mercadoPagoStatus?.ToLowerInvariant() switch
        {
            "approved" => PaymentStatus.Approved,
            "pending" => PaymentStatus.Pending,
            "in_process" => PaymentStatus.Pending,
            "in_mediation" => PaymentStatus.Pending,
            "rejected" => PaymentStatus.Rejected,
            "cancelled" => PaymentStatus.Rejected,
            "refunded" => PaymentStatus.Refunded,
            "charged_back" => PaymentStatus.Refunded,
            _ => PaymentStatus.Pending
        };
    }

    /// <summary>
    /// Mapea la entidad Payment a PaymentDetailResponse
    /// </summary>
    private static PaymentDetailResponse MapToPaymentDetailResponse(Domain.Entities.Payment payment)
    {
        return new PaymentDetailResponse
        {
            Id = payment.Id,
            OrderId = payment.OrderId,
            OrderCode = payment.Order?.OrderCode,
            TransactionId = payment.TransactionId,
            Status = payment.Status,
            StatusMessage = payment.StatusMessage,
            Amount = payment.Amount,
            Currency = payment.Currency,
            CreatedAt = payment.CreatedAt,
            UpdatedAt = payment.UpdatedAt
        };
    }

    #endregion
}
