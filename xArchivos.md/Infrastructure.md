# Documentación de la Capa de Infraestructura - PastisserieAPI

## 1. Arquitectura General

La capa de infraestructura de PastisserieAPI proporciona todos los componentes técnicos necesarios para la comunicación con bases de datos, servicios externos y herramientas de persistencia. Esta capa sigue el principio de separación de responsabilidades y no contiene lógica de negocio.

### 1.1 Estructura de Carpetas

```
Pastisserie.Infrastructure/
├── Configurations/          # Configuraciones Fluent API para EF Core
├── Persistence/            # DbContext y configuraciones de base de datos
├── Repositories/           # Implementaciones de repositorios
├── Services/               # Servicios externos (MercadoPago, Email, HttpClient)
└── Seeding/                # Datos iniciales de la base de datos
```

## 2. DbContext de Entity Framework Core

### 2.1 PastisserieDbContext

El [`PastisserieDbContext`](Pastisserie.Infrastructure/Persistence/PastisserieDbContext.cs) es el contexto de base de datos principal configurado para SQL Server.

**Características:**
- Mapeo de todas las entidades del dominio
- Conversión automática de DateTime a UTC
- Configuración de relaciones usando Fluent API
- SaveChanges con timestamps automáticos

**Entidades mapeadas:**
- Category
- Product
- User
- Order
- OrderItem
- OrderStateHistory
- OrderReport
- Invoice
- Address
- Barrio
- Review
- Promotion
- CartReservation
- Notification

### 2.2 Configuración de Conexión a SQL Server

**Connection String (appsettings.json):**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PastisserieDB;User Id=sa;Password=YourPassword;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

**Parámetros de configuración:**

| Parámetro | Descripción | Valor por defecto |
|-----------|-------------|-------------------|
| Server | Servidor de SQL Server | localhost |
| Database | Nombre de la base de datos | PastisserieDB |
| User Id | Usuario de autenticación | - |
| Password | Contraseña del usuario | - |
| TrustServerCertificate | Confiar en certificado autofirmado | true |
| MultipleActiveResultSets | Múltiples result sets activos | true |

**Configuración de Pooling:**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PastisserieDB;User Id=sa;Password=YourPassword;TrustServerCertificate=True;MultipleActiveResultSets=true;Max Pool Size=100;Min Pool Size=10;Connect Timeout=30"
  }
}
```

### 2.3 Autenticación

El sistema utiliza autenticación de SQL Server con las siguientes opciones:

1. **Autenticación de SQL Server** (utilizada actualmente)
   - Usuario y contraseña en connection string
   - Recomendado para desarrollo

2. **Autenticación de Windows** (alternativa)
   - Integrated Security=true
   - Recomendado para entornos corporativos

### 2.4 Estrategia de Migración

Las migraciones de Entity Framework Core se gestionan mediante:

```bash
# Agregar migración inicial
dotnet ef migrations add InitialCreate --project Pastisserie.Infrastructure

# Aplicar migraciones
dotnet ef database update --project Pastisserie.Infrastructure

# Remover última migración
dotnet ef migrations remove --project Pastisserie.Infrastructure
```

### 2.5 Manejo de Errores de Conexión

La capa de infraestructura implementa manejo de excepciones específico:

- **SqlException**: Errores de conexión a SQL Server
- **TimeoutException**: Tiempo de espera agotado
- **DbUpdateException**: Errores al actualizar la base de datos

## 3. Configuración de Entidades con Fluent API

### 3.1 Relaciones Uno a Muchos

```csharp
// Ejemplo: Category -> Products
builder.HasOne(c => c.Category)
    .WithMany(p => p.Products)
    .HasForeignKey(p => p.CategoryId)
    .OnDelete(DeleteBehavior.Restrict);
```

### 3.2 Relaciones Uno a Uno

```csharp
// Ejemplo: User -> Address
builder.HasOne(u => u.Address)
    .WithOne()
    .HasForeignKey<Address>(a => a.UserId)
    .OnDelete(DeleteBehavior.Cascade);
```

### 3.3 Índices

```csharp
// Índice único
builder.HasIndex(u => u.Email).IsUnique();

// Índice compuesto
builder.HasIndex(oi => new { oi.OrderId, oi.ProductId });
```

## 4. Repositorios

### 4.1 Interfaz Genérica Base

```csharp
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> expression);
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
```

### 4.2 Repositorios Concretos

Cada repositorio implementa la interfaz definida en el Dominio sin agregar métodos adicionales:

| Repositorio | Interfaz del Dominio |
|-------------|---------------------|
| CategoryRepository | ICategoryRepository |
| ProductRepository | IProductRepository |
| UserRepository | IUserRepository |
| OrderRepository | IOrderRepository |

### 4.3 Unit of Work

El [`IUnitOfWork`](Pastisserie.Infrastructure/Repositories/IUnitOfWork.cs) gestiona transacciones de base de datos:

```csharp
public interface IUnitOfWork : IDisposable
{
    ICategoryRepository Categories { get; }
    IProductRepository Products { get; }
    IUserRepository Users { get; }
    IOrderRepository Orders { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
```

## 5. Integración con MercadoPago

### 5.1 Configuración

```json
{
  "MercadoPago": {
    "AccessToken": "TEST-xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
    "SandboxMode": true,
    "CallbackUrl": "https://yourapi.com/api/payments/webhook"
  }
}
```

### 5.2 Servicio de Pagos

El [`MercadoPagoService`](Pastisserie.Infrastructure/Services/MercadoPagoService.cs) proporciona:

- **Generación de pagos QR**: [`CreatePaymentAsync()`](Pastisserie.Infrastructure/Services/MercadoPagoService.cs:40)
- **Procesamiento de webhooks**: [`ProcessWebhookAsync()`](Pastisserie.Infrastructure/Services/MercadoPagoService.cs:57)
- **Consulta de estado**: [`GetPaymentStatusAsync()`](Pastisserie.Infrastructure/Services/MercadoPagoService.cs:70)

### 5.3 Modo Prueba (Sandbox)

El servicio funciona en modo sandbox cuando:
- No hay configuración de AccessToken
- SandboxMode está habilitado en configuración

En este modo, se generan pagos simulados sin conexión real a MercadoPago.

## 6. Servicios Externos

### 6.1 Servicio de Email

```json
{
  "Email": {
    "Smtp": {
      "Host": "smtp.gmail.com",
      "Port": 587,
      "User": "your-email@gmail.com",
      "Password": "your-app-password"
    },
    "From": {
      "Email": "noreply@pastisserie.com",
      "Name": "Pastisserie"
    },
    "EnableLogging": true
  }
}
```

### 6.2 HttpClient con Resiliencia

El [`HttpClientService`](Pastisserie.Infrastructure/Services/HttpClientService.cs) implementa:

- **Timeout**: 30 segundos por defecto
- **Retry**: 3 intentos con backoff exponencial
- **Circuit Breaker**: Ratio de fallo 50%, mínimo 5 solicitudes

```json
{
  "HttpClient": {
    "EnableResilience": true,
    "BaseUrl": "https://api.example.com",
    "TimeoutSeconds": 30
  }
}
```

## 7. Inyección de Dependencias

### 7.1 Registro de Servicios

En el proyecto API, configurar en `Program.cs`:

```csharp
// DbContext
builder.Services.AddDbContext<PastisserieDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// External Services
builder.Services.AddScoped<IMercadoPagoService, MercadoPagoService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IHttpClientService, HttpClientService>();
```

## 8. Diagramas de Secuencia

### 8.1 Creación de Pedido con Pago

```
┌─────────┐     ┌──────────┐     ┌────────────┐     ┌─────────────┐
│  API    │     │  Domain  │     │Infrastructure│   │MercadoPago  │
└────┬────┘     └────┬─────┘     └──────┬─────┘     └──────┬──────┘
     │               │                   │                   │
     │ CreateOrder   │                   │                   │
     │──────────────>│                   │                   │
     │               │                   │                   │
     │               │ Create()          │                   │
     │               │─────────────────>│                   │
     │               │                   │                   │
     │               │               AddAsync()               │
     │               │────────────────────────>│            │
     │               │                   │                   │
     │               │                   │ CreatePayment()   │
     │               │                   │──────────────────>│
     │               │                   │                   │
     │               │                   │   PaymentResult   │
     │               │                   │<─────────────────│
     │               │                   │                   │
     │          SetPaymentInfo()         │                   │
     │               │<───────────────────│                   │
     │               │                   │                   │
     │      PaymentResult                │                   │
     │<──────────────│                   │                   │
     │               │                   │                   │
```

### 8.2 Consultas de Productos

```
┌─────────┐     ┌──────────┐     ┌────────────────────┐
│  API    │     │  Domain  │     │  Infrastructure    │
└────┬────┘     └────┬─────┘     └─────────┬─────────┘
     │               │                     │
     │ GetProducts() │                     │
     │──────────────>│                     │
     │               │                     │
     │     IProductRepository.GetActiveAsync()
     │               │─────────────────────>│
     │               │                     │
     │               │        SQL Query     │
     │               │─────────────────────>│ (to DB)
     │               │                     │
     │               │     List<Product>   │
     │               │<────────────────────│
     │               │                     │
     │    List<ProductDto>                 │
     │<──────────────│                     │
     │               │                     │
```

## 9. Unit Tests

### 9.1 Configuración de Tests con In-Memory Database

```csharp
public class CategoryRepositoryTests
{
    private PastisserieDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<PastisserieDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        return new PastisserieDbContext(options);
    }

    [Fact]
    public async Task GetActiveAsync_ReturnsOnlyActiveCategories()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var repository = new CategoryRepository(context);
        
        await repository.AddAsync(Category.Create("Tortas", isActive: true));
        await repository.AddAsync("Postres", isActive: false));

        // Act
        var result = await repository.GetActiveAsync();

        // Assert
        Assert.Single(result);
    }
}
```

## 10. Notas de Configuración

### 10.1 Dependencias Requeridas

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="10.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.0" />
<PackageReference Include="MercadoPago" Version="2.3.0" />
<PackageReference Include="Microsoft.Extensions.Http.Polly" Version="10.0.0" />
<PackageReference Include="Polly" Version="8.4.0" />
```

### 10.2 Validaciones de la Capa

Esta capa **NO** contiene:
- Reglas de negocio
- Validaciones complejas de dominio
- Cálculos de precios
- Lógicas de descuento
- Flujos de aplicación

Toda la lógica de negocio reside en la capa de Dominio y Application.
