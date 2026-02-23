using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Pastisserie.Application.Interfaces;

namespace Pastisserie.Infrastructure.Services;

/// <summary>
/// Implementación del servicio de MercadoPago usando HTTP puro (sin SDK)
/// Modo prueba (sandbox) cuando no hay credenciales configuradas
/// CUMPLIMIENTO PCI-DSS: No almacenar tokens de tarjetas en la base de datos
/// </summary>
public class MercadoPagoService : IPaymentGatewayService
{
    private readonly ILogger<MercadoPagoService> _logger;
    private readonly HttpClient _httpClient;
    private readonly string _accessToken;
    private readonly string _baseUrl;
    private readonly string _callbackUrl;
    private readonly bool _sandboxMode;
    private readonly bool _isConfigured;

    // Configuración de serialización JSON
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNameCaseInsensitive = true
    };

    public MercadoPagoService(ILogger<MercadoPagoService> logger, IConfiguration configuration)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        // Cargar configuración de appsettings
        _accessToken = configuration["MercadoPago:AccessToken"] ?? string.Empty;
        _callbackUrl = configuration["MercadoPago:CallbackUrl"] ?? string.Empty;
        _sandboxMode = configuration.GetValue<bool>("MercadoPago:SandboxMode", true);
        _isConfigured = !string.IsNullOrWhiteSpace(_accessToken);

        // Configurar HttpClient
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        if (_isConfigured)
        {
            _baseUrl = _sandboxMode
                ? "https://api.mercadopago.com/v1"
                : "https://api.mercadopago.com/v1";

            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessToken}");

            _logger.LogInformation("MercadoPago configurado en modo {Mode}", _sandboxMode ? "Sandbox" : "Producción");
        }
        else
        {
            _baseUrl = "https://api.mercadopago.com/v1";
            _logger.LogWarning("MercadoPago no está configurado. Usando modo de prueba (mock).");
        }
    }

    /// <inheritdoc/>
    public async Task<PaymentTransactionResult> CreateTransactionAsync(decimal amount, string currency, string reference)
    {
        _logger.LogInformation("Creando transacción para {Reference} por monto {Amount} {Currency}", reference, amount, currency);

        if (!_isConfigured || _sandboxMode)
        {
            // Modo de prueba sin configuración real
            return CreateMockTransactionResult(amount, reference);
        }

        try
        {
            var paymentRequest = new
            {
                transaction_amount = amount,
                description = $"Pedido {reference}",
                payment_method_id = "QR",
                external_reference = reference,
                notification_url = _callbackUrl,
                metadata = new { order_reference = reference }
            };

            var json = JsonSerializer.Serialize(paymentRequest, JsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_baseUrl}/payments", content);

            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                var paymentResponse = JsonSerializer.Deserialize<JsonElement>(responseJson, JsonOptions);

                var paymentId = paymentResponse.GetProperty("id").GetInt64();
                var paymentUrl = paymentResponse.TryGetProperty("point_of_interaction", out var poi) &&
                                poi.TryGetProperty("transaction_data", out var td) &&
                                td.TryGetProperty("ticket_url", out var url)
                    ? url.GetString() : null;

                _logger.LogInformation("Transacción creada exitosamente. PaymentId: {PaymentId}", paymentId);

                return new PaymentTransactionResult
                {
                    Success = true,
                    TransactionId = paymentId.ToString(),
                    PaymentUrl = paymentUrl ?? $"https://mercadopago.com/payment/{paymentId}",
                    Message = "Pago creado exitosamente"
                };
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            _logger.LogError("Error al crear transacción: {Error}", errorContent);

            return new PaymentTransactionResult
            {
                Success = false,
                Message = $"Error HTTP: {response.StatusCode}"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Excepción al crear transacción para {Reference}", reference);

            return new PaymentTransactionResult
            {
                Success = false,
                Message = ex.Message
            };
        }
    }

    /// <inheritdoc/>
    public async Task<PaymentStatusResult> GetTransactionStatusAsync(string transactionId)
    {
        _logger.LogInformation("Consultando estado de la transacción {TransactionId}", transactionId);

        if (!_isConfigured || _sandboxMode)
        {
            return new PaymentStatusResult
            {
                Success = true,
                Status = "approved",
                Amount = 0,
                Message = "Mock transaction status"
            };
        }

        try
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/payments/{transactionId}");

            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                var paymentResponse = JsonSerializer.Deserialize<JsonElement>(responseJson, JsonOptions);

                var status = paymentResponse.GetProperty("status").GetString() ?? "unknown";
                var amount = paymentResponse.TryGetProperty("transaction_amount", out var ta)
                    ? ta.GetDecimal() : 0;

                return new PaymentStatusResult
                {
                    Success = true,
                    Status = status,
                    Amount = amount,
                    Message = "Estado consultado exitosamente"
                };
            }

            return new PaymentStatusResult
            {
                Success = false,
                Status = "not_found",
                Message = $"Error HTTP: {response.StatusCode}"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar estado de {TransactionId}", transactionId);
            return new PaymentStatusResult
            {
                Success = false,
                Status = "error",
                Message = ex.Message
            };
        }
    }

    /// <inheritdoc/>
    public async Task<bool> ProcessWebhookAsync(string payload, string signature)
    {
        _logger.LogInformation("Procesando webhook");

        if (!_isConfigured || _sandboxMode)
        {
            _logger.LogWarning("Webhook procesado en modo mock");
            return true;
        }

        try
        {
            // En una implementación real, verificaríamos la firma
            var content = new StringContent(payload, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/payments/webhook", content);

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al procesar webhook");
            return false;
        }
    }

    /// <inheritdoc/>
    public async Task<PaymentTransactionResult> CreateDirectPaymentAsync(DirectPaymentRequest request)
    {
        _logger.LogInformation("Creando pago directo para {Reference} por monto {Amount}",
            request.ExternalReference, request.TransactionAmount);

        if (!_isConfigured || _sandboxMode)
        {
            // Modo de prueba sin configuración real
            return CreateMockDirectPaymentResult(request);
        }

        try
        {
            // Construir el request para Mercado Pago
            var paymentData = new
            {
                transaction_amount = request.TransactionAmount,
                description = request.Description,
                payment_method_id = request.PaymentMethodId,
                token = request.Token,
                issuer_id = request.IssuerId,
                payer = new
                {
                    email = request.Payer?.Email,
                    first_name = request.Payer?.FirstName,
                    last_name = request.Payer?.LastName,
                    identification = request.Payer?.Identification != null
                        ? new
                        {
                            type = request.Payer.Identification.Type,
                            number = request.Payer.Identification.Number
                        }
                        : null
                },
                external_reference = request.ExternalReference,
                notification_url = request.NotificationUrl ?? _callbackUrl,
                metadata = new
                {
                    order_reference = request.ExternalReference
                }
            };

            var json = JsonSerializer.Serialize(paymentData, JsonOptions);
            _logger.LogDebug("Request de pago: {Request}", json);

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/payments", content);

            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var paymentResponse = JsonSerializer.Deserialize<JsonElement>(responseContent, JsonOptions);

                var paymentId = paymentResponse.GetProperty("id").GetInt64();
                var status = paymentResponse.GetProperty("status").GetString() ?? "pending";
                var statusDetail = paymentResponse.TryGetProperty("status_detail", out var sd)
                    ? sd.GetString() : null;

                _logger.LogInformation("Pago directo creado. PaymentId: {PaymentId}, Status: {Status}",
                    paymentId, status);

                // IMPORTANTE: NO guardar el token en la base de datos - Solo guardar ID de transacción y estado
                var success = status == "approved";

                return new PaymentTransactionResult
                {
                    Success = success,
                    TransactionId = paymentId.ToString(),
                    PaymentUrl = success
                        ? $"https://mercadopago.com/payment/{paymentId}"
                        : null,
                    Message = GetPaymentStatusMessage(status, statusDetail)
                };
            }

            _logger.LogError("Error al crear pago directo: {Error}", responseContent);

            // Intentar parsear el error de Mercado Pago
            var errorResponse = JsonSerializer.Deserialize<JsonElement>(responseContent, JsonOptions);
            var errorMessage = "Error al procesar el pago";

            if (errorResponse.TryGetProperty("error", out var errorElement))
            {
                errorMessage = errorElement.GetProperty("message").GetString() ?? errorMessage;
            }
            else if (errorResponse.TryGetProperty("cause", out var causeElement) && causeElement.ValueKind == JsonValueKind.Array)
            {
                var firstCause = causeElement.EnumerateArray().FirstOrDefault();
                if (firstCause.ValueKind == JsonValueKind.Object)
                {
                    errorMessage = firstCause.TryGetProperty("description", out var desc)
                        ? desc.GetString() ?? errorMessage
                        : errorMessage;
                }
            }

            return new PaymentTransactionResult
            {
                Success = false,
                Message = errorMessage
            };
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Error de serialización al crear pago directo");
            return new PaymentTransactionResult
            {
                Success = false,
                Message = "Error al procesar la respuesta del pago"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Excepción al crear pago directo para {Reference}", request.ExternalReference);
            return new PaymentTransactionResult
            {
                Success = false,
                Message = ex.Message
            };
        }
    }

    /// <inheritdoc/>
    public async Task<MercadoPagoPaymentDetail?> GetPaymentDetailAsync(string paymentId)
    {
        _logger.LogInformation("Obteniendo detalle del pago {PaymentId}", paymentId);

        if (!_isConfigured || _sandboxMode)
        {
            return CreateMockPaymentDetail(paymentId);
        }

        try
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/payments/{paymentId}");

            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                var paymentResponse = JsonSerializer.Deserialize<JsonElement>(responseJson, JsonOptions);

                return new MercadoPagoPaymentDetail
                {
                    Id = paymentResponse.GetProperty("id").GetInt64(),
                    Status = paymentResponse.GetProperty("status").GetString() ?? "unknown",
                    StatusDetail = paymentResponse.TryGetProperty("status_detail", out var sd)
                        ? sd.GetString() ?? string.Empty : string.Empty,
                    TransactionAmount = paymentResponse.GetProperty("transaction_amount").GetDecimal(),
                    AmountRefunded = paymentResponse.TryGetProperty("amount_refunded", out var ar)
                        ? ar.GetDecimal() : null,
                    PaymentMethodId = paymentResponse.TryGetProperty("payment_method_id", out var pm)
                        ? pm.GetString() : null,
                    ExternalReference = paymentResponse.TryGetProperty("external_reference", out var er)
                        ? er.GetString() : null,
                    DateCreated = paymentResponse.GetProperty("date_created").GetDateTime(),
                    DateApproved = paymentResponse.TryGetProperty("date_approved", out var da)
                        ? da.GetDateTime() : null,
                    DateLastUpdated = paymentResponse.TryGetProperty("date_last_updated", out var dlu)
                        ? dlu.GetDateTime() : null
                };
            }

            _logger.LogWarning("No se pudo obtener detalle del pago {PaymentId}", paymentId);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener detalle del pago {PaymentId}", paymentId);
            return null;
        }
    }

    /// <summary>
    /// Crea un resultado simulado para pruebas
    /// </summary>
    private PaymentTransactionResult CreateMockTransactionResult(decimal amount, string reference)
    {
        var mockTransactionId = $"MOCK_{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid():N}".Substring(0, 24);

        _logger.LogWarning(
            "MercadoPago no configurado. Generando transacción simulada para {Reference}. TransactionId: {TransactionId}",
            reference, mockTransactionId);

        return new PaymentTransactionResult
        {
            Success = true,
            TransactionId = mockTransactionId,
            PaymentUrl = $"https://mercadopago.com/mock/payment/{mockTransactionId}",
            Message = "Transacción simulada - MercadoPago no configurado"
        };
    }

    /// <summary>
    /// Crea un resultado simulado para pago directo en modo test
    /// </summary>
    private PaymentTransactionResult CreateMockDirectPaymentResult(DirectPaymentRequest request)
    {
        var mockTransactionId = $"MOCK_{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid():N}".Substring(0, 24);

        _logger.LogWarning(
            "MercadoPago no configurado. Generando pago directo simulado para {Reference}. TransactionId: {TransactionId}",
            request.ExternalReference, mockTransactionId);

        return new PaymentTransactionResult
        {
            Success = true,
            TransactionId = mockTransactionId,
            PaymentUrl = $"https://mercadopago.com/mock/payment/{mockTransactionId}",
            Message = "Pago directo simulado - Modo sandbox"
        };
    }

    /// <summary>
    /// Crea detalle de pago simulado
    /// </summary>
    private MercadoPagoPaymentDetail CreateMockPaymentDetail(string paymentId)
    {
        return new MercadoPagoPaymentDetail
        {
            Id = long.TryParse(paymentId.Replace("MOCK_", ""), out var id) ? id : new Random().Next(1000000, 9999999),
            Status = "approved",
            StatusDetail = "accredited",
            TransactionAmount = 0,
            AmountRefunded = 0,
            PaymentMethodId = "mock",
            ExternalReference = "MOCK_ORDER",
            DateCreated = DateTime.UtcNow,
            DateApproved = DateTime.UtcNow,
            DateLastUpdated = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Obtiene el mensaje de estado legible para el usuario
    /// </summary>
    private static string GetPaymentStatusMessage(string status, string? statusDetail)
    {
        return (status, statusDetail) switch
        {
            ("approved", _) => "Pago aprobado exitosamente",
            ("pending", _) => "Pago pendiente de confirmación",
            ("in_process", _) => "Pago en proceso de validación",
            ("rejected", "insufficient_amount") => "Monto insuficiente para realizar el pago",
            ("rejected", "invalid_eshopper_club") => "Datos del tarjeta habiente inválidos",
            ("rejected", _) => "Pago rechazado. Por favor verifique los datos e intente nuevamente",
            ("refunded", _) => "Pago reembolsado",
            ("cancelled", _) => "Pago cancelado",
            _ => $"Estado del pago: {status}"
        };
    }
}
