using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Http.Json;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using Polly.Timeout;

namespace Pastisserie.Infrastructure.Services;

/// <summary>
/// Interfaz para el servicio de HTTP genérico con resiliencia
/// </summary>
public interface IHttpClientService
{
    /// <summary>
    /// Realiza una solicitud GET
    /// </summary>
    Task<HttpServiceResponse<TResponse>> GetAsync<TResponse>(string url, Dictionary<string, string>? headers = null);

    /// <summary>
    /// Realiza una solicitud POST
    /// </summary>
    Task<HttpServiceResponse<TResponse>> PostAsync<TRequest, TResponse>(string url, TRequest data, Dictionary<string, string>? headers = null);

    /// <summary>
    /// Realiza una solicitud PUT
    /// </summary>
    Task<HttpServiceResponse<TResponse>> PutAsync<TRequest, TResponse>(string url, TRequest data, Dictionary<string, string>? headers = null);

    /// <summary>
    /// Realiza una solicitud DELETE
    /// </summary>
    Task<HttpServiceResponse<TResponse>> DeleteAsync<TResponse>(string url, Dictionary<string, string>? headers = null);
}

/// <summary>
/// Respuesta genérica del servicio HTTP
/// </summary>
public class HttpServiceResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? ErrorMessage { get; set; }
    public HttpStatusCode? StatusCode { get; set; }
}

/// <summary>
/// Implementación de HttpClient con Polly para resiliencia
/// </summary>
public class HttpClientService : IHttpClientService
{
    private readonly ILogger<HttpClientService> _logger;
    private readonly HttpClient _httpClient;
    private readonly ResiliencePipeline<HttpResponseMessage> _resiliencePipeline;
    private readonly bool _enableResilience;

    public HttpClientService(ILogger<HttpClientService> logger, IConfiguration configuration)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        
        _enableResilience = configuration.GetValue<bool>("HttpClient:EnableResilience", true);
        var baseUrl = configuration["HttpClient:BaseUrl"] ?? string.Empty;
        var timeoutSeconds = configuration.GetValue<int>("HttpClient:TimeoutSeconds", 30);

        // Configurar HttpClient
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(timeoutSeconds)
        };

        if (!string.IsNullOrEmpty(baseUrl))
        {
            _httpClient.BaseAddress = new Uri(baseUrl);
        }

        // Configurar pipeline de resiliencia con Polly
        _resiliencePipeline = BuildResiliencePipeline();
    }

    /// <summary>
    /// Construye el pipeline de resiliencia
    /// </summary>
    private ResiliencePipeline<HttpResponseMessage> BuildResiliencePipeline()
    {
        var builder = new ResiliencePipelineBuilder<HttpResponseMessage>();

        if (_enableResilience)
        {
            // Timeout
            builder.AddTimeout(new TimeoutStrategyOptions
            {
                Timeout = TimeSpan.FromSeconds(30)
            });

            // Retry con backoff exponencial
            builder.AddRetry(new RetryStrategyOptions<HttpResponseMessage>
            {
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromSeconds(1),
                BackoffType = DelayBackoffType.Exponential,
                ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
                    .Handle<HttpRequestException>()
                    .Handle<TaskCanceledException>()
                    .HandleResult(r => r.StatusCode == HttpStatusCode.ServiceUnavailable || 
                                     r.StatusCode == HttpStatusCode.GatewayTimeout ||
                                     r.StatusCode == HttpStatusCode.RequestTimeout),
                OnRetry = args =>
                {
                    _logger.LogWarning(
                        "Reintento {AttemptNumber} después de {Delay}ms debido a {Outcome}",
                        args.AttemptNumber,
                        args.RetryDelay.TotalMilliseconds,
                        args.Outcome.Exception?.Message ?? args.Outcome.Result?.StatusCode.ToString());
                    return ValueTask.CompletedTask;
                }
            });

            // Circuit Breaker
            builder.AddCircuitBreaker(new CircuitBreakerStrategyOptions<HttpResponseMessage>
            {
                FailureRatio = 0.5,
                MinimumThroughput = 5,
                SamplingDuration = TimeSpan.FromSeconds(30),
                BreakDuration = TimeSpan.FromSeconds(30),
                ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
                    .Handle<HttpRequestException>()
                    .Handle<TaskCanceledException>()
                    .HandleResult(r => r.StatusCode == HttpStatusCode.ServiceUnavailable),
                OnOpened = args =>
                {
                    _logger.LogError("Circuit breaker abierto debido a demasiados errores");
                    return ValueTask.CompletedTask;
                },
                OnClosed = args =>
                {
                    _logger.LogInformation("Circuit breaker cerrado,恢复了 la capacidad de llamadas");
                    return ValueTask.CompletedTask;
                },
                OnHalfOpened = args =>
                {
                    _logger.LogInformation("Circuit breaker semi-abierto, probando conexión");
                    return ValueTask.CompletedTask;
                }
            });
        }

        return builder.Build();
    }

    /// <inheritdoc/>
    public async Task<HttpServiceResponse<TResponse>> GetAsync<TResponse>(string url, Dictionary<string, string>? headers = null)
    {
        _logger.LogInformation("Realizando solicitud GET a {Url}", url);
        
        return await ExecuteWithResilienceAsync<TResponse>(async () =>
        {
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            
            if (headers != null)
            {
                foreach (var header in headers)
                {
                    request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }

            var response = await _httpClient.SendAsync(request);
            return await ProcessResponseAsync<TResponse>(response);
        }, url);
    }

    /// <inheritdoc/>
    public async Task<HttpServiceResponse<TResponse>> PostAsync<TRequest, TResponse>(string url, TRequest data, Dictionary<string, string>? headers = null)
    {
        _logger.LogInformation("Realizando solicitud POST a {Url}", url);
        
        return await ExecuteWithResilienceAsync<TResponse>(async () =>
        {
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            
            if (headers != null)
            {
                foreach (var header in headers)
                {
                    request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }

            request.Content = JsonContent.Create(data);

            var response = await _httpClient.SendAsync(request);
            return await ProcessResponseAsync<TResponse>(response);
        }, url);
    }

    /// <inheritdoc/>
    public async Task<HttpServiceResponse<TResponse>> PutAsync<TRequest, TResponse>(string url, TRequest data, Dictionary<string, string>? headers = null)
    {
        _logger.LogInformation("Realizando solicitud PUT a {Url}", url);
        
        return await ExecuteWithResilienceAsync<TResponse>(async () =>
        {
            var request = new HttpRequestMessage(HttpMethod.Put, url);
            
            if (headers != null)
            {
                foreach (var header in headers)
                {
                    request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }

            request.Content = JsonContent.Create(data);

            var response = await _httpClient.SendAsync(request);
            return await ProcessResponseAsync<TResponse>(response);
        }, url);
    }

    /// <inheritdoc/>
    public async Task<HttpServiceResponse<TResponse>> DeleteAsync<TResponse>(string url, Dictionary<string, string>? headers = null)
    {
        _logger.LogInformation("Realizando solicitud DELETE a {Url}", url);
        
        return await ExecuteWithResilienceAsync<TResponse>(async () =>
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, url);
            
            if (headers != null)
            {
                foreach (var header in headers)
                {
                    request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }

            var response = await _httpClient.SendAsync(request);
            return await ProcessResponseAsync<TResponse>(response);
        }, url);
    }

    /// <summary>
    /// Ejecuta una solicitud con resiliencia
    /// </summary>
    private async Task<HttpServiceResponse<TResponse>> ExecuteWithResilienceAsync<TResponse>(
        Func<Task<HttpServiceResponse<TResponse>>> operation, 
        string url)
    {
        try
        {
            if (_enableResilience)
            {
                var response = await _resiliencePipeline.ExecuteAsync(async ct => 
                {
                    var result = await operation();
                    // Crear una HttpResponseMessage ficticia para el pipeline
                    var httpResponse = new HttpResponseMessage(
                        result.Success ? HttpStatusCode.OK : HttpStatusCode.InternalServerError);
                    return httpResponse;
                });
                
                return await operation();
            }
            else
            {
                return await operation();
            }
        }
        catch (BrokenCircuitException)
        {
            _logger.LogError("Circuit breaker abierto. No se puede realizar la solicitud a {Url}", url);
            return new HttpServiceResponse<TResponse>
            {
                Success = false,
                ErrorMessage = "Servicio temporalmente no disponible (Circuit Breaker)"
            };
        }
        catch (TimeoutRejectedException)
        {
            _logger.LogError("Tiempo de espera agotado para {Url}", url);
            return new HttpServiceResponse<TResponse>
            {
                Success = false,
                ErrorMessage = "Tiempo de espera agotado"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al realizar solicitud a {Url}", url);
            return new HttpServiceResponse<TResponse>
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }

    /// <summary>
    /// Procesa la respuesta HTTP
    /// </summary>
    private async Task<HttpServiceResponse<TResponse>> ProcessResponseAsync<TResponse>(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            try
            {
                var data = await response.Content.ReadFromJsonAsync<TResponse>();
                return new HttpServiceResponse<TResponse>
                {
                    Success = true,
                    Data = data,
                    StatusCode = response.StatusCode
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al deserializar la respuesta");
                return new HttpServiceResponse<TResponse>
                {
                    Success = false,
                    ErrorMessage = "Error al procesar la respuesta",
                    StatusCode = response.StatusCode
                };
            }
        }

        return new HttpServiceResponse<TResponse>
        {
            Success = false,
            ErrorMessage = $"Error HTTP: {response.StatusCode}",
            StatusCode = response.StatusCode
        };
    }
}
