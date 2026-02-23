# 🏗️ ARCHITECTURE OVERVIEW - PastisserieAPI

> **Versión:** 1.0  
> **Fecha:** 22 de febrero de 2026  
> **Proyecto:** PastisserieAPI - Sistema de Gestión para Pastelería  
> **Arquitectura:** Clean Architecture (Onion Architecture)

---

## 1. DIAGRAMA DE ARQUITECTURA

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                           PRESENTATION LAYER                                 │
│  ┌─────────────────────────────────────────────────────────────────────┐    │
│  │                         Pastisserie.API                             │    │
│  │  ┌────────────┐ ┌────────────┐ ┌────────────┐ ┌────────────────┐  │    │
│  │  │Controllers │ │ Middleware │ │ Validators │ │   Models      │  │    │
│  │  └────────────┘ └────────────┘ └────────────┘ └────────────────┘  │    │
│  └─────────────────────────────────────────────────────────────────────┘    │
└────────────────────────────────┬────────────────────────────────────────────┘
                                 │ DEPENDE
                                 ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                         APPLICATION LAYER                                    │
│  ┌─────────────────────────────────────────────────────────────────────┐    │
│  │                     Pastisserie.Application                          │    │
│  │  ┌────────────┐ ┌────────────┐ ┌────────────┐ ┌────────────────┐  │    │
│  │  │  Commands  │ │  Queries   │ │   DTOs     │ │  Validators    │  │    │
│  │  │ (MediatR)  │ │ (MediatR)  │ │            │ │ (Fluent)       │  │    │
│  │  └────────────┘ └────────────┘ └────────────┘ └────────────────┘  │    │
│  │  ┌────────────┐ ┌────────────┐                                     │    │
│  │  │ Interfaces │ │  Services  │                                     │    │
│  │  └────────────┘ └────────────┘                                     │    │
│  └─────────────────────────────────────────────────────────────────────┘    │
└────────────────────────────────┬────────────────────────────────────────────┘
                                 │ DEPENDE
                                 ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                           DOMAIN LAYER                                       │
│  ┌─────────────────────────────────────────────────────────────────────┐    │
│  │                       Pastisserie.Domain                             │    │
│  │  ┌────────────┐ ┌────────────┐ ┌────────────┐ ┌────────────────┐  │    │
│  │  │ Entities   │ │  Enums     │ │ValueObjects│ │  Interfaces   │  │    │
│  │  │            │ │            │ │            │ │ (Repositorios)│  │    │
│  │  └────────────┘ └────────────┘ └────────────┘ └────────────────┘  │    │
│  │  ┌────────────┐                                                         │    │
│  │  │Exceptions  │                                                         │    │
│  │  └────────────┘                                                         │    │
│  └─────────────────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────────────────┘
                                 ▲
                                 │ IMPLEMENTA
┌────────────────────────────────┴────────────────────────────────────────────┐
│                        INFRASTRUCTURE LAYER                                 │
│  ┌─────────────────────────────────────────────────────────────────────┐    │
│  │                   Pastisserie.Infrastructure                         │    │
│  │  ┌────────────┐ ┌────────────┐ ┌────────────┐ ┌────────────────┐  │    │
│  │  │  DbContext │ │Repositories│ │ Configs    │ │    Services   │  │    │
│  │  │  (EF Core) │ │            │ │ (Fluent)   │ │ (Email, PDF,  │  │    │
│  │  │            │ │            │ │            │ │  Wompi, Auth) │  │    │
│  │  └────────────┘ └────────────┘ └────────────┘ └────────────────┘  │    │
│  └─────────────────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────────────────┘
```

---

## 2. FLUJO DE DEPENDENCIAS

```
┌──────────────────────────────────────────────────────────────────────────────┐
│                           DIRECCIÓN DE DEPENDENCIAS                         │
├──────────────────────────────────────────────────────────────────────────────┤
│                                                                              │
│   API ───────► Application ───────► Domain ◄─────── Infrastructure        │
│                                                                              │
│   ✓ API depende de Application e Infrastructure                             │
│   ✓ Application depende solo de Domain                                      │
│   ✓ Domain NO depende de ninguna capa (CORE PURO)                           │
│   ✓ Infrastructure implementa interfaces de Domain                          │
│                                                                              │
│   *** NO EXISTEN REFERENCIAS CIRCULARES ***                                 │
│                                                                              │
└──────────────────────────────────────────────────────────────────────────────┘
```

---

## 3. DESCRIPCIÓN DE CAPAS

### 3.1 Domain Layer (`Pastisserie.Domain`)

**Responsabilidad:** Contains the core business logic and rules. This layer has NO external dependencies.

| Carpeta | Propósito | Ejemplos |
|---------|-----------|----------|
| `Entities/` | Objetos de negocio con identidad | User, Order, Product, Category |
| `Enums/` | Valores fijos del dominio | UserRole, OrderStatus, PaymentStatus |
| `ValueObjects/` | Objetos inmutables sin identidad | Money, Coordinates |
| `Interfaces/` | Contratos para repositorios | IUserRepository, IOrderRepository |
| `Exceptions/` | Excepciones específicas del dominio | InsufficientStockException |

**Reglas:**
- ✅ NO tiene dependencias externas (Entity Framework, etc.)
- ✅ Todas las entidades tienen `Id` como clave primaria
- ✅ Value Objects son inmutables (setters privados)
- ✅ Las interfaces definen el comportamiento, no la implementación

### 3.2 Application Layer (`Pastisserie.Application`)

**Responsabilidad:** Contains use cases, business rules orchestration, and application-specific logic.

| Carpeta | Propósito | Ejemplos |
|---------|-----------|----------|
| `Commands/` | Acciones que modifican datos (CQRS) | RegisterUserCommand, CreateOrderCommand |
| `Queries/` | Consultas que leen datos (CQRS) | GetProductsQuery, GetOrdersQuery |
| `DTOs/` | Data Transfer Objects | RegisterDto, ProductDto, OrderDto |
| `Validators/` | Validaciones con FluentValidation | RegisterValidator, CheckoutValidator |
| `Interfaces/` | Contratos de servicios | IAuthService, IEmailService, IPaymentService |
| `Services/` | Implementaciones de servicios específicos |
| `Implementations/` | Implementaciones de interfaces |

**Patrones Utilizados:**
- **CQRS** (Command Query Responsibility Segregation) con MediatR
- **FluentValidation** para validaciones
- **AutoMapper** para mapeo DTO ↔ Entidades

### 3.3 Infrastructure Layer (`Pastisserie.Infrastructure`)

**Responsabilidad:** Contains implementations that interact with external resources (Database, Email, Payment Gateway, etc.)

| Carpeta | Propósito | Ejemplos |
|---------|-----------|----------|
| `Persistence/` | Entity Framework Core | ApplicationDbContext |
| `Repositories/` | Implementaciones de repositorios | UserRepository, OrderRepository |
| `Configurations/` | Configuraciones de entidades EF | UserConfiguration, OrderConfiguration |
| `Services/` | Implementaciones de servicios externos | EmailService, PdfGeneratorService, MercadoPagoPaymentService |
| `Seeding/` | Datos iniciales de la aplicación | BarriosSeeder, CategoriesSeeder |

**Dependencias Externas:**
- Microsoft.EntityFrameworkCore.SqlServer
- BCrypt.Net-Next (encriptación)
- iTextSharp / QuestPDF (PDF)
- System.Net.Mail (SMTP)

### 3.4 API Layer (`Pastisserie.API`)

**Responsabilidad:** Entry point for HTTP requests. Handles HTTP concerns (routing, serialization, authentication).

| Carpeta | Propósito | Ejemplos |
|---------|-----------|----------|
| `Controllers/` | Controladores API REST | AuthController, ProductsController, OrdersController |
| `Middlewares/` | Componentes de procesamiento de requests | ExceptionMiddleware |
| `Validators/` | Validadores específicos de API (opcional) |
| `Models/` | Modelos de request/response específicos de API |
| `Extensions/` | Extensiones de IServiceCollection |
| `Configuration/` | Configuración de appsettings |

**Características:**
- JWT Bearer Authentication
- Swagger/OpenAPI Documentation
- Global Exception Handling
- CORS Configuration
- Health Checks

---

## 4. CONVENCIONES DE NAMING

### 4.1 Proyectos y Solución

| Elemento | Convención | Ejemplo |
|----------|------------|---------|
| Solución | PascalCase + .sln | Pastisserie.sln |
| Proyecto | PascalCase | Pastisserie.Domain |
| Namespace | Pastisserie.{Capa} | Pastisserie.Domain.Entities |

### 4.2 Entidades

| Elemento | Convención | Ejemplo |
|----------|------------|---------|
| Entidad | PascalCase, singular | User, Order, Product |
| Propiedades | PascalCase | FirstName, OrderId |
| Métodos | PascalCase + verbo | CreateOrder(), CalculateTotal() |
| Campos privados | _camelCase | _userRepository |

### 4.3 DTOs

| Tipo DTO | Sufijo | Ejemplo |
|----------|--------|---------|
| Request | RequestDto o Dto | CreateUserRequestDto |
| Response | ResponseDto | UserResponseDto |
| Create | CreateDto | CreateProductDto |
| Update | UpdateDto | UpdateProductDto |

### 4.4 Commands y Queries (MediatR)

| Tipo | Convención | Ejemplo |
|------|------------|---------|
| Command | {Accion}{Entidad}Command | RegisterUserCommand |
| Handler | {Accion}{Entidad}Handler | RegisterUserHandler |
| Query | {Accion}{Entidad}Query | GetProductsQuery |

### 4.5 Interfaces

| Tipo | Prefijo | Ejemplo |
|------|---------|---------|
| Repositorio | I + Entidad + Repository | IUserRepository |
| Servicio | I + Nombre + Service | IEmailService |
| Unit of Work | IUnitOfWork | IUnitOfWork |

---

## 5. ESTÁNDARES DE CÓDIGO

### 5.1 Principios SOLID

```
✓ Single Responsibility: Cada clase tiene una única responsabilidad
✓ Open/Closed: Abierto para extensión, cerrado para modificación
✓ Liskov Substitution: Sustitución de implementaciones sin alterar comportamiento
✓ Interface Segregation: Interfaces pequeñas y específicas
✓ Dependency Inversion: Depender de abstracciones, no de concreciones
```

### 5.2 Reglas de Codificación

| Regla | Estándar |
|-------|----------|
| **Properties** | Auto-property preferred: `public string Name { get; set; }` |
| **Constructors** | Dependency Injection por constructor |
| **Async** | Siempre async para operaciones I/O |
| **Null** | Usar null-conditional operator: `?.` |
| **Strings** | Usar interpolation: `$"Hello {name}"` |
| **Enums** | Siempre con valor numérico explícito |
| **Exceptions** | Usar excepciones personalizadas del dominio |

### 5.3 Estructura de Archivos

```csharp
// Archivo: Pastisserie.Domain/Entities/User.cs

namespace Pastisserie.Domain.Entities;

public class User
{
    // Propiedades
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    
    // Propiedades de navegación
    public Address? Address { get; set; }
    
    // Constructores
    public User() { }
    
    public User(string email)
    {
        Email = email ?? throw new ArgumentNullException(nameof(email));
    }
    
    // Métodos de dominio
    public void UpdateEmail(string newEmail)
    {
        // Validaciones del dominio
        if (string.IsNullOrWhiteSpace(newEmail))
            throw new DomainException("Email inválido");
            
        Email = newEmail;
    }
}
```

### 5.4 Patrones de Diseño

| Patrón | Uso |
|--------|-----|
| **Repository** | Abstraer acceso a datos |
| **Unit of Work** | Transacciones atómicas |
| **Factory** | Creación de objetos complejos |
| **Builder** | Construcción de objetos con muchos parámetros |
| **Mediator** | Desacoplar componentes (CQRS) |

---

## 6. FLUJO DE UNA PETICIÓN HTTP

```
┌─────────────┐     ┌─────────────┐     ┌─────────────┐     ┌─────────────┐
│   Cliente   │────▶│   API       │────▶│  Application│────▶│   Domain    │
│  (Frontend) │     │ Controller  │     │   Handler   │     │  Entities   │
└─────────────┘     └─────────────┘     └─────────────┘     └─────────────┘
       │                   │                   │                   │
       │                   │                   │                   │
       │            ┌──────┴──────┐      ┌──────┴──────┐           │
       │            │  Middleware │      │  Validator  │           │
       │            │ (Exception) │      │             │           │
       │            └─────────────┘      └─────────────┘           │
       │                   │                                       │
       │◀──────────────────┴───────────────────────────────────────┘
       │            Response (JSON)
```

**Ejemplo: Crear un pedido**

1. **Client** → POST `/api/orders/checkout` con JSON
2. **API Controller** → Recibe request, valida modelo
3. **MediatR Command** → CreateOrderCommand
4. **Handler** → Orchestrates:
   - Valida reglas de negocio (FluentValidation)
   - Calcula distancia (Haversine)
   - Crea pedido (Repository)
   - Genera transacción Mercado Pago
5. **Response** → URL de pago o error

---

## 7. CONFIGURACIÓN DE CONEXIONES

### 7.1 Connection String (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=PastisserieDB;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

### 7.2 Dependency Injection

```csharp
// Pastisserie.API/Program.cs

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddMediatR(cfg => 
    cfg.RegisterServicesFromAssembly(typeof(CreateOrderCommandHandler).Assembly));
```

---

## 8. REGISTRO DE COMPONENTES

### Domain Layer - Sin dependencias externas

```
Pastisserie.Domain/
├── Entities/       (14 entidades)
├── Enums/          (6 enums)
├── ValueObjects/   (2: Money, Coordinates)
├── Interfaces/     (~14 interfaces de repositorio)
└── Exceptions/     (~10 excepciones personalizadas)
```

### Application Layer - Depende de Domain

```
Pastisserie.Application/
├── Commands/       (~15 Commands)
├── Queries/        (~10 Queries)
├── DTOs/           (~20 DTOs)
├── Validators/     (~10 Validators)
├── Interfaces/     (IAuthService, IEmailService, etc.)
└── Services/
```

### Infrastructure Layer - Depende de Domain + Application

```
Pastisserie.Infrastructure/
├── Persistence/    (ApplicationDbContext)
├── Repositories/  (~14 repositorios concretos)
├── Configurations/(~14 configuraciones EF)
├── Services/      (Email, PDF, MercadoPago, Auth)
└── Seeding/       (Datos iniciales)
```

### API Layer - Depende de Application + Infrastructure

```
Pastisserie.API/
├── Controllers/   (~9 Controllers)
├── Middlewares/  (Exception handling)
├── Extensions/   (DI extensions)
└── Configuration/
```

---

## 9. REFERENCIAS CRUZADAS

### Pastisserie.Domain.csproj
```xml
<!-- SIN PackageReferences - Capa pura -->
```

### Pastisserie.Application.csproj
```xml
<PackageReference Include="AutoMapper.Extensions.Microsoft.DependencyInjection" Version="12.0.1" />
<PackageReference Include="FluentValidation.DependencyInjectionExtensions" Version="11.9.0" />
<PackageReference Include="MediatR" Version="12.2.0" />
<ProjectReference Include="..\Pastisserie.Domain\Pastisserie.Domain.csproj" />
```

### Pastisserie.Infrastructure.csproj
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.0" />
<PackageReference Include="BCrypt.Net-Next" Version="4.0.3" />
<ProjectReference Include="..\Pastisserie.Domain\Pastisserie.Domain.csproj" />
<ProjectReference Include="..\Pastisserie.Application\Pastisserie.Application.csproj" />
```

### Pastisserie.API.csproj
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.0" />
<PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="8.0.0" />
<PackageReference Include="Swashbuckle.AspNetCore" Version="6.5.0" />
<ProjectReference Include="..\Pastisserie.Application\Pastisserie.Application.csproj" />
<ProjectReference Include="..\Pastisserie.Infrastructure\Pastisserie.Infrastructure.csproj" />
```

---

## 10. RECURSOS ADICIONALES

### Documentación del Proyecto

- **[Pastisserie.md](Pastisserie.md)** - Especificación técnica completa
- **[Protocolo-OpenCode-PastisserieAPI.md](Protocolo-OpenCode-PastisserieAPI.md)** - Protocolo de desarrollo
- **[PastisserieAPI_Tareas_Notion.csv](PastisserieAPI_Tareas_Notion.csv)** - Listado de tareas

### Reglas de Negocio Críticas

| Regla | Descripción |
|-------|-------------|
| RG-02 | Solo Comuna 11 y 12 (Laureles-Estadio, La América) |
| R2 | Horario operativo 8AM-7PM |
| RN-01 | Reserva temporal de stock (5 minutos) |
| RN-02 | Límites: 10 unidades/producto, 20 unidades/pedido |
| RN-03 | Inmutabilidad de precios |

---

*Documento generado automáticamente durante la FASE 0 - Setup Inicial*
*Última actualización: 22 de febrero de 2026*
