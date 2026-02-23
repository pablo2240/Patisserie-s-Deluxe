using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;
using Pastisserie.Application.Interfaces;

namespace Pastisserie.Infrastructure.Services;

/// <summary>
/// Implementación del servicio de Email usando SMTP
/// </summary>
public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly string _smtpHost;
    private readonly int _smtpPort;
    private readonly string _smtpUser;
    private readonly string _smtpPassword;
    private readonly string _fromEmail;
    private readonly string _fromName;
    private readonly bool _isConfigured;
    private readonly bool _enableLogging;

    public EmailService(ILogger<EmailService> logger, IConfiguration configuration)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        
        // Cargar configuración
        _smtpHost = configuration["Email:Smtp:Host"] ?? "smtp.gmail.com";
        _smtpPort = configuration.GetValue<int>("Email:Smtp:Port", 587);
        _smtpUser = configuration["Email:Smtp:User"] ?? string.Empty;
        _smtpPassword = configuration["Email:Smtp:Password"] ?? string.Empty;
        _fromEmail = configuration["Email:From:Email"] ?? "noreply@pastisserie.com";
        _fromName = configuration["Email:From:Name"] ?? "Pastisserie";
        _enableLogging = configuration.GetValue<bool>("Email:EnableLogging", true);

        _isConfigured = !string.IsNullOrWhiteSpace(_smtpUser) && !string.IsNullOrWhiteSpace(_smtpPassword);

        if (_isConfigured)
        {
            _logger.LogInformation("Servicio de email configurado con servidor {Host}:{Port}", _smtpHost, _smtpPort);
        }
        else
        {
            _logger.LogWarning("Servicio de email no configurado correctamente. Los correos no se enviarán.");
        }
    }

    /// <inheritdoc/>
    public async Task<bool> SendEmailAsync(string to, string subject, string body)
    {
        _logger.LogInformation("Enviando correo a {To} con asunto: {Subject}", to, subject);

        if (!_isConfigured)
        {
            _logger.LogWarning("Email no enviado (no configurado). Destinatario: {To}, Asunto: {Subject}", to, subject);
            return false;
        }

        try
        {
            using var client = CreateSmtpClient();
            
            var message = new MailMessage
            {
                From = new MailAddress(_fromEmail, _fromName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            message.To.Add(to);

            await client.SendMailAsync(message);

            _logger.LogInformation("Correo enviado exitosamente a {To}", to);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al enviar correo a {To}", to);
            return false;
        }
    }

    /// <inheritdoc/>
    public async Task<bool> SendWelcomeEmailAsync(string email, string name)
    {
        var subject = "¡Bienvenido a Pastisserie!";
        var body = $@"
            <html>
            <body style=""font-family: Arial, sans-serif; color: #333;"">
                <h2 style=""color: #4A90E2;"">¡Bienvenido, {name}!</h2>
                <p>Gracias por registrarte en Pastisserie.</p>
                <p>Ahora puedes disfrutar de nuestros deliciosos productos artesanales.</p>
                <hr>
                <p style=""font-size: 12px; color: #666;"">
                    Pastisserie - Delicias artesanales<br>
                    Este es un correo automático, por favor no responder.
                </p>
            </body>
            </html>";

        return await SendEmailAsync(email, subject, body);
    }

    /// <inheritdoc/>
    public async Task<bool> SendPasswordResetEmailAsync(string email, string resetToken)
    {
        var subject = "Recuperación de contraseña - Pastisserie";
        var resetUrl = $"https://pastisserie.com/reset-password?token={resetToken}";
        var body = $@"
            <html>
            <body style=""font-family: Arial, sans-serif; color: #333;"">
                <h2 style=""color: #4A90E2;"">Recuperación de contraseña</h2>
                <p>Has solicitado recuperar tu contraseña.</p>
                <p>Haz clic en el siguiente enlace para crear una nueva contraseña:</p>
                <p><a href=""{resetUrl}"" style=""background-color: #4A90E2; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px;"">Recuperar contraseña</a></p>
                <p>Este enlace expirará en 24 horas.</p>
                <p>Si no solicitaste esto, ignora este correo.</p>
                <hr>
                <p style=""font-size: 12px; color: #666;"">
                    Pastisserie - Delicias artesanales<br>
                    Este es un correo automático, por favor no responder.
                </p>
            </body>
            </html>";

        return await SendEmailAsync(email, subject, body);
    }

    /// <inheritdoc/>
    public async Task<bool> SendOrderConfirmationAsync(string email, string orderCode, decimal total)
    {
        var subject = $"Confirmación de Pedido #{orderCode}";
        var body = $@"
            <html>
            <body style=""font-family: Arial, sans-serif; color: #333;"">
                <h2 style=""color: #4A90E2;"">¡Gracias por tu pedido!</h2>
                <p>Tu pedido <strong>#{orderCode}</strong> ha sido recibido correctamente.</p>
                <p><strong>Total:</strong> ${total:N2}</p>
                <p>Te notificaremos cuando tu pedido esté en preparación.</p>
                <hr>
                <p style=""font-size: 12px; color: #666;"">
                    Pastisserie - Delicias artesanales<br>
                    Este es un correo automático, por favor no responder.
                </p>
            </body>
            </html>";

        return await SendEmailAsync(email, subject, body);
    }

    /// <summary>
    /// Crea el cliente SMTP configurado
    /// </summary>
    private SmtpClient CreateSmtpClient()
    {
        var client = new SmtpClient(_smtpHost, _smtpPort)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(_smtpUser, _smtpPassword),
            Timeout = 30000
        };

        return client;
    }
}
