# 📖 DOMAIN LAYER - Documentación Técnica

> **Proyecto:** PastisserieAPI  
> **Capa:** Domain (Núcleo del Negocio)  
> **Fecha:** 22 de febrero de 2026  
> **Estado:** ✅ Implementado

---

## 1. FILOSOFÍA DEL DOMINIO

### 1.1 ¿Por qué Entity Framework NO está en Domain?

El **Domain Layer** de PastisserieAPI está **completamente libre de dependencias externas**, incluyendo Entity Framework. Esta es una decisión arquitectónica deliberada que sigue los principios de Domain-Driven Design (DDD) y Clean Architecture:

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                           CAPAS DEL PROYECTO                               │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                             │
│   API Layer         → Usa Controllers, Middleware, DTOs                     │
│   Application Layer → Usa Commands, Queries, Validators                     │
│   Infrastructure    → USA Entity Framework ⭐ (Implementación)             │
│   Domain Layer      → SIN dependencias externas ⭐ (Puro)                   │
│                                                                             │
└─────────────────────────────────────────────────────────────────────────────┘
```

**Razones para esta separación:**

| razón | Explicación |
|-------|-------------|
| **Single Responsibility** | El dominio solo define reglas de negocio, no cómo se persiste |
| **Testabilidad** | Las entidades pueden probarse sin base de datos |
| **Portabilidad** | El dominio puede usarse en diferentes contextos |
| **Mantenibilidad** | Cambios en la BD no afectan las reglas de negocio |
| **Acoplamiento** | Reduce dependencia de tecnologías específicas |

### 1.2 ¿Qué contiene Domain Layer?

```
Pastisserie.Domain/
├── Entities/          → 14 entidades de negocio
├── Enums/             → 6 enumeraciones
├── ValueObjects/      → 2 objetos de valor
├── Interfaces/        → Contratos para repositorios
└── Exceptions/       → Excepciones específicas del dominio
```

---

## 2. GLOSARIO DE TÉRMINOS

| Término | Definición |
|---------|------------|
| **Entidad** | Objeto de negocio con identidad única (tiene Id) |
| **Value Object** | Objeto sin identidad, inmutable (ej: Money, Coordinates) |
| **Agregado** | Grupo de entidades con una raíz que controla las invariantes |
| **Repositorio** | Abstracción que simula una colección de entidades |
| **Invariante** | Regla de negocio que siempre debe ser verdadera |
| **Domain Exception** | Excepción que viola una regla de negocio |

---

## 3. ENUMERACIONES (Enums)

### 3.1 UserRole

```csharp
public enum UserRole
{
    Cliente = 1,         // Cliente final que realiza pedidos
    Administrador = 2,  // Administrador del sistema
    Domiciliario = 3     // Domiciliario que entrega pedidos
}
```

### 3.2 OrderStatus (11 estados)

```csharp
public enum OrderStatus
{
    PendientePago = 1,     // Esperando confirmación de pago
    Pagado = 2,            // Pago confirmado
    PagoRechazado = 3,     // Pago rechazado
    EnPreparacion = 4,      // En preparación en la pastelería
    ListoParaEntrega = 5,  // Listo para ser recogido
    EnCamino = 6,           // En camino hacia el cliente
    Entregado = 7,          // Entregado exitosamente
    NoEntregado = 8,        // No se pudo entregar
    ReporteGenerado = 9,    // Reporte generado
    Cerrado = 10,           // Cerrado después de 3 días
    Cancelado = 11          // Cancelado
}
```

### 3.3 PaymentStatus

```csharp
public enum PaymentStatus
{
    Pending = 1,    // Pendiente
    Approved = 2,   // Aprobado
    Rejected = 3,  // Rechazado
    Refunded = 4    // Reembolsado
}
```

### 3.4 ReportStatus

```csharp
public enum ReportStatus
{
    Pendiente = 1,   // Pendiente de resolución
    Resuelto = 2,    // Resuelto
    Expirado = 3    // Expirado (3 días sin resolver)
}
```

### 3.5 ResolutionType

```csharp
public enum ResolutionType
{
    DevolucionPago = 1,    // Devolución de dinero
    DevolucionCompra = 2   // Devolución del producto
}
```

### 3.6 NotificationType

```csharp
public enum NotificationType
{
    Email = 1,  // Correo electrónico
    SMS = 2,    // Mensaje de texto
    Push = 3    // Notificación push
}
```

---

## 4. VALUE OBJECTS

### 4.1 Money

Representa dinero con validación de no-negatividad y operaciones aritméticas.

```csharp
public sealed class Money : IEquatable<Money>
{
    public decimal Amount { get; }      // Monto
    public string Currency { get; }    // Moneda (COP)

    // Métodos de fábrica
    public static Money Create(decimal amount, string currency = "COP")
    public static Money Zero(string currency = "COP")

    // Operaciones
    public Money Add(Money other)
    public Money Subtract(Money other)
    public Money Multiply(decimal factor)
    public bool IsGreaterThan(Money other)
    public bool IsLessThan(Money other)
}
```

**Características:**
- ✅ Inmutable (propiedades con getter público, setter privado)
- ✅ Validación en constructor
- ✅ Implementa IEquatable
- ✅ Operadores sobrecargados (+, -, *, ==, !=, >, <)

### 4.2 Coordinates

Representa coordenadas geográficas con validación de rangos y cálculo de distancia.

```csharp
public sealed class Coordinates : IEquatable<Coordinates>
{
    public double Latitude { get; }    // -90 a 90
    public double Longitude { get; }  // -180 a 180

    // Métodos de fábrica
    public static Coordinates Create(double latitude, double longitude)

    // Cálculos
    public double CalculateDistanceTo(Coordinates destination)  // Fórmula Haversine
    public bool IsWithinRadius(Coordinates center, double radiusKm)
}
```

**Características:**
- ✅ Valida latitud (-90 a 90)
- ✅ Valida longitud (-180 a 180)
- ✅ Implementa fórmula de Haversine para distancias
- ✅ Inmutable

---

## 5. ENTIDADES

### 5.1 Entidades Principales

| Entidad | Descripción | Propiedades Clave |
|---------|-------------|-------------------|
| **User** | Usuario del sistema | Email, PasswordHash, Role, IsActive |
| **Address** | Dirección de entrega | AddressLine, BarrioId, Latitude, Longitude |
| **Barrio** | Barrio de Medellín | Name, Comuna (11 o 12) |
| **Category** | Categoría de productos | Name, Description, IsActive |
| **Product** | Producto del catálogo | Name, Price, Stock, IsActive |

### 5.2 Entidades de Pedidos

| Entidad | Descripción | Propiedades Clave |
|---------|-------------|-------------------|
| **Order** | Pedido del cliente | OrderCode, Status, Total, DistanceKm |
| **OrderItem** | Item de un pedido | ProductName (histórico), UnitPrice (histórico) |
| **OrderStateHistory** | Historial de estados | Status, Reason, ChangedAt |
| **Promotion** | Promoción de producto | DiscountPercentage, StartDate, EndDate |

### 5.3 Entidades Auxiliares

| Entidad | Descripción | Propiedades Clave |
|---------|-------------|-------------------|
| **OrderReport** | Reporte de entrega fallida | Status, ResolutionType, ExpiresAt |
| **Invoice** | Factura del pedido | InvoiceCode, PdfUrl, IsSent |
| **Review** | Reseña de producto | Rating (1-5), Comment, IsActive |
| **CartReservation** | Reserva temporal de stock | Quantity, ExpiresAt (5 min) |
| **Notification** | Notificación del sistema | Type, Title, Message, IsRead |

---

## 6. AGREGADOS Y RELACIONES

### 6.1 Agregado de Usuario

```
User (Raíz)
├── Address (0..1)     → Una dirección por usuario
├── Orders (0..N)      → Pedidos realizados
└── Reviews (0..N)     → Reseñas escritas
```

### 6.2 Agregado de Pedido

```
Order (Raíz)
├── OrderItems (1..N)  → Items del pedido
├── StatusHistory (1..N)→ Historial de estados
├── Invoice (0..1)     → Factura asociada
└── Report (0..1)      → Reporte si no entregado
```

### 6.3 Agregado de Producto

```
Product (Raíz)
├── Category (0..1)    → Categoría
├── OrderItems (0..N)  → Items en pedidos
├── Reviews (0..N)     → Reseñas
├── Promotions (0..N) → Promociones
└── CartReservations (0..N) → Reservas
```

---

## 7. INTERFACES DE REPOSITORIO

Las interfaces definen los contratos que la capa de infraestructura implementará:

```csharp
public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<IEnumerable<User>> GetByRoleAsync(UserRole role);
    Task<User> AddAsync(User user);
    Task UpdateAsync(User user);
    Task DeleteAsync(int id);
    Task<bool> EmailExistsAsync(string email);
}

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id);
    Task<IEnumerable<Product>> GetActiveAsync();
    Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId);
    Task<IEnumerable<Product>> SearchAsync(string searchTerm);
    Task<Product> AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
}

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int id);
    Task<Order?> GetByIdWithItemsAsync(int id);
    Task<Order?> GetByTransactionIdAsync(string transactionId);
    Task<IEnumerable<Order>> GetByClientIdAsync(int clientId);
    Task<IEnumerable<Order>> GetByDeliveryPersonIdAsync(int deliveryPersonId);
    Task<IEnumerable<Order>> GetByStatusAsync(OrderStatus status);
    Task<Order> AddAsync(Order order);
    Task UpdateAsync(Order order);
}

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(int id);
    Task<IEnumerable<Category>> GetActiveAsync();
    Task<Category> AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(int id);
}
```

---

## 8. EXCEPCIONES DE DOMINIO

### 8.1 Excepciones Base

```csharp
public abstract class DomainException : Exception
{
    public string Code { get; }
}
```

### 8.2 Catálogo de Excepciones

| Excepción | Código | Descripción |
|-----------|--------|-------------|
| ProductNotFoundException | PRODUCT_NOT_FOUND | Producto no encontrado |
| InsufficientInventoryException | INSUFFICIENT_INVENTORY | Stock insuficiente |
| ProductNotAvailableException | PRODUCT_NOT_AVAILABLE | Producto no disponible |
| InvalidOrderStateException | INVALID_ORDER_STATE | Estado de pedido inválido |
| OrderNotFoundException | ORDER_NOT_FOUND | Pedido no encontrado |
| PurchaseLimitExceededException | PURCHASE_LIMIT_EXCEEDED | Límite de compra excedido |
| InvalidComunaException | INVALID_COMUNA | Comuna no permitida |
| OutsideOperatingHoursException | OUTSIDE_OPERATING_HOURS | Fuera de horario operativo |

---

## 9. REGLAS DE NEGOCIO IMPLEMENTADAS

### 9.1 Reglas de Producto

```csharp
// En Product.cs
public void ReserveStock(int quantity)
{
    if (!HasStock(quantity))
        throw new InsufficientInventoryException(Id, quantity, GetAvailableStock());
    
    ReservedStock += quantity;
}

public void DeductStock(int quantity)
{
    if (!HasStock(quantity))
        throw new InsufficientInventoryException(Id, quantity, GetAvailableStock());
    
    Stock -= quantity;
}
```

### 9.2 Reglas de Pedido

```csharp
// En Order.cs
public void AddItem(OrderItem item)
{
    var existingItem = Items.FirstOrDefault(i => i.ProductId == item.ProductId);
    if (existingItem != null && existingItem.Quantity + item.Quantity > 10)
        throw new PurchaseLimitExceededException("producto", 10, existingItem.Quantity + item.Quantity);
    
    var totalItems = Items.Sum(i => i.Quantity) + item.Quantity;
    if (totalItems > 20)
        throw new PurchaseLimitExceededException("pedido", 20, totalItems);
}
```

### 9.3 Reglas de Carrito

```csharp
// En CartReservation.cs
public bool IsExpired() => IsActive && DateTime.UtcNow > ExpiresAt;
```

### 9.4 Transiciones de Estado de Pedido

```csharp
// En Order.cs
public bool CanTransitionTo(OrderStatus newStatus)
{
    return (Status, newStatus) switch
    {
        (PendientePago, Pagado) => true,
        (PendientePago, PagoRechazado) => true,
        (Pagado, EnPreparacion) => true,
        (EnPreparacion, ListoParaEntrega) => true,
        (ListoParaEntrega, EnCamino) => true,
        (EnCamino, Entregado) => true,
        (EnCamino, NoEntregado) => true,
        (NoEntregado, ReporteGenerado) => true,
        (Entregado, Cerrado) => true,
        _ => false
    };
}
```

---

## 10. INVARIANTES DEL DOMINIO

Las siguientes invariantes **siempre deben ser verdaderas**:

| # | Invariante | Verificación |
|---|------------|---------------|
| 1 | El usuario tiene exactamente una dirección | Address es 0..1 |
| 2 | La dirección está en Comuna 11 o 12 | Barrio.Comuna == 11 \|\| Barrio.Comuna == 12 |
| 3 | El precio del producto nunca es negativo | Price > 0 en constructor |
| 4 | El stock disponible es >= 0 | GetAvailableStock() = Stock - ReservedStock |
| 5 | El pedido tiene al menos un item | Items.Count >= 1 |
| 6 | El total del pedido = subtotal + envío | Total = Subtotal + ShippingCost |
| 7 | Los precios en OrderItem son históricos | UnitPrice se copia al crear, nunca cambia |
| 8 | El código de pedido es único | Generado con formato PAT-YYYY-XXXXX |
| 9 | Las reservas de carrito expiran en 5 min | ExpiresAt = ReservedAt + 5 minutos |
| 10 | Los reportes expiran en 3 días | ExpiresAt = CreatedAt + 3 días |

---

## 11. MAPA DE EVENTOS DE DOMINIO

### 11.1 Eventos de Pedido

| Evento | Descripción | Causa |
|--------|-------------|-------|
| OrderCreated | Pedido creado | Cliente inicia checkout |
| PaymentConfirmed | Pago confirmado | Webhook Mercado Pago |
| OrderInPreparation | Pedido en preparación | Admin inicia |
| OrderReadyForDelivery | Pedido listo | Admin marca listo |
| OrderPickedUp | Pedido recogido | Domiciliario marca en camino |
| OrderDelivered | Pedido entregado | Domiciliario marca entregado |
| OrderNotDelivered | Pedido no entregado | Domiciliario no encuentra cliente |

### 11.2 Eventos de Carrito

| Evento | Descripción | Causa |
|--------|-------------|-------|
| StockReserved | Stock reservado | Cliente agrega al carrito |
| StockReleased | Stock liberado | Expiración (5 min) o pago |
| CartConvertedToOrder | Carrito convertido a pedido | Checkout exitoso |

---

## 12. EJEMPLOS DE USO

### 12.1 Crear un Producto

```csharp
var product = Product.Create(
    name: "Torta de Chocolate",
    price: 45000m,
    stock: 20,
    categoryId: 1,
    description: "Torta de chocolate con cobertura",
    maxPerOrder: 10
);
```

### 12.2 Crear un Pedido

```csharp
var order = Order.Create(
    clienteId: 1,
    subtotal: 90000m,
    shippingCost: 5000m,
    distanceKm: 2.5m,
    deliveryAddress: "Calle 45 #12-34, Laureles",
    clientPhone: "3001234567"
);
```

### 12.3 Calcular Distancia

```csharp
var pastelleria = Coordinates.Create(6.2476, -75.5658);  // Laureles
var cliente = Coordinates.Create(6.2650, -75.5700);      // Dirección cliente

var distancia = pastelleria.CalculateDistanceTo(cliente);
// Resultado: ~2.0 km
```

### 12.4 Manejar Excepciones

```csharp
try 
{
    product.ReserveStock(15);  // exceeds maxPerOrder (10)
}
catch (PurchaseLimitExceededException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
    // Output: "Se excedió el límite de producto. Máximo: 10, Solicitado: 15"
}
```

---

## 13. ARQUITECTURA DE ARCHIVOS

```
Pastisserie.Domain/
│
├── Entities/
│   ├── User.cs                  (Usuario con métodos de dominio)
│   ├── Address.cs               (Dirección con validación geográfica)
│   ├── Barrio.cs                (Barrio con validación de comuna)
│   ├── Category.cs              (Categoría de productos)
│   ├── Product.cs               (Producto con gestión de stock)
│   ├── Order.cs                 (Pedido con máquina de estados)
│   ├── OrderItem.cs             (Item con precio histórico)
│   ├── OrderStateHistory.cs     (Historial de cambios)
│   ├── Promotion.cs             (Promociones con validez)
│   ├── OrderReport.cs           (Reportes con expiración)
│   ├── Invoice.cs               (Factura con código único)
│   ├── Review.cs                (Reseñas con rating 1-5)
│   ├── CartReservation.cs       (Reservas con 5 min TTL)
│   └── Notification.cs          (Notificaciones del sistema)
│
├── Enums/
│   ├── UserRole.cs
│   ├── OrderStatus.cs
│   ├── PaymentStatus.cs
│   ├── ReportStatus.cs
│   ├── ResolutionType.cs
│   └── NotificationType.cs
│
├── ValueObjects/
│   ├── Money.cs                 (Dinero inmutable con operaciones)
│   └── Coordinates.cs           (Coordenadas con Haversine)
│
├── Interfaces/
│   ├── IUserRepository.cs
│   ├── IProductRepository.cs
│   ├── IOrderRepository.cs
│   └── ICategoryRepository.cs
│
└── Exceptions/
    ├── DomainException.cs        (Base)
    ├── ProductExceptions.cs
    ├── OrderExceptions.cs
    └── GeoExceptions.cs
```

---

## 14. ESTADO ACTUAL

| Componente | Estado | Notas |
|------------|--------|-------|
| Enums | ✅ Completo | 6 enums implementados |
| Value Objects | ✅ Completo | Money, Coordinates |
| Entidades | ✅ Completo | 14 entidades con lógica de dominio |
| Interfaces | ✅ Parcial | 4 interfaces principales |
| Excepciones | ✅ Completo | 8 excepciones específicas |
| Domain Events | ⏳ Pendiente | Puede implementarse con MediatR |

---

*Documento generado automáticamente durante la FASE 1 - Domain Layer*
*Última actualización: 22 de febrero de 2026*
