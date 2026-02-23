using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pastisserie.Application.Interfaces;
using Pastisserie.Domain.Interfaces;
using Pastisserie.Infrastructure.Persistence;
using Pastisserie.Infrastructure.Repositories;
using Pastisserie.Infrastructure.Services;

namespace Pastisserie.Infrastructure;

/// <summary>
/// Extensiones para configurar la inyección de dependencias de la capa de infraestructura
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Agrega los servicios de la capa de infraestructura al contenedor
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // DbContext con SQL Server
        services.AddDbContext<PastisserieDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            
            options.UseSqlServer(
                connectionString,
                sqlServerOptions =>
                {
                    sqlServerOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null);
                    
                    sqlServerOptions.CommandTimeout(30);
                });

            // Habilitar en desarrollo para mejor debugging
#if DEBUG
            options.EnableSensitiveDataLogging();
            options.EnableDetailedErrors();
#endif
        });

        // Repositorios
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<IPromotionRepository, PromotionRepository>();

        // Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Servicios de autenticación
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddSingleton<IRateLimiter, RateLimiter>();

        // Servicios externos
        services.AddScoped<IPaymentGatewayService, MercadoPagoService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IHttpClientService, HttpClientService>();

        return services;
    }

    /// <summary>
    /// Configura la base de datos para desarrollo
    /// </summary>
    public static IServiceCollection AddInfrastructureForDevelopment(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Usar SQLite en memoria para desarrollo si no hay connection string
        if (string.IsNullOrEmpty(configuration.GetConnectionString("DefaultConnection")))
        {
            services.AddDbContext<PastisserieDbContext>(options =>
                options.UseInMemoryDatabase("PastisserieDevDB"));
        }
        else
        {
            services.AddInfrastructure(configuration);
        }

        return services;
    }

    /// <summary>
    /// Configura la base de datos para testing
    /// </summary>
    public static IServiceCollection AddInfrastructureForTesting(
        this IServiceCollection services)
    {
        // Usar SQLite en memoria para testing
        services.AddDbContext<PastisserieDbContext>(options =>
            options.UseInMemoryDatabase($"PastisserieTestDB_{Guid.NewGuid():N}"));

        // Repositorios
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<IPromotionRepository, PromotionRepository>();

        // Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Servicios de autenticación
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<ITokenService, TokenService>();

        // Servicios mock
        services.AddScoped<IPaymentGatewayService, MockMercadoPagoService>();
        services.AddScoped<IEmailService, MockEmailService>();
        services.AddScoped<INotificationService, MockNotificationService>();
        services.AddScoped<IHttpClientService, MockHttpClientService>();

        return services;
    }
}

/// <summary>
/// Implementación mock de MercadoPago para testing
/// </summary>
public class MockMercadoPagoService : IPaymentGatewayService
{
    public Task<PaymentTransactionResult> CreateTransactionAsync(decimal amount, string currency, string reference)
    {
        return Task.FromResult(new PaymentTransactionResult
        {
            Success = true,
            TransactionId = $"MOCK_{Guid.NewGuid():N}",
            PaymentUrl = $"https://mock.payment.com/{reference}",
            Message = "Mock payment"
        });
    }

    public Task<PaymentStatusResult> GetTransactionStatusAsync(string transactionId)
    {
        return Task.FromResult(new PaymentStatusResult
        {
            Success = true,
            Status = "approved",
            Amount = 0,
            Message = "Mock status"
        });
    }

    public Task<bool> ProcessWebhookAsync(string payload, string signature)
    {
        return Task.FromResult(true);
    }

    public Task<PaymentTransactionResult> CreateDirectPaymentAsync(DirectPaymentRequest request)
    {
        return Task.FromResult(new PaymentTransactionResult
        {
            Success = true,
            TransactionId = $"MOCK_{Guid.NewGuid():N}",
            PaymentUrl = $"https://mock.payment.com/{request.ExternalReference}",
            Message = "Mock direct payment"
        });
    }

    public Task<MercadoPagoPaymentDetail?> GetPaymentDetailAsync(string paymentId)
    {
        return Task.FromResult<MercadoPagoPaymentDetail?>(new MercadoPagoPaymentDetail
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
        });
    }
}

/// <summary>
/// Implementación mock de Email para testing
/// </summary>
public class MockEmailService : IEmailService
{
    public Task<bool> SendEmailAsync(string to, string subject, string body)
    {
        return Task.FromResult(true);
    }

    public Task<bool> SendWelcomeEmailAsync(string email, string name)
    {
        return Task.FromResult(true);
    }

    public Task<bool> SendPasswordResetEmailAsync(string email, string resetToken)
    {
        return Task.FromResult(true);
    }

    public Task<bool> SendOrderConfirmationAsync(string email, string orderCode, decimal total)
    {
        return Task.FromResult(true);
    }
}

/// <summary>
/// Implementación mock de HttpClient para testing
/// </summary>
public class MockHttpClientService : IHttpClientService
{
    public Task<HttpServiceResponse<TResponse>> GetAsync<TResponse>(string url, Dictionary<string, string>? headers = null)
    {
        return Task.FromResult(new HttpServiceResponse<TResponse> { Success = true });
    }

    public Task<HttpServiceResponse<TResponse>> PostAsync<TRequest, TResponse>(string url, TRequest data, Dictionary<string, string>? headers = null)
    {
        return Task.FromResult(new HttpServiceResponse<TResponse> { Success = true });
    }

    public Task<HttpServiceResponse<TResponse>> PutAsync<TRequest, TResponse>(string url, TRequest data, Dictionary<string, string>? headers = null)
    {
        return Task.FromResult(new HttpServiceResponse<TResponse> { Success = true });
    }

    public Task<HttpServiceResponse<TResponse>> DeleteAsync<TResponse>(string url, Dictionary<string, string>? headers = null)
    {
        return Task.FromResult(new HttpServiceResponse<TResponse> { Success = true });
    }
}

/// <summary>
/// Implementación mock de NotificationService para testing
/// </summary>
public class MockNotificationService : INotificationService
{
    public Task<bool> SendPushNotificationAsync(int userId, string title, string message)
    {
        return Task.FromResult(true);
    }

    public Task<bool> NotifyNewOrderAsync(int orderId, decimal total)
    {
        return Task.FromResult(true);
    }

    public Task<bool> NotifyOrderStatusChangeAsync(int orderId, string status)
    {
        return Task.FromResult(true);
    }

    public Task<bool> NotifyDeliveryPersonAsync(int orderId, string address)
    {
        return Task.FromResult(true);
    }
}
