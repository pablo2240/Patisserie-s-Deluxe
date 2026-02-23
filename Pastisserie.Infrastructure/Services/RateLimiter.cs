using System.Collections.Concurrent;
using Microsoft.Extensions.Configuration;
using Pastisserie.Application.Interfaces;

namespace Pastisserie.Infrastructure.Services;

/// <summary>
/// Implementación de rate limiter en memoria
/// Limita el número de intentos por ventana de tiempo
/// </summary>
public class RateLimiter : IRateLimiter
{
    private readonly ConcurrentDictionary<string, RateLimitEntry> _entries = new();
    private readonly int _maxAttempts;
    private readonly int _windowSeconds;

    public RateLimiter(IConfiguration configuration)
    {
        _maxAttempts = int.Parse(
            Environment.GetEnvironmentVariable("RATE_LIMIT_LOGIN_ATTEMPTS")
            ?? configuration["Security:RateLimitLoginAttempts"]
            ?? "5");
        
        _windowSeconds = int.Parse(
            Environment.GetEnvironmentVariable("RATE_LIMIT_WINDOW_SECONDS")
            ?? configuration["Security:RateLimitWindowSeconds"]
            ?? "60");
    }

    public bool IsAllowed(string key, string action)
    {
        var fullKey = $"{action}:{key}";
        var now = DateTime.UtcNow;

        var entry = _entries.GetOrAdd(fullKey, _ => new RateLimitEntry
        {
            WindowStart = now,
            Attempts = 0
        });

        lock (entry)
        {
            // Si ha pasado la ventana de tiempo, reiniciar
            if ((now - entry.WindowStart).TotalSeconds >= _windowSeconds)
            {
                entry.WindowStart = now;
                entry.Attempts = 0;
            }

            if (entry.Attempts >= _maxAttempts)
            {
                return false;
            }

            entry.Attempts++;
            return true;
        }
    }

    public int GetRemainingAttempts(string key, string action)
    {
        var fullKey = $"{action}:{key}";
        
        if (_entries.TryGetValue(fullKey, out var entry))
        {
            var now = DateTime.UtcNow;
            if ((now - entry.WindowStart).TotalSeconds >= _windowSeconds)
            {
                return _maxAttempts;
            }
            
            return Math.Max(0, _maxAttempts - entry.Attempts);
        }

        return _maxAttempts;
    }

    private class RateLimitEntry
    {
        public DateTime WindowStart { get; set; }
        public int Attempts { get; set; }
    }
}
