# 🏗️ PROTOCOLO OPENCODE: CONSTRUCCIÓN PASTISSERIEAPI

> **Flujo de Trabajo:** Define → Ejecuta → Valida → Documenta → Aprende  
> **Duración Estimada:** 6 semanas (40-50 prompts por fase)  
> **Última Actualización:** 20 de febrero de 2026

---

## 📋 ÍNDICE DE FASES

```
FASE 0: Setup Inicial (5 prompts)
FASE 1: Domain Layer (15 prompts)
FASE 2: Infrastructure Layer (20 prompts)
FASE 3: Application Layer (18 prompts)
FASE 4: API Layer (22 prompts)
FASE 5: Servicios Externos (12 prompts)
FASE 6: Seguridad y Configuración (10 prompts)
FASE 7: Pagos (Wompi) (8 prompts)
FASE 8: Testing y Validación (10 prompts)

TOTAL: ~120 prompts
```

---

## 🎯 CONVENCIONES Y REGLAS GENERALES

### Formato de Prompts para OpenCode

Cada prompt debe seguir esta estructura:

```
[FASE X - TAREA Y] Título Descriptivo

CONTEXTO:
- Qué estamos construyendo
- Por qué es importante
- Cómo se relaciona con lo anterior

REQUISITOS:
- Lista de lo que debe crear
- Validaciones específicas
- Reglas de negocio aplicables

UBICACIÓN:
- Ruta exacta del archivo

VALIDACIÓN:
- Cómo verificar que funcionó
- Comandos a ejecutar

DOCUMENTACIÓN:
- Qué debe explicar OpenCode después
```

### Validación Después de Cada Prompt

Tú ejecutas:
```bash
# 1. Verificar compilación
dotnet build

# 2. Si hay migraciones, verificar
dotnet ef migrations list --project Pastisserie.Infrastructure

# 3. Ejecutar tests (cuando aplique)
dotnet test

```

### Documentación por OpenCode

Después de cada bloque de 3-5 prompts, pedirle a OpenCode:

```
"OpenCode, documenta lo que acabas de crear:
1. ¿Qué archivos creaste?
2. ¿Qué hace cada uno?
3. ¿Qué conceptos técnicos aplican? (Explica como si fuera para un tecnólogo)
4. ¿Cómo se relaciona con el resto del proyecto?
5. Dame un ejemplo de uso"
```

---

## 🚀 FASE 0: SETUP INICIAL (Día 1)

### PROMPT 0.1 - Crear Estructura de Solución

```
[FASE 0 - TAREA 1] Crear estructura base de Clean Architecture para PastisserieAPI

CONTEXTO:
Necesito crear la estructura de carpetas y proyectos siguiendo Clean Architecture.
El proyecto se llama Pastisserie y tendrá 4 capas: Domain, Application, Infrastructure, API.

REQUISITOS:
1. Crear solución: Pastisserie.sln
2. Crear proyecto Class Library: Pastisserie.Domain
3. Crear proyecto Class Library: Pastisserie.Application
4. Crear proyecto Class Library: Pastisserie.Infrastructure
5. Crear proyecto Web API: Pastisserie.API
6. Configurar referencias entre proyectos:
   - Application referencia Domain
   - Infrastructure referencia Domain y Application
   - API referencia Application e Infrastructure
7. Todos los proyectos deben usar .NET 8

UBICACIÓN:
/workspace/PastisserieAPI/

COMANDOS:
dotnet new sln -n Pastisserie
dotnet new classlib -n Pastisserie.Domain -o Pastisserie.Domain
dotnet new classlib -n Pastisserie.Application -o Pastisserie.Application
dotnet new classlib -n Pastisserie.Infrastructure -o Pastisserie.Infrastructure
dotnet new webapi -n Pastisserie.API -o Pastisserie.API



cd Pastisserie.Application && dotnet add reference ../Pastisserie.Domain
cd ../Pastisserie.Infrastructure && dotnet add reference ../Pastisserie.Domain && dotnet add reference ../Pastisserie.Application
cd ../Pastisserie.API && dotnet add reference ../Pastisserie.Application && dotnet add reference ../Pastisserie.Infrastructure

VALIDACIÓN:
- Ejecutar: dotnet build
- Resultado esperado: Build succeeded. 0 Warning(s). 0 Error(s)
- Verificar que existan 4 carpetas en 

SALIDA ESPERADA:
Estructura de carpetas creada correctamente con las referencias configuradas.
```

**YO VALIDO:**
```bash
cd PastisserieAPI
dotnet build

```

---

### PROMPT 0.2 - Configurar Git

```
[FASE 0 - TAREA 2] Configurar control de versiones con Git

CONTEXTO:
Necesito inicializar Git y crear .gitignore apropiado para .NET

REQUISITOS:
1. Inicializar repositorio Git
2. Crear .gitignore con:
   - bin/
   - obj/
   - *.user
   - .vs/
   - .vscode/
   - appsettings.Development.json
   - *.db
   - Migrations/ (opcional, podemos versionarlas después)
3. Crear README.md básico con:
   - Nombre del proyecto
   - Descripción breve
   - Requisitos (NET 8, SQL Server)
   - Comandos de setup básicos

VALIDACIÓN:
- git status debe mostrar archivos listos para commit
- .gitignore debe estar funcionando (bin/ y obj/ ignorados)

SALIDA ESPERADA:
Repositorio Git inicializado con .gitignore y README.md
```

**YO VALIDO:**
```bash
git status
cat .gitignore
cat README.md
```

---

### PROMPT 0.3 - Instalar Paquetes NuGet Base

```
[FASE 0 - TAREA 3] Instalar paquetes NuGet necesarios en cada proyecto

CONTEXTO:
Cada capa necesita sus paquetes específicos antes de empezar a programar.

REQUISITOS:

INFRASTRUCTURE:
cd Pastisserie.Infrastructure
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.0
dotnet add package BCrypt.Net-Next --version 4.0.3

APPLICATION:
cd ../Pastisserie.Application
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection --version 12.0.1
dotnet add package FluentValidation.DependencyInjectionExtensions --version 11.9.0
dotnet add package MediatR --version 12.2.0

API:
cd ../Pastisserie.API
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.0
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 8.0.0
dotnet add package Swashbuckle.AspNetCore --version 6.5.0

VALIDACIÓN:
- dotnet restore (sin errores)
- dotnet build (compilación exitosa)
- Verificar en archivos .csproj que las versiones sean correctas

SALIDA ESPERADA:
Todos los paquetes instalados y restaurados correctamente.
```

**YO VALIDO:**
```bash
dotnet restore
dotnet build
cat Pastisserie.Infrastructure/Pastisserie.Infrastructure.csproj
```

---

### PROMPT 0.4 - Crear Estructura de Carpetas Domain

```
[FASE 0 - TAREA 4] Crear estructura de carpetas en Domain Layer

CONTEXTO:
Domain Layer debe tener carpetas organizadas para entidades, enums, value objects, etc.

REQUISITOS:
Crear estas carpetas vacías en Pastisserie.Domain/:
- Entities/
- Enums/
- ValueObjects/
- Interfaces/
- Exceptions/

Crear archivo README.md en Domain explicando:
"Esta capa contiene el núcleo del negocio. NO debe tener dependencias externas.
Incluye: entidades, reglas de negocio, interfaces de repositorios."

VALIDACIÓN:
- tree Pastisserie.Domain/ debe mostrar las 5 carpetas
- README.md debe existir

SALIDA ESPERADA:
Estructura de carpetas creada en Domain Layer.
```

**YO VALIDO:**
```bash
tree Pastisserie.Domain/
```

---

### PROMPT 0.5 - Primer Commit

```
[FASE 0 - TAREA 5] Realizar primer commit de la estructura base

CONTEXTO:
Tenemos la estructura básica lista, es momento de versionarla.

REQUISITOS:
1. git add .
2. git commit -m "feat: initial project structure with Clean Architecture"
3. Crear archivo CHANGELOG.md con:
   ## [0.1.0] - 2026-02-20
   ### Added
   - Initial Clean Architecture structure
   - 4 layers: Domain, Application, Infrastructure, API
   - Base NuGet packages installed
   - Git configuration

VALIDACIÓN:
- git log debe mostrar el commit
- CHANGELOG.md debe existir

SALIDA ESPERADA:
Primer commit exitoso con estructura base.
```

**YO VALIDO:**
```bash
git log --oneline
cat CHANGELOG.md
```

---

## 📦 FASE 1: DOMAIN LAYER (Semana 1 - Días 1-2)

### PROMPT 1.1 - Crear Enumeraciones

```
[FASE 1 - TAREA 1] Crear todos los enums del dominio

CONTEXTO:
Los enums definen valores fijos que se usan en todo el sistema.
Son importantes porque garantizan que solo se usen valores válidos.

REQUISITOS:
Crear estos archivos en Pastisserie.Domain/Enums/:

1. UserRole.cs
public enum UserRole
{
    Cliente = 1,
    Administrador = 2,
    Domiciliario = 3
}

2. OrderStatus.cs
public enum OrderStatus
{
    PendientePago = 1,
    Pagado = 2,
    PagoRechazado = 3,
    EnPreparacion = 4,
    ListoParaEntrega = 5,
    EnCamino = 6,
    Entregado = 7,
    NoEntregado = 8,
    ReporteGenerado = 9,
    Cerrado = 10,
    Cancelado = 11
}

3. PaymentStatus.cs
public enum PaymentStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3,
    Refunded = 4
}

4. ReportStatus.cs
public enum ReportStatus
{
    Pendiente = 1,
    Resuelto = 2,
    Expirado = 3
}

5. ResolutionType.cs
public enum ResolutionType
{
    DevolucionPago = 1,
    DevolucionCompra = 2
}

6. NotificationType.cs
public enum NotificationType
{
    Email = 1,
    SMS = 2,
    Push = 3
}

REGLAS:
- Todos los enums deben tener namespace Pastisserie.Domain.Enums
- Cada valor debe tener un número explícito
- Agregar comentarios XML en valores importantes

VALIDACIÓN:
- dotnet build en Domain debe compilar sin errores
- Verificar que existan 6 archivos .cs en Enums/

SALIDA ESPERADA:
6 archivos de enumeraciones creados correctamente.
```

**YO VALIDO:**
```bash
cd Pastisserie.Domain
dotnet build
ls Enums/
```

**PIDO A OPENCODE QUE DOCUMENTE:**
```
"OpenCode, documenta los enums que acabas de crear:
1. ¿Qué es un enum y para qué sirve?
2. Explica cada enum (UserRole, OrderStatus, etc.)
3. ¿Por qué OrderStatus tiene 11 estados?
4. ¿Por qué es importante usar enums en vez de strings?"
```

---

### PROMPT 1.2 - Crear Value Objects

```
[FASE 1 - TAREA 2] Crear Value Objects: Money y Coordinates

CONTEXTO:
Los Value Objects son objetos inmutables que representan conceptos del dominio.
Se diferencian de las entidades porque no tienen identidad propia (no tienen Id).

REQUISITOS:
Crear en Pastisserie.Domain/ValueObjects/:

1. Money.cs
namespace Pastisserie.Domain.ValueObjects;

public class Money
{
    public decimal Amount { get; private set; }
    public string Currency { get; private set; }
    
    public Money(decimal amount, string currency = "COP")
    {
        if (amount < 0)
            throw new ArgumentException("El monto no puede ser negativo", nameof(amount));
            
        Amount = amount;
        Currency = currency;
    }
    
    // Equality members (override Equals y GetHashCode)
    public override bool Equals(object? obj)
    {
        if (obj is not Money other) return false;
        return Amount == other.Amount && Currency == other.Currency;
    }
    
    public override int GetHashCode() => HashCode.Combine(Amount, Currency);
}

2. Coordinates.cs
namespace Pastisserie.Domain.ValueObjects;

public class Coordinates
{
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    
    public Coordinates(double latitude, double longitude)
    {
        if (latitude < -90 || latitude > 90)
            throw new ArgumentException("Latitud inválida. Debe estar entre -90 y 90", nameof(latitude));
            
        if (longitude < -180 || longitude > 180)
            throw new ArgumentException("Longitud inválida. Debe estar entre -180 y 180", nameof(longitude));
            
        Latitude = latitude;
        Longitude = longitude;
    }
    
    public override bool Equals(object? obj)
    {
        if (obj is not Coordinates other) return false;
        return Latitude == other.Latitude && Longitude == other.Longitude;
    }
    
    public override int GetHashCode() => HashCode.Combine(Latitude, Longitude);
}

REGLAS:
- Propiedades con set privado (inmutabilidad)
- Validaciones en el constructor
- Implementar Equals y GetHashCode para comparaciones

VALIDACIÓN:
- dotnet build sin errores
- Verificar que existan 2 archivos en ValueObjects/

SALIDA ESPERADA:
2 Value Objects creados con validaciones.
```

**YO VALIDO:**
```bash
dotnet build
cat Pastisserie.Domain/ValueObjects/Money.cs
```

**PIDO DOCUMENTACIÓN:**
```
"OpenCode, explica:
1. ¿Qué es un Value Object?
2. ¿Por qué Money y Coordinates son inmutables?
3. ¿Qué diferencia hay entre Value Object y Entity?
4. ¿Por qué sobrescribimos Equals y GetHashCode?"
```

---

### PROMPT 1.3 - Crear Excepciones de Dominio

```
[FASE 1 - TAREA 3] Crear excepciones personalizadas del dominio

CONTEXTO:
Las excepciones personalizadas permiten manejar errores específicos del negocio
de forma clara y controlada.

REQUISITOS:
Crear en Pastisserie.Domain/Exceptions/:

1. DomainException.cs (base)
namespace Pastisserie.Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
    
    public DomainException(string message, Exception innerException) 
        : base(message, innerException) { }
}

2. InsufficientStockException.cs
namespace Pastisserie.Domain.Exceptions;

public class InsufficientStockException : DomainException
{
    public InsufficientStockException(string productName, int requested, int available)
        : base($"Stock insuficiente para '{productName}'. Solicitado: {requested}, Disponible: {available}")
    {
        ProductName = productName;
        RequestedQuantity = requested;
        AvailableQuantity = available;
    }
    
    public string ProductName { get; }
    public int RequestedQuantity { get; }
    public int AvailableQuantity { get; }
}

3. InvalidComunaException.cs
namespace Pastisserie.Domain.Exceptions;

public class InvalidComunaException : DomainException
{
    public InvalidComunaException(int comunaNumber)
        : base($"Comuna {comunaNumber} no está permitida. Solo se aceptan comunas 11 y 12.")
    {
        ComunaNumber = comunaNumber;
    }
    
    public int ComunaNumber { get; }
}

4. OutsideOperatingHoursException.cs
namespace Pastisserie.Domain.Exceptions;

public class OutsideOperatingHoursException : DomainException
{
    public OutsideOperatingHoursException(TimeSpan currentTime)
        : base($"Fuera de horario operativo. Hora actual: {currentTime:hh\\:mm}. Horario: 08:00 - 19:00")
    {
        CurrentTime = currentTime;
    }
    
    public TimeSpan CurrentTime { get; }
}

5. InvalidStateTransitionException.cs
namespace Pastisserie.Domain.Exceptions;

using Pastisserie.Domain.Enums;

public class InvalidStateTransitionException : DomainException
{
    public InvalidStateTransitionException(OrderStatus currentStatus, OrderStatus newStatus)
        : base($"Transición de estado inválida: {currentStatus} → {newStatus}")
    {
        CurrentStatus = currentStatus;
        NewStatus = newStatus;
    }
    
    public OrderStatus CurrentStatus { get; }
    public OrderStatus NewStatus { get; }
}

6. MaxQuantityExceededException.cs
namespace Pastisserie.Domain.Exceptions;

public class MaxQuantityExceededException : DomainException
{
    public MaxQuantityExceededException(string message) : base(message) { }
}

VALIDACIÓN:
- dotnet build sin errores
- Verificar que existan 6 archivos en Exceptions/
- Todas heredan de DomainException

SALIDA ESPERADA:
6 excepciones personalizadas creadas.
```

**YO VALIDO:**
```bash
dotnet build
ls Pastisserie.Domain/Exceptions/
```

---

### PROMPT 1.4 - Crear Entidad User

```
[FASE 1 - TAREA 4] Crear entidad User

CONTEXTO:
User es la entidad central que representa usuarios del sistema.
Puede ser Cliente, Administrador o Domiciliario según su rol.

REQUISITOS:
Crear Pastisserie.Domain/Entities/User.cs

namespace Pastisserie.Domain.Entities;

using Pastisserie.Domain.Enums;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navegación
    public Address? Address { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Order> DeliveryAssignments { get; set; } = new List<Order>();
    public ICollection<CartReservation> CartReservations { get; set; } = new List<CartReservation>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}

REGLAS:
- Guid como Id (NO int autoincremental)
- Email será único (se configura en Infrastructure)
- PasswordHash NUNCA password en texto plano
- Propiedades de navegación inicializadas como listas vacías
- DateTime en UTC

VALIDACIÓN:
- dotnet build (va a fallar porque Address, Order, etc. no existen aún - ESTO ES NORMAL)
- Verificar que User.cs existe

SALIDA ESPERADA:
Archivo User.cs creado. NO debe compilar aún (faltan otras entidades).
```

**YO VALIDO:**
```bash
cat Pastisserie.Domain/Entities/User.cs
# Esperamos error de compilación - es normal
```

**PIDO DOCUMENTACIÓN:**
```
"OpenCode, explica:
1. ¿Qué es una entidad en DDD?
2. ¿Por qué usamos Guid en vez de int?
3. ¿Qué son las propiedades de navegación (ICollection)?
4. ¿Por qué PasswordHash y no Password?
5. ¿Por qué DateTime.UtcNow?"
```

---

### PROMPT 1.5 - Crear Entidades Address y Barrio

```
[FASE 1 - TAREA 5] Crear entidades Address y Barrio

CONTEXTO:
Address representa la dirección única de cada usuario.
Barrio permite validar que el usuario esté en Comuna 11 o 12.

REQUISITOS:
Crear 2 archivos en Pastisserie.Domain/Entities/:

1. Barrio.cs
namespace Pastisserie.Domain.Entities;

public class Barrio
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ComunaNumber { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navegación
    public ICollection<Address> Addresses { get; set; } = new List<Address>();
}

2. Address.cs
namespace Pastisserie.Domain.Entities;

public class Address
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string AddressLine { get; set; } = string.Empty;
    public Guid BarrioId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navegación
    public User User { get; set; } = null!;
    public Barrio Barrio { get; set; } = null!;
}

REGLAS:
- Relación 1:1 entre User y Address (un usuario, una dirección)
- BarrioId es FK obligatoria
- Coordinates (Lat/Lon) necesarias para Haversine

VALIDACIÓN:
- Archivos creados
- Compilación va a seguir fallando (faltan más entidades)

SALIDA ESPERADA:
2 archivos creados: Address.cs y Barrio.cs
```

**YO VALIDO:**
```bash
ls Pastisserie.Domain/Entities/
```

---

### PROMPT 1.6 - Crear Entidades Category y Product

```
[FASE 1 - TAREA 6] Crear entidades Category y Product

CONTEXTO:
Category agrupa productos (Tortas, Postres, Bebidas).
Product es el catálogo de la pastelería.

REQUISITOS:
Crear 2 archivos:

1. Category.cs
namespace Pastisserie.Domain.Entities;

public class Category
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navegación
    public ICollection<Product> Products { get; set; } = new List<Product>();
}

2. Product.cs
namespace Pastisserie.Domain.Entities;

public class Product
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockReal { get; set; }
    public int StockReservado { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int? MaxQuantityPerOrder { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navegación
    public Category Category { get; set; } = null!;
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public Promotion? Promotion { get; set; }
}

REGLAS IMPORTANTES:
- StockReal: stock disponible
- StockReservado: stock en carritos (temporal)
- MaxQuantityPerOrder: null = sin límite, 10 = máximo 10 por pedido
- Price: precio ACTUAL (puede cambiar)
- IsActive: soft delete

VALIDACIÓN:
- Archivos creados
- Compilación aún fallará

SALIDA ESPERADA:
2 archivos: Category.cs y Product.cs
```

**YO VALIDO:**
```bash
ls Pastisserie.Domain/Entities/
```

---

### PROMPT 1.7 - Crear Entidad Promotion

```
[FASE 1 - TAREA 7] Crear entidad Promotion

CONTEXTO:
Promotion define descuentos en productos específicos.
Puede tener límite de compras por usuario (ej: solo una vez).

REQUISITOS:
Crear Pastisserie.Domain/Entities/Promotion.cs

namespace Pastisserie.Domain.Entities;

public class Promotion
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal DiscountPercentage { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? CompraMaximaPorUsuario { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navegación
    public Product Product { get; set; } = null!;
}

REGLAS:
- Relación 1:0..1 con Product (un producto puede tener 0 o 1 promoción)
- CompraMaximaPorUsuario: null = sin límite, 1 = solo una vez
- StartDate/EndDate: null = sin límite de fechas

VALIDACIÓN:
- Archivo creado

SALIDA ESPERADA:
Promotion.cs creado
```

---

### PROMPT 1.8 - Crear Entidades Order y OrderItem (COMPLEJO)

```
[FASE 1 - TAREA 8] Crear entidades Order y OrderItem

CONTEXTO:
Order es la entidad MÁS COMPLEJA del sistema.
Contiene toda la info del pedido: precios congelados, distancia, estado, etc.
OrderItem son los productos dentro del pedido.

REQUISITOS:
Crear 2 archivos:

1. Order.cs
namespace Pastisserie.Domain.Entities;

using Pastisserie.Domain.Enums;

public class Order
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty; // PAT-2026-00001
    public Guid CustomerId { get; set; }
    public OrderStatus Status { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    
    // Montos inmutables (congelados al crear pedido)
    public decimal Subtotal { get; set; }
    public double DistanciaKm { get; set; }
    public decimal CostoEnvio { get; set; }
    public decimal TotalFinal { get; set; }
    public decimal GananciaDomiciliario { get; set; }
    
    // Snapshot de dirección (por si usuario la cambia después)
    public string DeliveryAddressLine { get; set; } = string.Empty;
    public string DeliveryBarrio { get; set; } = string.Empty;
    public double DeliveryLatitude { get; set; }
    public double DeliveryLongitude { get; set; }
    
    // Pago
    public string PaymentMethod { get; set; } = string.Empty;
    public string PaymentTransactionId { get; set; } = string.Empty;
    
    // Logística
    public Guid? DeliveryPersonId { get; set; }
    public DateTime? AssignedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    
    // Auditoría
    public string? CustomerNotes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navegación
    public User Customer { get; set; } = null!;
    public User? DeliveryPerson { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<OrderStateHistory> StateHistory { get; set; } = new List<OrderStateHistory>();
    public OrderReport? Report { get; set; }
    public Invoice? Invoice { get; set; }
}

2. OrderItem.cs
namespace Pastisserie.Domain.Entities;

public class OrderItem
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    
    // Snapshot inmutable del producto
    public string ProductName { get; set; } = string.Empty;
    public decimal PrecioUnitarioHistorico { get; set; }
    public int Quantity { get; set; }
    public decimal Subtotal { get; set; }
    
    public string? CustomerNote { get; set; }
    
    // Navegación
    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}

REGLAS CRÍTICAS:
- OrderNumber: único, formato PAT-YYYY-XXXXX
- Status: usa enum OrderStatus (11 estados)
- Snapshot de dirección: NO es FK, es copia de texto
- PrecioUnitarioHistorico: precio congelado, NO usar Product.Price
- Subtotal en OrderItem: Quantity × PrecioUnitarioHistorico

VALIDACIÓN:
- Archivos creados

SALIDA ESPERADA:
Order.cs y OrderItem.cs creados
```

**PIDO DOCUMENTACIÓN:**
```
"OpenCode, explica:
1. ¿Por qué Order tiene tantas propiedades?
2. ¿Qué significa 'inmutabilidad de precios'?
3. ¿Por qué guardamos snapshot de dirección?
4. ¿Qué diferencia hay entre Subtotal (Order) y Subtotal (OrderItem)?
5. ¿Por qué DeliveryPersonId es nullable?"
```

---

### PROMPT 1.9 - Crear Entidad OrderStateHistory

```
[FASE 1 - TAREA 9] Crear entidad OrderStateHistory

CONTEXTO:
Cada cambio de estado del pedido se registra aquí.
Esto permite auditar quién cambió el estado y cuándo.

REQUISITOS:
Crear Pastisserie.Domain/Entities/OrderStateHistory.cs

namespace Pastisserie.Domain.Entities;

using Pastisserie.Domain.Enums;

public class OrderStateHistory
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public OrderStatus PreviousStatus { get; set; }
    public OrderStatus NewStatus { get; set; }
    public Guid UserId { get; set; }
    public UserRole UserRole { get; set; }
    public string? Comment { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    
    // Navegación
    public Order Order { get; set; } = null!;
    public User User { get; set; } = null!;
}

REGLAS:
- Registro obligatorio en CADA cambio de estado
- UserId: quién hizo el cambio (admin, domiciliario, sistema)
- Comment: opcional, para justificar el cambio

VALIDACIÓN:
- Archivo creado

SALIDA ESPERADA:
OrderStateHistory.cs creado
```

---

### PROMPT 1.10 - Crear Entidades OrderReport e Invoice

```
[FASE 1 - TAREA 10] Crear entidades OrderReport e Invoice

CONTEXTO:
OrderReport: cuando un pedido no se entrega, se crea un reporte.
Invoice: factura PDF generada al pagar.

REQUISITOS:
Crear 2 archivos:

1. OrderReport.cs
namespace Pastisserie.Domain.Entities;

using Pastisserie.Domain.Enums;

public class OrderReport
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public DateTime ReportDate { get; set; } = DateTime.UtcNow;
    public DateTime DeadlineDate { get; set; }
    public ReportStatus Status { get; set; }
    public ResolutionType? ResolutionType { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public Guid? ResolvedByUserId { get; set; }
    public string? ResolutionNotes { get; set; }
    
    // Navegación
    public Order Order { get; set; } = null!;
    public User? ResolvedBy { get; set; }
}

2. Invoice.cs
namespace Pastisserie.Domain.Entities;

public class Invoice
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty; // PAT-2026-00001
    public string PdfPath { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    public bool EmailSent { get; set; }
    public DateTime? EmailSentAt { get; set; }
    
    // Navegación
    public Order Order { get; set; } = null!;
}

REGLAS:
- Relación 1:0..1 con Order (no todos los pedidos tienen reporte/factura)
- DeadlineDate: ReportDate + 3 días
- InvoiceNumber: mismo formato que OrderNumber

VALIDACIÓN:
- Archivos creados

SALIDA ESPERADA:
OrderReport.cs e Invoice.cs creados
```

---

### PROMPT 1.11 - Crear Entidad Review

```
[FASE 1 - TAREA 11] Crear entidad Review

CONTEXTO:
Clientes pueden dejar reseñas de productos que compraron.
Requiere moderación por admin antes de mostrarse públicamente.

REQUISITOS:
Crear Pastisserie.Domain/Entities/Review.cs

namespace Pastisserie.Domain.Entities;

public class Review
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Guid UserId { get; set; }
    public Guid OrderId { get; set; }
    public int Rating { get; set; } // 1-5
    public string Comment { get; set; } = string.Empty;
    public bool IsApproved { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navegación
    public Product Product { get; set; } = null!;
    public User User { get; set; } = null!;
    public Order Order { get; set; } = null!;
}

REGLAS:
- Rating: 1-5 (se valida en Application layer)
- IsApproved: false por defecto (moderación)
- OrderId: garantiza que el usuario compró el producto

VALIDACIÓN:
- Archivo creado

SALIDA ESPERADA:
Review.cs creado
```

---

### PROMPT 1.12 - Crear Entidades CartReservation y Notification

```
[FASE 1 - TAREA 12] Crear entidades CartReservation y Notification

CONTEXTO:
CartReservation: reserva temporal de stock (5 minutos).
Notification: registro de emails/SMS enviados.

REQUISITOS:
Crear 2 archivos:

1. CartReservation.cs
namespace Pastisserie.Domain.Entities;

public class CartReservation
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public DateTime ReservedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; }
    
    // Navegación
    public User User { get; set; } = null!;
    public Product Product { get; set; } = null!;
}

2. Notification.cs
namespace Pastisserie.Domain.Entities;

using Pastisserie.Domain.Enums;

public class Notification
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public NotificationType Type { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsSent { get; set; } = false;
    public DateTime? SentAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navegación
    public User User { get; set; } = null!;
}

REGLAS:
- ExpiresAt: ReservedAt + 5 minutos
- Type: Email, SMS o Push

VALIDACIÓN:
- Archivos creados
- AHORA DEBE COMPILAR: dotnet build

SALIDA ESPERADA:
CartReservation.cs y Notification.cs creados.
Domain Layer COMPLETO y compilando.
```

**YO VALIDO (IMPORTANTE):**
```bash
cd Pastisserie.Domain
dotnet build
# DEBE compilar SIN ERRORES

ls Entities/
# DEBE listar 14 archivos
```

---

### PROMPT 1.13 - Crear Interfaces de Repositorios

```
[FASE 1 - TAREA 13] Crear interfaces de repositorios

CONTEXTO:
Las interfaces definen el "contrato" de cómo se accede a los datos.
Se implementan en Infrastructure pero se definen en Domain.

REQUISITOS:
Crear en Pastisserie.Domain/Interfaces/:

1. IRepository.cs (genérico)
namespace Pastisserie.Domain.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(Guid id);
}

2. IUnitOfWork.cs
namespace Pastisserie.Domain.Interfaces;

using Microsoft.EntityFrameworkCore.Storage;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<IDbContextTransaction> BeginTransactionAsync();
}

3. IProductRepository.cs
namespace Pastisserie.Domain.Interfaces;

using Pastisserie.Domain.Entities;

public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetActiveProductsAsync();
    Task<Product?> GetByIdWithCategoryAsync(Guid id);
    Task<IEnumerable<Product>> SearchProductsAsync(string query);
}

4. IOrderRepository.cs
namespace Pastisserie.Domain.Interfaces;

using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Enums;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetByOrderNumberAsync(string orderNumber);
    Task<Order?> GetByTransactionIdAsync(string transactionId);
    Task<IEnumerable<Order>> GetOrdersByUserIdAsync(Guid userId);
    Task<IEnumerable<Order>> GetOrdersByStatusAsync(OrderStatus status);
}

5. IUserRepository.cs
namespace Pastisserie.Domain.Interfaces;

using Pastisserie.Domain.Entities;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
}

6. IBarrioRepository.cs
namespace Pastisserie.Domain.Interfaces;

using Pastisserie.Domain.Entities;

public interface IBarrioRepository : IRepository<Barrio>
{
    Task<IEnumerable<Barrio>> GetByComunaAsync(int comunaNumber);
}

VALIDACIÓN:
- dotnet build (puede fallar por Microsoft.EntityFrameworkCore.Storage)
- Agregar en Domain.csproj:
  <PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.0" />
- dotnet restore && dotnet build

SALIDA ESPERADA:
6 interfaces creadas y compilando.
```

**YO VALIDO:**
```bash
cd Pastisserie.Domain
dotnet add package Microsoft.EntityFrameworkCore --version 8.0.0
dotnet build
```

---

### PROMPT 1.14 - Commit de Domain Layer Completo

```
[FASE 1 - TAREA 14] Commit de Domain Layer completo

CONTEXTO:
Domain Layer está 100% completo. Es momento de versionarlo.

REQUISITOS:
1. Verificar archivos creados:
   - 6 enums
   - 2 value objects
   - 6 excepciones
   - 14 entidades
   - 6 interfaces

2. git add Pastisserie.Domain/
3. git commit -m "feat(domain): complete Domain Layer with 14 entities, 6 enums, value objects and interfaces"
4. Actualizar CHANGELOG.md:
   ## [0.2.0] - 2026-02-XX
   ### Added
   - Domain Layer: 14 entities
   - Domain Layer: 6 enums (UserRole, OrderStatus, etc.)
   - Domain Layer: 2 value objects (Money, Coordinates)
   - Domain Layer: 6 domain exceptions
   - Domain Layer: 6 repository interfaces

VALIDACIÓN:
- git log --oneline debe mostrar el nuevo commit
- git diff HEAD~1 debe mostrar todos los archivos de Domain

SALIDA ESPERADA:
Domain Layer versionado correctamente.
```

**YO VALIDO:**
```bash
git log --oneline
git show --stat
```

**PIDO DOCUMENTACIÓN FINAL DE FASE 1:**
```
"OpenCode, documenta el Domain Layer completo:
1. ¿Qué archivos creamos en total? (lista)
2. ¿Cuál es la entidad más compleja y por qué?
3. ¿Cómo se relacionan las entidades entre sí? (diagrama de texto)
4. ¿Qué conceptos de DDD aplicamos?
5. ¿Por qué Domain NO tiene dependencias externas?"
```

---

## 🗄️ FASE 2: INFRASTRUCTURE LAYER (Semana 1-2)

### PROMPT 2.1 - Crear ApplicationDbContext

```
[FASE 2 - TAREA 1] Crear ApplicationDbContext

CONTEXTO:
DbContext es la "puerta de entrada" a la base de datos.
Define qué tablas existen (DbSet) y cómo se configuran.

REQUISITOS:
Crear Pastisserie.Infrastructure/Data/ApplicationDbContext.cs

namespace Pastisserie.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using Pastisserie.Domain.Entities;
using System.Reflection;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    
    // DbSets (las 14 tablas)
    public DbSet<User> Users { get; set; }
    public DbSet<Address> Addresses { get; set; }
    public DbSet<Barrio> Barrios { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Promotion> Promotions { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<OrderStateHistory> OrderStateHistories { get; set; }
    public DbSet<OrderReport> OrderReports { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<CartReservation> CartReservations { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Aplicar todas las configuraciones del assembly
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}

REGLAS:
- DbSet por cada entidad
- ApplyConfigurationsFromAssembly busca automáticamente las configuraciones

VALIDACIÓN:
- dotnet build (compilará)
- Verificar que ApplicationDbContext.cs existe

SALIDA ESPERADA:
DbContext creado con 14 DbSets.
```

**YO VALIDO:**
```bash
cat Pastisserie.Infrastructure/Data/ApplicationDbContext.cs
dotnet build
```

---

### PROMPT 2.2 - Crear Carpeta Configurations

```
[FASE 2 - TAREA 2] Crear estructura para Entity Configurations

CONTEXTO:
Las configuraciones de entidades definen las reglas de la base de datos:
primary keys, longitudes, relaciones, índices, etc.

REQUISITOS:
1. Crear carpeta: Pastisserie.Infrastructure/Data/Configurations/
2. Crear archivo README.md en esa carpeta explicando:
   "Las Entity Configurations usan Fluent API para configurar:
   - Primary Keys
   - Required fields
   - Max length de strings
   - Precision de decimales
   - Foreign keys
   - Índices
   - Unique constraints"

VALIDACIÓN:
- Carpeta creada
- README.md existe

SALIDA ESPERADA:
Estructura preparada para configuraciones.
```

---

### PROMPT 2.3 - Configuración de User

```
[FASE 2 - TAREA 3] Crear configuración de entidad User

CONTEXTO:
UserConfiguration define cómo se almacena User en la base de datos.

REQUISITOS:
Crear Pastisserie.Infrastructure/Data/Configurations/UserConfiguration.cs

namespace Pastisserie.Infrastructure.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Enums;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Primary Key
        builder.HasKey(u => u.Id);
        
        // Properties
        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(u => u.PhoneNumber)
            .IsRequired()
            .HasMaxLength(20);
            
        builder.Property(u => u.Role)
            .IsRequired()
            .HasConversion<int>(); // Enum a int
            
        builder.Property(u => u.IsActive)
            .HasDefaultValue(true);
            
        builder.Property(u => u.CreatedAt)
            .IsRequired();
            
        builder.Property(u => u.UpdatedAt)
            .IsRequired();
        
        // Indexes
        builder.HasIndex(u => u.Email)
            .IsUnique();
            
        builder.HasIndex(u => u.Role);
        
        // Relationships
        builder.HasOne(u => u.Address)
            .WithOne(a => a.User)
            .HasForeignKey<Address>(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(u => u.Orders)
            .WithOne(o => o.Customer)
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasMany(u => u.DeliveryAssignments)
            .WithOne(o => o.DeliveryPerson)
            .HasForeignKey(o => o.DeliveryPersonId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

REGLAS IMPORTANTES:
- Email único (índice unique)
- Enum a int con HasConversion
- DeleteBehavior.Restrict en Orders (no borrar usuario si tiene pedidos)
- DeleteBehavior.Cascade en Address (borrar dirección si se borra usuario)

VALIDACIÓN:
- Archivo creado
- dotnet build

SALIDA ESPERADA:
UserConfiguration.cs creado y compilando.
```

**PIDO DOCUMENTACIÓN:**
```
"OpenCode, explica:
1. ¿Qué es Fluent API en EF Core?
2. ¿Por qué HasMaxLength?
3. ¿Qué diferencia hay entre Cascade y Restrict?
4. ¿Por qué convertimos enum a int?"
```

---

**[CONTINÚA CON MÁS PROMPTS...]**

Debido al límite de espacio, voy a crear un archivo separado con el resto del protocolo completo.

---

## 📌 ESTRUCTURA COMPLETA DEL PROTOCOLO

El protocolo completo incluirá **~120 prompts** distribuidos así:

✅ **FASE 0:** Setup (5 prompts) - COMPLETO ARRIBA  
✅ **FASE 1:** Domain (14 prompts) - COMPLETO ARRIBA  
⏳ **FASE 2:** Infrastructure (20 prompts)  
⏳ **FASE 3:** Application (18 prompts)  
⏳ **FASE 4:** API (22 prompts)  
⏳ **FASE 5:** Servicios Externos (12 prompts)  
⏳ **FASE 6:** Seguridad (10 prompts)  
⏳ **FASE 7:** Pagos (8 prompts)  
⏳ **FASE 8:** Testing (10 prompts)

---

## 🎓 CÓMO USAR ESTE PROTOCOLO

### Paso 1: Configura OpenCode en Antigravity
1. Abre Antigravity
2. Configura MCP para acceder al filesystem
3. Asegúrate de tener contexto del proyecto

### Paso 2: Ejecución Secuencial
```
TÚ → Copias PROMPT X.Y completo
  ↓
OPENCODE → Ejecuta (crea archivos, código)
  ↓
TÚ → Validas (compilas, pruebas)
  ↓
TÚ → Pides documentación
  ↓
OPENCODE → Explica conceptos
  ↓
TÚ → Aprendes y pasas al siguiente
```

### Paso 3: Validación Continua
Después de cada 3-5 prompts:
```bash
dotnet build
git status
git add .
git commit -m "feat: descripción de lo completado"
```

### Paso 4: Documentación
Cada 5 prompts, pide:
```
"OpenCode, crea un documento de aprendizaje sobre lo último que hicimos:
1. ¿Qué creamos?
2. ¿Por qué?
3. ¿Cómo funciona?
4. ¿Qué aprendizajes clave hay?
5. ¿Cómo se relaciona con Clean Architecture?"
```

---

## 📊 TRACKING DE PROGRESO

Usa esta tabla en Notion:

| Fase | Prompts | Completados | % |
|------|---------|-------------|---|
| FASE 0: Setup | 5 | 0 | 0% |
| FASE 1: Domain | 14 | 0 | 0% |
| FASE 2: Infrastructure | 20 | 0 | 0% |
| FASE 3: Application | 18 | 0 | 0% |
| FASE 4: API | 22 | 0 | 0% |
| FASE 5: Servicios | 12 | 0 | 0% |
| FASE 6: Seguridad | 10 | 0 | 0% |
| FASE 7: Pagos | 8 | 0 | 0% |
| FASE 8: Testing | 10 | 0 | 0% |
| **TOTAL** | **119** | **0** | **0%** |

---

¿Te gustaría que continúe generando el resto de las fases con los ~100 prompts restantes?
