# Configuración del DbContext y Cadena de Conexión

## 1. Estado Actual del DbContext

El [`PastisserieDbContext`](Pastisserie.Infrastructure/Persistence/PastisserieDbContext.cs) está **correctamente configurado** con las siguientes características:

### Configuración verificada:

```csharp
public class PastisserieDbContext : DbContext
{
    // DbSets para todas las entidades
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderStateHistory> OrderStateHistories => Set<OrderStateHistory>();
    public DbSet<OrderReport> OrderReports => Set<OrderReport>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Barrio> Barrios => Set<Barrio>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<CartReservation> CartReservations => Set<CartReservation>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Payment> Payments => Set<Payment>();
}
```

---

## 2. Cadena de Conexión Actual

### Configuración en [`appsettings.json`](Pastisserie.API/appsettings.json):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=PastisserieDB;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}
```

### Parámetros de la cadena de conexión:

| Parámetro | Valor Actual | Descripción |
|-----------|--------------|-------------|
| **Server** | `(localdb)\MSSQLLocalDB` | Instancia de SQL Server LocalDB |
| **Database** | `PastisserieDB` | Nombre de la base de datos |
| **Trusted_Connection** | `true` | Autenticación de Windows (Integrated Security) |
| **TrustServerCertificate** | `true` | Aceptar certificados SSL autofirmados |

### Tipos de Autenticación Soportados:

#### Opción 1: Autenticación de Windows (Actual)
```
Server=(localdb)\MSSQLLocalDB;Database=PastisserieDB;Trusted_Connection=true;TrustServerCertificate=true;
```

#### Opción 2: Autenticación SQL Server
```
Server=localhost;Database=PastisserieDB;User Id=sa;Password=TuPassword123!;TrustServerCertificate=true;
```

#### Opción 3: Autenticación con Azure AD
```
Server=tuservidor.database.windows.net;Database=PastisserieDB;Authentication=Active Directory Integrated;TrustServerCertificate=false;
```

---

## 3. Configuración por Entorno

### Estructura de archivos de configuración:

```
Pastisserie.API/
├── appsettings.json           # Configuración base (producción por defecto)
├── appsettings.Development.json   # Desarrollo
├── appsettings.Staging.json       # Pre-producción (crear)
└── appsettings.Production.json   # Producción (crear)
```

### appsettings.json (Base - Producción):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=PROD_SERVER;Database=PastisserieDB;User Id=prod_user;Password=STRONG_PASSWORD;TrustServerCertificate=true;Encrypt=true;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### appsettings.Development.json:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=PastisserieDB;Trusted_Connection=true;TrustServerCertificate=true;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore.Database.Command": "Information"
    }
  }
}
```

### appsettings.Staging.json:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=STAGING_SERVER;Database=PastisserieStaging;User Id=staging_user;Password=STAGING_PASSWORD;TrustServerCertificate=true;Encrypt=true;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### appsettings.Production.json:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=PROD_SERVER;Database=PastisserieDB;User Id=prod_user;Password=${DB_PASSWORD};TrustServerCertificate=false;Encrypt=true;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Error",
      "Microsoft.AspNetCore": "Error"
    }
  }
}
```

---

## 4. Uso de Variables de Entorno

### Configuración en Production (Azure App Service, Docker, etc.):

```bash
# Windows
setx ConnectionStrings__DefaultConnection "Server=myserver;Database=PastisserieDB;User Id=myuser;Password=mypassword;TrustServerCertificate=true;"

# PowerShell
$env:ConnectionStrings__DefaultConnection = "Server=myserver;Database=PastisserieDB;User Id=myuser;Password=mypassword;TrustServerCertificate=true;"

# Docker
docker run -e ConnectionStrings__DefaultConnection="Server=myserver;Database=PastisserieDB;User Id=myuser;Password=mypassword;TrustServerCertificate=true;" myimage
```

### En Program.cs para sobrescribir desde variables de entorno:

```csharp
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// También verificar variables de entorno directamente
var envConnectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
if (!string.IsNullOrEmpty(envConnectionString))
{
    connectionString = envConnectionString;
}
```

---

## 5. Configuración de DbContext en DependencyInjection

### Código actual en [`DependencyInjection.cs`](Pastisserie.Infrastructure/DependencyInjection.cs):

```csharp
services.AddDbContext<PastisserieDbContext>(options =>
{
    var connectionString = configuration.GetConnectionString("DefaultConnection");
    
    options.UseSqlServer(
        connectionString,
        sqlServerOptions =>
        {
            // Retry automático en caso de fallos transitorios
            sqlServerOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null);
            
            // Timeout para comandos
            sqlServerOptions.CommandTimeout(30);
        });

    // Solo en desarrollo para mejor debugging
#if DEBUG
    options.EnableSensitiveDataLogging();
    options.EnableDetailedErrors();
#endif
});
```

### Opciones de configuración adicionales recomendadas:

```csharp
options.UseSqlServer(
    connectionString,
    sqlServerOptions =>
    {
        sqlServerOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30));
        
        sqlServerOptions.CommandTimeout(30);
        
        // Para Azure SQL
        sqlServerOptions.UseReliableConnection();
        
        // Configuración de pool de conexiones
        sqlServerOptions.MaxBatchSize(100);
        sqlServerOptions.MinBatchSize(1);
    });
```

---

## 6. Diferencias entre Entornos

### Development (Desarrollo)
- **BD**: LocalDB o localhost
- **Auth**: Trusted_Connection (Windows)
- **Logging**: Verbose (Information)
- **Sensitive Data**: Visible (para debugging)
- **Errores**: Detallados

### Staging (Pre-producción)
- **BD**: Servidor de staging dedicado
- **Auth**: SQL Authentication o Azure AD
- **Logging**: Información
- **Sensitive Data**: Oculto
- **Errores**: Configurados pero menos detallados

### Production (Producción)
- **BD**: Servidor de producción
- **Auth**: SQL Authentication segura o Azure AD
- **Logging**: Errores solo
- **Sensitive Data**: Totalmente oculto
- **Errores**: Páginas de error personalizadas
- **Cifrado**: Encrypt=true
- **Certificado**: Validado (TrustServerCertificate=false)

---

## 7. Verificación de Conexión

### Probar la conexión:

```powershell
# Verificar que LocalDB está instalado
sqllocaldb info MSSQLLocalDB

# Iniciar LocalDB
sqllocaldb start MSSQLLocalDB

# Probar conexión con SQLCMD
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -Q "SELECT @@VERSION"
```

### Código de verificación en Startup:

```csharp
// En Program.cs o al inicio de la aplicación
using var scope = app.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<PastisserieDbContext>();
await db.Database.CanConnectAsync();

if (await db.CanConnectAsync())
{
    Console.WriteLine("✅ Conexión a base de datos exitosa");
}
else
{
    Console.WriteLine("❌ Error al conectar a base de datos");
}
```

---

## Conclusión

El DbContext está **correctamente configurado** y la cadena de conexión usa **autenticación de Windows** para desarrollo. Para producción, se recomienda:

1. ✅ Usar autenticación SQL Server o Azure AD
2. ✅ Habilitar cifrado (Encrypt=true)
3. ✅ Usar variables de entorno para contraseñas
4. ✅ Configurar diferentes archivos appsettings por entorno
5. ✅ Usar Azure Key Vault para secretos en producción
