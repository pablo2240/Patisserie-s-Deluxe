using Microsoft.EntityFrameworkCore;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Enums;
using Pastisserie.Infrastructure.Persistence;
using BCrypt.Net;

namespace Pastisserie.Infrastructure.Seeding;

/// <summary>
/// Sistema de SeedData robusto y profesional para PastisserieAPI.
/// Este sistema es idempotente: puede ejecutarse múltiples veces sin duplicar datos.
/// </summary>
public static class DataSeeder
{
    /// <summary>
    /// Ejecuta el proceso de seeding de datos iniciales.
    /// Este método es idempotente - puede ejecutarse múltiples veces de forma segura.
    /// </summary>
    public static async Task SeedAsync(PastisserieDbContext context)
    {
        // Asegurar que la base de datos existe y está lista
        await context.Database.EnsureCreatedAsync();

        // Semilla en orden de dependencias
        await SeedBarriosAsync(context);
        await SeedCategoriesAsync(context);
        await SeedAdminUserAsync(context);
    }

    /// <summary>
    /// Seed de Roles del sistema.
    /// Los roles están definidos como Enum en el código:
    /// - Cliente (1): Cliente final que realiza pedidos
    /// - Administrador (2): Administrador del sistema
    /// - Domiciliario (3): Domiciliario que entrega pedidos
    /// </summary>
    private static async Task SeedRolesAsync()
    {
        // Los roles se manejan como Enum en el código
        // No hay tabla de Roles física
        await Task.CompletedTask;
    }

    /// <summary>
    /// Seed de Barrios (zonas de entrega).
    /// Ejemplos de barrios de una ciudad (Medellín como referencia).
    /// </summary>
    private static async Task SeedBarriosAsync(PastisserieDbContext context)
    {
        // Verificar si ya existen barrios
        if (await context.Barrios.AnyAsync())
        {
            return; // Ya seeded, no duplicar
        }

        var barrios = new List<Barrio>
        {
            // Comuna 11 - Laureles-Estadio
            Barrio.Create("Laureles", 11, "Zona residencial y comercial"),
            Barrio.Create("Estadio", 11, "Sector cerca al estadio"),
            Barrio.Create("La Castellana", 11, "Barrio residencial"),
            Barrio.Create("Calasanz", 11, "Sector comercial"),
            
            // Comuna 12 - La América
            Barrio.Create("La América", 12, "Barrio tradicional"),
            Barrio.Create("San Javier", 12, "Sector residencial"),
            Barrio.Create("El Poblado", 12, "Zona premium"),
            Barrio.Create("Llanaditas", 12, "Barrio residencial"),
            
            // Otros barrios de ejemplo
            Barrio.Create("Centro", 1, "Centro de la ciudad"),
            Barrio.Create("Belén", 10, "Zona sur de la ciudad"),
        };

        context.Barrios.AddRange(barrios);
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Seed de Categorías base del catálogo de productos.
    /// </summary>
    private static async Task SeedCategoriesAsync(PastisserieDbContext context)
    {
        // Verificar si ya existen categorías
        if (await context.Categories.AnyAsync())
        {
            return; // Ya seeded, no duplicar
        }

        var categories = new List<Category>
        {
            Category.Create("Tortas", "Deliciosas tortas para todas las ocasiones", "/images/categories/tortas.jpg", 1),
            Category.Create("Cupcakes", "Cupcakes artesanales con frosting especial", "/images/categories/cupcakes.jpg", 2),
            Category.Create("Galletas", "Galletas caseras crujientes", "/images/categories/galletas.jpg", 3),
            Category.Create("Brownies", "Brownies de chocolate puro", "/images/categories/brownies.jpg", 4),
            Category.Create("Pasteles", "Pasteles esponjosos y cremosos", "/images/categories/pasteles.jpg", 5),
            Category.Create("Cheesecakes", "Cheesecakes originales y sabores", "/images/categories/cheesecakes.jpg", 6),
            Category.Create("Bebidas", "Bebidas frías y calientes", "/images/categories/bebidas.jpg", 7),
            Category.Create("Postres", "Postres individuales y porciones", "/images/categories/postres.jpg", 8),
            Category.Create("Panadería", "Panecillos y productos de panadería", "/images/categories/panaderia.jpg", 9),
            Category.Create("Especiales", "Productos especiales y de temporada", "/images/categories/especiales.jpg", 10),
        };

        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Seed del usuario administrador inicial.
    /// IMPORTANTE: La contraseña debe cambiarse en producción.
    /// </summary>
    private static async Task SeedAdminUserAsync(PastisserieDbContext context)
    {
        // Verificar si ya existe un administrador
        const string adminEmail = "admin@pastisserie.com";
        
        if (await context.Users.AnyAsync(u => u.Email == adminEmail))
        {
            return; // Ya existe admin, no duplicar
        }

        // Generar hash de contraseña segura
        // NOTA: En producción, esta contraseña debe cambiarse inmediatamente
        // y debería configurarse via variable de entorno
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!@#", workFactor: 12);

        var adminUser = User.Create(
            email: adminEmail,
            passwordHash: passwordHash,
            fullName: "Administrador Pastisserie",
            phoneNumber: "3001234567",
            role: UserRole.Administrador
        );

        context.Users.Add(adminUser);
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Reinicia la base de datos y ejecuta seed nuevamente.
    /// Útil para desarrollo y testing.
    /// </summary>
    public static async Task ResetDatabaseAsync(PastisserieDbContext context)
    {
        // Eliminar todas las tablas
        await context.Database.EnsureDeletedAsync();
        
        // Recrear base de datos
        await context.Database.EnsureCreatedAsync();
        
        // Ejecutar seed
        await SeedAsync(context);
    }

    /// <summary>
    /// Verifica el estado actual del seeding.
    /// Útil para debugging y logs.
    /// </summary>
    public static async Task<SeedStatus> GetSeedStatusAsync(PastisserieDbContext context)
    {
        return new SeedStatus
        {
            TotalUsers = await context.Users.CountAsync(),
            TotalCategories = await context.Categories.CountAsync(),
            TotalBarrios = await context.Barrios.CountAsync(),
            HasAdminUser = await context.Users.AnyAsync(u => u.Role == UserRole.Administrador),
            HasCategories = await context.Categories.AnyAsync(),
            HasBarrios = await context.Barrios.AnyAsync(),
        };
    }
}

/// <summary>
/// Representa el estado actual del seeding de datos.
/// </summary>
public class SeedStatus
{
    public int TotalUsers { get; set; }
    public int TotalCategories { get; set; }
    public int TotalBarrios { get; set; }
    public bool HasAdminUser { get; set; }
    public bool HasCategories { get; set; }
    public bool HasBarrios { get; set; }

    public bool IsFullySeeded => HasAdminUser && HasCategories && HasBarrios;

    public override string ToString()
    {
        return $"""
            Seed Status:
            - Users: {TotalUsers}
            - Categories: {TotalCategories}
            - Barrios: {TotalBarrios}
            - Admin User: {(HasAdminUser ? "✓" : "✗")}
            - Categories Seeded: {(HasCategories ? "✓" : "✗")}
            - Barrios Seeded: {(HasBarrios ? "✓" : "✗")}
            - Fully Seeded: {(IsFullySeeded ? "✓" : "✗")}
            """;
    }
}
