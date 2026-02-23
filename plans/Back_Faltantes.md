# Backend Faltantes - PastisserieAPI

## Resumen

Este documento lista todos los componentes que faltan implementar en el backend de PastisserieAPI. Se analizan las entidades del Dominio, los Controladores, los Repositorios, los DTOs, los Commands/Queries y los Servicios que no están implementados pero serían necesarios para una funcionalidad completa.

---

## Estado Actual del Backend

### Controladores Existentes (10)

| Controlador | Estado | Entidad Principal |
|-------------|--------|-------------------|
| AuthController | ✅ Implementado | User |
| ProductsController | ✅ Implementado | Product |
| CartController | ✅ Implementado | CartReservation |
| OrdersController | ✅ Implementado | Order |
| CategoriesController | ✅ Implementado | Category |
| ReviewsController | ✅ Implementado | Review |
| DashboardController | ✅ Implementado | (Estadísticas) |
| PromotionsController | ✅ Implementado | Promotion |
| PaymentsController | ✅ Implementado | Payment |
| UsersController | ✅ Implementado | User |

---

## Sección 1: Entidades sin Controlador

Las siguientes entidades del Dominio no tienen un Controlador dedicado:

### 1.1 Address (Dirección)

**Estado: ❌ NO IMPLEMENTADO**

- **Entidad**: `Pastisserie.Domain/Entities/Address.cs`
- **Descripción**: Gestión de direcciones de entrega de usuarios

**Funcionalidades necesarias:**
- CRUD de direcciones por usuario
- Obtener direcciones por usuario
- Establecer dirección principal

**Endpoints sugeridos:**
```
GET    /api/direcciones              - Listar mis direcciones
GET    /api/direcciones/{id}        - Obtener dirección por ID
POST   /api/direcciones             - Crear nueva dirección
PUT    /api/direcciones/{id}        - Actualizar dirección
DELETE /api/direcciones/{id}       - Eliminar dirección
PUT    /api/direcciones/{id}/principal - Establecer como principal
```

**Componentes necesarios:**
- `AddressController.cs`
- `AddressRequests.cs` (DTOs)
- `AddressResponses.cs`
- `AddressCommands.cs`
- `AddressQueries.cs`
- `AddressRepository.cs`

---

### 1.2 Barrio

**Estado: ❌ NO IMPLEMENTADO**

- **Entidad**: `Pastisserie.Domain/Entities/Barrio.cs`
- **Descripción**: Gestión de barrios para calcular costos de envío

**Funcionalidades necesarias:**
- Listar barrios disponibles
- Obtener información de barrio por ID
- Obtener costo de envío por barrio

**Endpoints sugeridos:**
```
GET /api/barrios              - Listar todos los barrios
GET /api/barrios/{id}        - Obtener barrio por ID
GET /api/barrios/{id}/costo-envio - Obtener costo de envío
```

**Componentes necesarios:**
- `BarrioController.cs`
- `BarrioRequests.cs`
- `BarrioResponses.cs`
- `BarrioCommands.cs`
- `BarrioQueries.cs`
- `BarrioRepository.cs`

---

### 1.3 Invoice (Factura)

**Estado: ❌ NO IMPLEMENTADO**

- **Entidad**: `Pastisserie.Domain/Entities/Invoice.cs`
- **Descripción**: Generación de facturas para pedidos

**Funcionalidades necesarias:**
- Generar factura automáticamente al completar pedido
- Obtener factura por ID de pedido
- Listar facturas (Admin)
- Descargar factura en PDF

**Endpoints sugeridos:**
```
GET /api/facturas                     - Listar facturas (Admin)
GET /api/facturas/pedido/{pedidoId}  - Obtener factura por pedido
GET /api/facturas/{id}                - Obtener factura por ID
GET /api/facturas/{id}/pdf            - Descargar PDF de factura
```

**Componentes necesarios:**
- `InvoiceController.cs`
- `InvoiceRequests.cs`
- `InvoiceResponses.cs`
- `InvoiceCommands.cs`
- `InvoiceQueries.cs`
- `InvoiceRepository.cs`
- Servicio de generación de PDF

---

### 1.4 Notification (Notificación)

**Estado: ⚠️ PARCIALMENTE IMPLEMENTADO**

- **Entidad**: `Pastisserie.Domain/Entities/Notification.cs`
- **Servicio**: `Pastisserie.Infrastructure/Services/NotificationService.cs` existe

**Funcionalidades necesarias:**
- Controlador para gestionar notificaciones
- Endpoints para obtener notificaciones del usuario
- Marcar notificaciones como leídas

**Endpoints sugeridos:**
```
GET /api/notificaciones                - Mis notificaciones
GET /api/notificaciones/{id}           - Obtener notificación por ID
PUT /api/notificaciones/{id}/leida    - Marcar como leída
PUT /api/notificaciones/leidas        - Marcar todas como leídas
DELETE /api/notificaciones/{id}       - Eliminar notificación
```

**Componentes necesarios:**
- `NotificationController.cs`
- `NotificationRequests.cs`
- `NotificationResponses.cs`
- `NotificationQueries.cs`

---

## Sección 2: DTOs Faltantes

### 2.1 DTOs de Solicitud (Requests)

| DTO | Estado | Notas |
|-----|--------|-------|
| CartRequests | ⚠️ Parcial | Usa directamente la entidad en algunos endpoints |
| ReviewRequests | ⚠️ Parcial | Puede necesitar más campos |
| PromotionRequests | ⚠️ Parcial | Puede necesitar más campos |
| AddressRequests | ❌ Faltante | Necesario para Address |
| BarrioRequests | ❌ Faltante | Necesario para Barrio |
| InvoiceRequests | ❌ Faltante | Necesario para Invoice |
| NotificationRequests | ❌ Faltante | Necesario para Notification |

### 2.2 DTOs de Respuesta (Responses)

| DTO | Estado | Notas |
|-----|--------|-------|
| CartResponses | ❌ Faltante | Necesario para carrito |
| ReviewResponses | ❌ Faltante | Necesario para reseñas |
| PromotionResponses | ❌ Faltante | Necesario para promociones |
| DashboardResponses | ⚠️ Parcial | Puede necesitar más KPIs |
| AddressResponses | ❌ Faltante | Necesario para direcciones |
| BarrioResponses | ❌ Faltante | Necesario para barrios |
| InvoiceResponses | ❌ Faltante | Necesario para facturas |
| NotificationResponses | ❌ Faltante | Necesario para notificaciones |

---

## Sección 3: Commands y Queries Faltantes

### 3.1 Commands (MediatR)

| Command | Estado | Notas |
|---------|--------|-------|
| CartCommands | ⚠️ Parcial | Integrados en controlador |
| ReviewCommands | ⚠️ Parcial | Integrados en controlador |
| PromotionCommands | ⚠️ Parcial | Integrados en controlador |
| AddressCommands | ❌ Faltante | Necesario |
| BarrioCommands | ❌ Faltante | Necesario |
| InvoiceCommands | ❌ Faltante | Necesario |
| NotificationCommands | ❌ Faltante | Necesario |

### 3.2 Queries (MediatR)

| Query | Estado | Notas |
|-------|--------|-------|
| CartQueries | ⚠️ Parcial | Integrados en controlador |
| ReviewQueries | ⚠️ Parcial | Integrados en controlador |
| PromotionQueries | ⚠️ Parcial | Integrados en controlador |
| DashboardQueries | ⚠️ Parcial | Algunos KPIs pueden faltar |
| AddressQueries | ❌ Faltante | Necesario |
| BarrioQueries | ❌ Faltante | Necesario |
| InvoiceQueries | ❌ Faltante | Necesario |
| NotificationQueries | ❌ Faltante | Necesario |

---

## Sección 4: Repositorios Faltantes

### 4.1 Repositorios Existentes

| Repositorio | Estado |
|-------------|--------|
| CategoryRepository | ✅ Implementado |
| OrderRepository | ✅ Implementado |
| PaymentRepository | ✅ Implementado |
| ProductRepository | ✅ Implementado |
| PromotionRepository | ✅ Implementado |
| ReviewRepository | ✅ Implementado |
| UserRepository | ✅ Implementado |

### 4.2 Repositorios Faltantes

| Repositorio | Entidad | Prioridad |
|-------------|---------|-----------|
| AddressRepository | Address | Alta |
| BarrioRepository | Barrio | Media |
| InvoiceRepository | Invoice | Media |
| CartRepository | CartReservation | ⚠️ Usa UnitOfWork |

---

## Sección 5: Servicios de Infraestructura Faltantes

### 5.1 Servicios Existentes

| Servicio | Estado |
|----------|--------|
| AuthServices | ✅ Implementado |
| EmailService | ✅ Implementado |
| HttpClientService | ✅ Implementado |
| MercadoPagoService | ✅ Implementado |
| NotificationService | ✅ Implementado |
| RateLimiter | ✅ Implementado |

### 5.2 Servicios Recomendados

| Servicio | Descripción | Prioridad |
|----------|-------------|-----------|
| PDFGeneratorService | Generación de facturas en PDF | Media |
| S3StorageService | Almacenamiento de imágenes | Baja |
| SMSService | Envío de SMS (notificaciones) | Baja |
| WhatsAppService | Envío de notificaciones WhatsApp | Baja |

---

## Sección 6: Funcionalidades Recomendadas

### 6.1 Sistema de Reportes

**Estado: ❌ NO IMPLEMENTADO**

- **Entidad**: `OrderReport.cs` existe pero no se usa
- Funcionalidad para generar reportes de ventas
- Reportes por fecha, producto, categoría

**Endpoints sugeridos:**
```
GET /api/reportes/ventas              - Reporte de ventas
GET /api/reportes/productos           - Reporte de productos
GET /api/reportes/clientes            - Reporte de clientes
GET /api/reportes/exportar            - Exportar a Excel/PDF
```

---

### 6.2 Sistema de Notificaciones Push

**Estado: ❌ NO IMPLEMENTADO**

- Notificaciones push para móviles
- Firebase Cloud Messaging o similar

---

### 6.3 Webhooks para Pagos

**Estado: ⚠️ PARCIALMENTE IMPLEMENTADO**

- El PaymentsController puede tener webhooks
- Necesita validación y procesamiento de estados

---

## Sección 7: Mejoras de Seguridad

### 7.1 Validaciones y Autorización

| Funcionalidad | Estado | Notas |
|---------------|--------|-------|
| Role-based authorization | ⚠️ Parcial | En algunos controladores |
| Policy-based authorization | ❌ Faltante | Políticas más granulares |
| Claims customization | ⚠️ Parcial | Puede mejorarse |
| Permission system | ❌ Faltante | Sistema de permisos granulares |

### 7.2 Rate Limiting

**Estado: ⚠️ PARCIALMENTE IMPLEMENTADO**

- Existe `RateLimiter.cs` en Infrastructure
- Necesita configuración más granular
- Diferentes límites por endpoint

---

## Sección 8: Testing

### 8.1 Unit Tests

**Estado: ❌ NO IMPLEMENTADO**

- Coverage de Commands/Queries
- Coverage de Services
- Coverage de Mappers

### 8.2 Integration Tests

**Estado: ❌ NO IMPLEMENTADO**

- Tests de controladores
- Tests de repositories
- Tests de integración con base de datos

---

## Resumen de Prioridades

### Alta Prioridad

| Componente | Descripción |
|------------|-------------|
| AddressController | CRUD de direcciones de usuario |
| AddressRepository | Repositorio para direcciones |
| AddressDTOs | DTOs para direcciones |

### Media Prioridad

| Componente | Descripción |
|------------|-------------|
| BarrioController | Gestión de barrios y costos de envío |
| InvoiceController | Generación de facturas |
| PDFGeneratorService | Generación de PDFs |

### Baja Prioridad

| Componente | Descripción |
|------------|-------------|
| NotificationController | Gestión de notificaciones |
| ReportesController | Sistema de reportes |
| SMS/WhatsApp Services | Notificaciones adicionales |

---

## Orden de Implementación Recomendado

1. **Address** - Alta prioridad, necesario para checkout
2. **Barrio** - Media prioridad, necesario para costos de envío
3. **Invoice** - Media prioridad, necesario para facturación
4. **Notification** - Baja prioridad, mejora de UX
5. **Reportes** - Baja prioridad, para administración

---

*Documento generado el: 2026-02-23*
*Proyecto: PastisserieAPI - Backend*
*Análisis de componentes faltantes*