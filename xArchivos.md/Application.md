# PastisserieAPI - Capa de Aplicación (Application Layer)

## Índice de Contenidos

1. [Visión General](#visión-general)
2. [Arquitectura de la Capa Application](#arquitectura-de-la-capa-application)
3. [Flujo de Request](#flujo-de-request)
4. [Commands (Comandos)](#commands-comandos)
5. [Queries (Consultas)](#queries-consultas)
6. [DTOs (Data Transfer Objects)](#dtos-data-transfer-objects)
7. [Validadores](#validadores)
8. [Interfaces de Servicios Externos](#interfaces-de-servicios-externos)
9. [Dependencias](#dependencias)
10. [Diagrama de Arquitectura](#diagrama-de-arquitectura)

---

## Visión General

La **Capa de Aplicación** actúa como intermediario entre la capa de presentación (Controllers) y la capa de dominio. Su responsabilidad principal es **orquestar** los casos de uso, manipulando entidades del dominio a través de repositorios y servicios externos.

### Responsabilidades Clave:
- Orquestar casos de uso (UseCases)
- Implementar el patrón CQRS (Commands and Queries Responsibility Segregation)
- Validar requests mediante validadores
- Gestionar la comunicación con servicios externos
- Transformar datos entre capas (DTOs)

### Principios Aplicados:
- **Cada Command/Query tiene una única responsabilidad**
- **Separación estricta entre lectura (Queries) y escritura (Commands)**
- **Inyección de dependencias** para todas las dependencias
- **No contiene lógica de negocio** (esa responsabilidad es del Dominio)

---

## Arquitectura de la Capa Application

```
Pastisserie.Application/
├── Commands/                 # Operaciones de escritura (CQRS - Write)
│   ├── CommandBase.cs       # Interfaces y clases base
│   ├── UserCommands.cs       # Comandos de usuario
│   ├── ProductCommands.cs    # Comandos de producto
│   ├── CategoryCommands.cs   # Comandos de categoría
│   ├── OrderCommands.cs      # Comandos de pedido
│   └── Handlers/            # Implementaciones de handlers
│       ├── UserCommandHandlers.cs
│       ├── ProductCommandHandlers.cs
│       ├── CategoryCommandHandlers.cs
│       └── OrderCommandHandlers.cs
│
├── Queries/                 # Operaciones de lectura (CQRS - Read)
│   ├── QueryBase.cs         # Interfaces y clases base
│   ├── UserQueries.cs       # Consultas de usuario
│   ├── ProductQueries.cs    # Consultas de producto
│   ├── CategoryQueries.cs   # Consultas de categoría
│   ├── OrderQueries.cs      # Consultas de pedido
│   └── Handlers/            # Implementaciones de handlers
│       ├── UserQueryHandlers.cs
│       ├── ProductQueryHandlers.cs
│       ├── CategoryQueryHandlers.cs
│       └── OrderQueryHandlers.cs
│
├── DTOs/                   # Data Transfer Objects
│   ├── Requests/           # DTOs de entrada
│   │   ├── UserRequests.cs
│   │   ├── ProductRequests.cs
│   │   ├── CategoryRequests.cs
│   │   └── OrderRequests.cs
│   │
│   └── Responses/          # DTOs de salida
│       ├── UserResponses.cs
│       ├── ProductResponses.cs
│       ├── CategoryResponses.cs
│       ├── OrderResponses.cs
│       └── CommonResponses.cs
│
├── Validators/             # Validadores (FluentValidation)
│   ├── UserValidators.cs
│   ├── ProductValidators.cs
│   ├── CategoryValidators.cs
│   └── OrderValidators.cs
│
├── Interfaces/             # Interfaces de servicios externos
│   ├── IAuthServices.cs   # Autenticación (IPasswordService, ITokenService)
│   └── IExternalServices.cs # Servicios externos (IEmailService, INotificationService, IPaymentGatewayService)
│
└── DependencyInjection.cs  # Configuración de DI
```

---

## Flujo de Request

### Diagrama de Secuencia UML

```
┌─────────────┐     ┌─────────────┐     ┌─────────────┐     ┌─────────────┐     ┌─────────────┐
│   Client    │     │ Controller  │     │  MediatR    │     │   Handler   │     │  Repository │
│  (HTTP)     │────▶│   (API)     │────▶│  (Pipeline) │────▶│ (Command/   │────▶│ (Interfaces)│
└─────────────┘     └─────────────┘     └─────────────┘     │   Query)    │     └─────────────┘
                                                             └─────────────┘            │
                                                                   │                    │
                                                                   ▼                    ▼
┌─────────────┐     ┌─────────────┐     ┌─────────────┐     ┌─────────────┐     ┌─────────────┐
│   Client    │◀────│ Controller  │◀────│   MediatR    │◀────│   Handler   │◀────│   Domain    │
│  (Response)│     │  (HTTP 200) │     │  (Response) │     │ (DTO/Entity)│     │  (Entities) │
└─────────────┘     └─────────────┘     └─────────────┘     └─────────────┘     └─────────────┘
```

### Secuencia Detallada:

1. **Request HTTP** llega al Controller (API Endpoint)
2. **Controller** crea el Command/Query con los datos recibidos
3. **Controller** envía via MediatR al Handler correspondiente
4. **MediatR Pipeline** ejecuta:
   - ValidationBehavior (valida el request)
   - LoggingBehavior (registra la operación)
5. **Handler** ejecuta la lógica de aplicación:
   - Interactúa con el Dominio (Entities, Value Objects)
   - Usa Repository interfaces para acceso a datos
   - Usa servicios externos si es necesario
6. **Handler** retorna Response (DTO) al Controller
7. **Controller** serializa y retorna HTTP Response

---

## Commands (Comandos)

Los Commands implementan el patrón **CQRS para operaciones de ESCRITURA**. Son inmutables y retornan un resultado de la operación.

### Commands de Usuario:

| Command | Propósito |
|---------|-----------|
| `CreateUserCommand` | Crea un nuevo usuario en el sistema |
| `UpdateUserCommand` | Actualiza la información de perfil de un usuario |
| `UpdateUserPasswordCommand` | Actualiza la contraseña de un usuario |
| `LoginCommand` | Autentica un usuario y genera token JWT |
| `DeactivateUserCommand` | Desactiva un usuario (soft delete) |
| `ActivateUserCommand` | Reactiva un usuario desactivado |
| `DeleteUserCommand` | Elimina un usuario del sistema |

### Commands de Producto:

| Command | Propósito |
|---------|-----------|
| `CreateProductCommand` | Crea un nuevo producto en el catálogo |
| `UpdateProductCommand` | Actualiza la información de un producto |
| `UpdateProductStockCommand` | Actualiza el stock de un producto |
| `DeactivateProductCommand` | Desactiva un producto del catálogo |
| `ActivateProductCommand` | Reactiva un producto desactivado |
| `DeleteProductCommand` | Elimina un producto del sistema |

### Commands de Categoría:

| Command | Propósito |
|---------|-----------|
| `CreateCategoryCommand` | Crea una nueva categoría |
| `UpdateCategoryCommand` | Actualiza una categoría existente |
| `DeactivateCategoryCommand` | Desactiva una categoría |
| `ActivateCategoryCommand` | Reactiva una categoría |
| `DeleteCategoryCommand` | Elimina una categoría |

### Commands de Pedido:

| Command | Propósito |
|---------|-----------|
| `CreateOrderCommand` | Crea un nuevo pedido |
| `UpdateOrderStatusCommand` | Actualiza el estado de un pedido |
| `AssignDeliveryPersonCommand` | Asigna un domiciliario a un pedido |
| `ConfirmPaymentCommand` | Confirma el pago de un pedido |
| `CancelOrderCommand` | Cancela un pedido |
| `CompleteOrderCommand` | Marca un pedido como entregado |

---

## Queries (Consultas)

Las Queries implementan el patrón **CQRS para operaciones de LECTURA**. Retornan datos específicos (DTOs, listas, paginación).

### Queries de Usuario:

| Query | Propósito |
|-------|-----------|
| `GetUserByIdQuery` | Obtiene un usuario por su ID |
| `GetUserByEmailQuery` | Obtiene un usuario por su email |
| `GetAllUsersQuery` | Obtiene todos los usuarios |
| `GetUsersByRoleQuery` | Obtiene usuarios filtrados por rol |

### Queries de Producto:

| Query | Propósito |
|-------|-----------|
| `GetProductByIdQuery` | Obtiene un producto por su ID |
| `GetAllProductsQuery` | Obtiene todos los productos con paginación |
| `GetActiveProductsQuery` | Obtiene solo productos activos |
| `GetProductsByCategoryQuery` | Obtiene productos de una categoría |
| `SearchProductsQuery` | Busca productos por término |

### Queries de Categoría:

| Query | Propósito |
|-------|-----------|
| `GetCategoryByIdQuery` | Obtiene una categoría por su ID |
| `GetAllCategoriesQuery` | Obtiene todas las categorías |
| `GetActiveCategoriesQuery` | Obtiene solo categorías activas |

### Queries de Pedido:

| Query | Propósito |
|-------|-----------|
| `GetOrderByIdQuery` | Obtiene un pedido por su ID |
| `GetOrderByCodeQuery` | Obtiene un pedido por su código |
| `GetOrdersByClientQuery` | Obtiene pedidos de un cliente |
| `GetOrdersByDeliveryPersonQuery` | Obtiene pedidos de un domiciliario |
| `GetOrdersByStatusQuery` | Obtiene pedidos por estado |
| `GetAllOrdersQuery` | Obtiene todos los pedidos (admin) |

---

## DTOs (Data Transfer Objects)

### DTOs de Request:

#### UserRequests:
- `CreateUserRequest` - Datos para crear usuario
- `UpdateUserRequest` - Datos para actualizar usuario
- `UpdateUserPasswordRequest` - Datos para cambiar contraseña
- `LoginRequest` - Credenciales de acceso

#### ProductRequests:
- `CreateProductRequest` - Datos para crear producto
- `UpdateProductRequest` - Datos para actualizar producto
- `UpdateProductStockRequest` - Datos para actualizar stock

#### CategoryRequests:
- `CreateCategoryRequest` - Datos para crear categoría
- `UpdateCategoryRequest` - Datos para actualizar categoría

#### OrderRequests:
- `CreateOrderRequest` - Datos para crear pedido
- `CreateOrderItemRequest` - Datos para item de pedido
- `UpdateOrderStatusRequest` - Datos para cambiar estado
- `AssignDeliveryPersonRequest` - Datos para asignar domiciliario
- `ConfirmPaymentRequest` - Datos para confirmar pago

### DTOs de Response:

#### UserResponses:
- `UserResponse` - Información de usuario
- `LoginResponse` - Respuesta de autenticación
- `UserOperationResponse` - Resultado de operaciones

#### ProductResponses:
- `ProductResponse` - Información de producto
- `ProductListResponse` - Lista de productos con paginación
- `ProductOperationResponse` - Resultado de operaciones

#### CategoryResponses:
- `CategoryResponse` - Información de categoría
- `CategoryListResponse` - Lista de categorías
- `CategoryOperationResponse` - Resultado de operaciones

#### OrderResponses:
- `OrderResponse` - Información completa de pedido
- `OrderItemResponse` - Información de item de pedido
- `OrderListResponse` - Lista de pedidos con paginación
- `OrderOperationResponse` - Resultado de operaciones

### Mapeo Entidad → DTO:

| Entidad | DTO de Response |
|---------|----------------|
| User | UserResponse |
| Product | ProductResponse |
| Category | CategoryResponse |
| Order | OrderResponse |
| OrderItem | OrderItemResponse |

---

## Validadores

Los validadores implementan **FluentValidation** para verificar la integridad de los datos de entrada.

### Validadores Implementados:

| Validador | Entidad | Validaciones |
|-----------|---------|--------------|
| `CreateUserRequestValidator` | User | Email, Password, FullName, PhoneNumber, Role |
| `UpdateUserRequestValidator` | User | Id, FullName, PhoneNumber |
| `UpdateUserPasswordRequestValidator` | User | Id, CurrentPassword, NewPassword |
| `LoginRequestValidator` | User | Email, Password |
| `CreateProductRequestValidator` | Product | Name, Price, Stock, CategoryId, ImageUrl |
| `UpdateProductRequestValidator` | Product | Id, Name, Price, CategoryId |
| `UpdateProductStockRequestValidator` | Product | Id, Quantity |
| `CreateCategoryRequestValidator` | Category | Name, Description, ImageUrl, DisplayOrder |
| `UpdateCategoryRequestValidator` | Category | Id, Name, Description |
| `CreateOrderRequestValidator` | Order | ClienteId, Subtotal, DeliveryAddress, Items |
| `CreateOrderItemRequestValidator` | OrderItem | ProductId, Quantity, UnitPrice, Subtotal |
| `UpdateOrderStatusRequestValidator` | Order | Id, Status |
| `AssignDeliveryPersonRequestValidator` | Order | OrderId, DeliveryPersonId |
| `ConfirmPaymentRequestValidator` | Order | OrderId, TransactionId |

---

## Interfaces de Servicios Externos

### IAuthServices:

```csharp
public interface IPasswordService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
}

public interface ITokenService
{
    string GenerateToken(User user);
    bool ValidateToken(string token);
    int? GetUserIdFromToken(string token);
}
```

### IExternalServices:

```csharp
public interface IEmailService
{
    Task<bool> SendEmailAsync(string to, string subject, string body);
    Task<bool> SendWelcomeEmailAsync(string email, string name);
    Task<bool> SendPasswordResetEmailAsync(string email, string resetToken);
    Task<bool> SendOrderConfirmationAsync(string email, string orderCode, decimal total);
}

public interface INotificationService
{
    Task<bool> SendPushNotificationAsync(int userId, string title, string message);
    Task<bool> NotifyNewOrderAsync(int orderId, decimal total);
    Task<bool> NotifyOrderStatusChangeAsync(int orderId, string status);
    Task<bool> NotifyDeliveryPersonAsync(int orderId, string address);
}

public interface IPaymentGatewayService
{
    Task<PaymentTransactionResult> CreateTransactionAsync(decimal amount, string currency, string reference);
    Task<PaymentStatusResult> GetTransactionStatusAsync(string transactionId);
    Task<bool> ProcessWebhookAsync(string payload, string signature);
}
```

---

## Dependencias

### Paquetes NuGet:
- `FluentValidation` (11.9.0) - Validación de DTOs
- `FluentValidation.DependencyInjectionExtensions` (11.9.0) - Integración con DI
- `MediatR` (12.2.0) - Implementación del patrón Mediator/CQRS
- `Microsoft.Extensions.DependencyInjection.Abstractions` (8.0.1) - Inyección de dependencias

### Dependencias del Proyecto:
- `Pastisserie.Domain` - Entidades, Interfaces de Repositorio, Enums, Value Objects

---

## Diagrama de Arquitectura

```
┌─────────────────────────────────────────────────────────────────────────────────────┐
│                                   API Layer                                         │
│                              (Pastisserie.API)                                     │
│  ┌─────────────────────────────────────────────────────────────────────────────┐   │
│  │                            Controllers                                      │   │
│  │  UserController, ProductController, CategoryController, OrderController    │   │
│  └─────────────────────────────────────────────────────────────────────────────┘   │
└───────────────────────────────────────┬─────────────────────────────────────────────┘
                                        │
                                        │ MediatR
                                        ▼
┌─────────────────────────────────────────────────────────────────────────────────────┐
│                             Application Layer                                       │
│                           (Pastisserie.Application)                                  │
│                                                                                     │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐        │
│  │   Commands   │  │   Queries    │  │    DTOs      │  │ Validators   │        │
│  │  (Write)     │  │   (Read)     │  │ Requests/     │  │  Fluent      │        │
│  │              │  │              │  │ Responses     │  │  Validation  │        │
│  └──────────────┘  └──────────────┘  └──────────────┘  └──────────────┘        │
│                                                                                     │
│  ┌─────────────────────────────────────────────────────────────────────────────┐   │
│  │                    External Service Interfaces                                │   │
│  │  IEmailService, INotificationService, IPaymentGatewayService               │   │
│  │  IPasswordService, ITokenService                                          │   │
│  └─────────────────────────────────────────────────────────────────────────────┘   │
└───────────────────────────────────────┬─────────────────────────────────────────────┘
                                        │
                                        │ Repository Interfaces
                                        ▼
┌─────────────────────────────────────────────────────────────────────────────────────┐
│                              Domain Layer                                           │
│                            (Pastisserie.Domain)                                     │
│                                                                                     │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐        │
│  │  Entities    │  │    Enums     │  │Value Objects│  │ Interfaces   │        │
│  │  User        │  │ UserRole     │  │   Money     │  │ IUserRepo    │        │
│  │  Product     │  │ OrderStatus  │  │ Coordinates │  │ IProductRepo │        │
│  │  Category    │  │ PaymentStatus│  │             │  │ ICategoryRepo│        │
│  │  Order       │  │              │  │             │  │ IOrderRepo   │        │
│  └──────────────┘  └──────────────┘  └──────────────┘  └──────────────┘        │
└─────────────────────────────────────────────────────────────────────────────────────┘
                                        │
                                        │ Entity Framework Core
                                        ▼
┌─────────────────────────────────────────────────────────────────────────────────────┐
│                           Infrastructure Layer                                      │
│                         (Pastisserie.Infrastructure)                                │
│                                                                                     │
│  ┌─────────────────────────────────────────────────────────────────────────────┐   │
│  │                    Repository Implementations                                 │   │
│  │  EFUserRepository, EFProductRepository, EFCategoryRepository, EFOrderRepo  │   │
│  └─────────────────────────────────────────────────────────────────────────────┘   │
│  ┌─────────────────────────────────────────────────────────────────────────────┐   │
│  │                    External Service Implementations                          │   │
│  │  MercadoPagoPaymentGateway, EmailService, NotificationService, etc.              │   │
│  └─────────────────────────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────────────────────┘
```

---

## Registro en el Contenedor DI

La capa Application se registra en el contenedor de inyección de dependencias mediante:

```csharp
// En Program.cs de Pastisserie.API
builder.Services.AddApplication();
```

Este método registra:
- Todos los Handlers de MediatR
- Todos los Validadores de FluentValidation

---

## Notas de Diseño

1. **CQRS Simplificado**: No se usa Event Sourcing, solo segregación de responsabilidades entre Commands y Queries.

2. **Inmutabilidad**: Los Commands y Queries son inmutables después de su creación.

3. **Patrón Mediator**: MediatR actúa como mediator para desacoplar Controllers de Handlers.

4. **Validación en Pipeline**: La validación se ejecuta en el pipeline de MediatR antes de llegar al Handler.

5. **Transacciones**: El manejo de transacciones se delega a la capa de Infrastructure.

6. **Excepciones**: Las excepciones específicas del dominio se propagan desde la capa Domain y se manejan en los Controllers.
