# Análisis de Controllers Faltantes en Pastisserie.API

## Resumen Ejecutivo

Este documento presenta un análisis detallado de los controllers que faltan implementar en el backend Pastisserie.API para completar la funcionalidad del sistema de comercio electrónico de pastelería.

---

## Controllers Existentes Actualmente (3)

| Controller | Propósito | Estado |
|-----------|-----------|--------|
| [`AuthController.cs`](Pastisserie.API/Controllers/AuthController.cs) | Autenticación y registro de usuarios | ✅ Implementado |
| [`ProductsController.cs`](Pastisserie.API/Controllers/ProductsController.cs) | CRUD de productos | ✅ Implementado |
| [`PaymentsController.cs`](Pastisserie.API/Controllers/PaymentsController.cs) | Integración con MercadoPago | ✅ Implementado |

---

## Controllers Faltantes Identificados

### 1. CartController (Carrito de Compras)

**Propósito**: Gestionar el carrito de compras de los usuarios, permitiendo agregar, actualizar, eliminar items y vaciar el carrito.

**Repositorio disponible**: [`CartReservation`](Pastisserie.Domain/Entities/CartReservation.cs) existe en Domain pero no está expuesto.

**Endpoints requeridos**:

| Método | Endpoint | Descripción | Frontend |
|--------|----------|-------------|----------|
| GET | `/api/carrito` | Obtener carrito del usuario | [`cartService.getCart()`](pastisserie-front/src/services/cartService.ts:16) |
| POST | `/api/carrito/items` | Agregar item al carrito | [`cartService.addToCart()`](pastisserie-front/src/services/cartService.ts:22) |
| PUT | `/api/carrito/items/{id}` | Actualizar cantidad de un item | [`cartService.updateCartItem()`](pastisserie-front/src/services/cartService.ts:28) |
| DELETE | `/api/carrito/items/{id}` | Eliminar un item del carrito | [`cartService.removeFromCart()`](pastisserie-front/src/services/cartService.ts:34) |
| DELETE | `/api/carrito/clear` | Vaciar el carrito | [`cartService.clearCart()`](pastisserie-front/src/services/cartService.ts:40) |

**Integración con Frontend**:
- Conectar con [`CartContext.tsx`](pastisserie-front/src/context/CartContext.tsx) que ya usa `cartService`
- El servicio espera formato: `{ data: Carrito, succeeded: boolean }`

---

### 2. OrdersController (Gestión de Pedidos)

**Propósito**: Manejar el ciclo de vida completo de los pedidos, desde la creación hasta la entrega.

**Repositorio disponible**: [`OrderRepository`](Pastisserie.Infrastructure/Repositories/OrderRepository.cs) ✅ existe

**Entidad**: [`Order`](Pastisserie.Domain/Entities/Order.cs) con máquina de estados completa

**Endpoints requeridos**:

| Método | Endpoint | Descripción | Frontend |
|--------|----------|-------------|----------|
| GET | `/api/pedidos` | Listar todos los pedidos (Admin) | [`orderService.getAllOrders()`](pastisserie-front/src/services/orderService.ts:48) |
| GET | `/api/pedidos/mis-pedidos` | Pedidos del cliente actual | [`orderService.getMyOrders()`](pastisserie-front/src/services/orderService.ts:41) |
| GET | `/api/pedidos/{id}` | Obtener detalle de un pedido | - |
| POST | `/api/pedidos` | Crear nuevo pedido (checkout) | [`orderService.createOrder()`](pastisserie-front/src/services/orderService.ts:25) |
| PUT | `/api/pedidos/{id}/estado` | Actualizar estado del pedido (Admin) | [`orderService.updateStatus()`](pastisserie-front/src/services/orderService.ts:55) |
| POST | `/api/pedidos/{id}/cancelar` | Cancelar un pedido | - |

**Estados del pedido** (del Domain):
- PendientePago → Pagado → EnPreparacion → ListoParaEntrega → EnCamino → Entregado
- Estados finales: Cancelado, PagoRechazado

**Integración con Frontend**:
- Conectar con [`checkout.tsx`](pastisserie-front/src/pages/checkout.tsx) para crear pedidos
- Conectar con [`adminOrders.tsx`](pastisserie-front/src/pages/admin/adminOrders.tsx) para gestión admin
- Conectar con [`pedidosAdmin.tsx`](pastisserie-front/src/pages/admin/pedidosAdmin.tsx) para listado admin
- Mapper requerido para convertir estados backend a frontend

---

### 3. CategoriesController (Categorías de Productos)

**Propósito**: Gestionar las categorías de productos para el catálogo y filtros.

**Repositorio disponible**: [`CategoryRepository`](Pastisserie.Infrastructure/Repositories/CategoryRepository.cs) ✅ existe

**Entidad**: [`Category`](Pastisserie.Domain/Entities/Category.cs)

**Endpoints requeridos**:

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/categorias` | Listar todas las categorías |
| GET | `/api/categorias/{id}` | Obtener categoría por ID |
| POST | `/api/categorias` | Crear nueva categoría (Admin) |
| PUT | `/api/categorias/{id}` | Actualizar categoría (Admin) |
| DELETE | `/api/categorias/{id}` | Eliminar categoría (Admin) |

**Integración con Frontend**:
- Conectar con [`catalogo.tsx`](pastisserie-front/src/pages/catalogo.tsx) para cargar categorías dinámicamente
- Conectar con [`categoriasAdmin.tsx`](pastisserie-front/src/pages/admin/categoriasAdmin.tsx) para CRUD admin
- El frontend actualmente tiene un selector hardcodeado en [`productosAdmin.tsx`](pastisserie-front/src/pages/admin/productosAdmin.tsx:221)

---

### 4. ReviewsController (Reseñas de Productos)

**Propósito**: Gestionar las reseñas de productos, incluyendo creación, aprobación y eliminación.

**Repositorio disponible**: No existe - **requiere creación**

**Entidad**: [`Review`](Pastisserie.Domain/Entities/Review.cs)

**Endpoints requeridos**:

| Método | Endpoint | Descripción | Frontend |
|--------|----------|-------------|----------|
| GET | `/api/resenas/producto/{productId}` | Obtener reseñas de un producto | [`reviewService.getByProduct()`](pastisserie-front/src/services/reviewService.ts:18) |
| GET | `/api/resenas/pendientes` | Reseñas pendientes de aprobación (Admin) | [`reviewService.getPending()`](pastisserie-front/src/services/reviewService.ts:35) |
| POST | `/api/resenas` | Crear nueva reseña | [`reviewService.create()`](pastisserie-front/src/services/reviewService.ts:24) |
| PUT | `/api/resenas/{id}/aprobar` | Aprobar reseña (Admin) | [`reviewService.approve()`](pastisserie-front/src/services/reviewService.ts:41) |
| DELETE | `/api/resenas/{id}` | Eliminar reseña (Admin) | [`reviewService.delete()`](pastisserie-front/src/services/reviewService.ts:47) |

**Integración con Frontend**:
- Conectar con [`ProductReviews.tsx`](pastisserie-front/src/components/ProductReviews.tsx) para mostrar reseñas
- Conectar con [`productDetail.tsx`](pastisserie-front/src/pages/productDetail.tsx) para sección de reseñas

---

### 5. PromotionsController (Promociones)

**Propósito**: Gestionar las promociones y ofertas especiales del negocio.

**Repositorio disponible**: No existe - **requiere creación**

**Entidad**: [`Promotion`](Pastisserie.Domain/Entities/Promotion.cs)

**Endpoints requeridos**:

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/promociones` | Listar promociones activas |
| GET | `/api/promociones/{id}` | Obtener promoción por ID |
| POST | `/api/promociones` | Crear nueva promoción (Admin) |
| PUT | `/api/promociones/{id}` | Actualizar promoción (Admin) |
| DELETE | `/api/promociones/{id}` | Eliminar promoción (Admin) |

**Integración con Frontend**:
- Conectar con [`promociones.tsx`](pastisserie-front/src/pages/promociones.tsx) - actualmente muestra contenido estático

---

### 6. DashboardController (Estadísticas del Admin)

**Propósito**: Proporcionar KPIs y datos estadísticos para el dashboard administrativo.

**Repositorio disponible**: Usar [`OrderRepository`](Pastisserie.Infrastructure/Repositories/OrderRepository.cs) existente

**Endpoints requeridos**:

| Método | Endpoint | Descripción | Frontend |
|--------|----------|-------------|----------|
| GET | `/api/dashboard/estadisticas` | KPIs principales (ventas, pedidos, productos) | [`dashboardService.getStats()`](pastisserie-front/src/services/dashboardService.ts:4) |
| GET | `/api/dashboard/ventas-semana` | Ventas de los últimos 7 días | - |
| GET | `/api/dashboard/top-productos` | Productos más vendidos | - |

**Respuesta esperada**:
```typescript
interface DashboardStats {
  totalVentas: number;
  pedidosHoy: number;
  productosVendidos: number;
  promocionesActivas: number;
  ventasSemanales: { dia: string; monto: number }[];
  topProductos: { nombre: string; cantidad: number }[];
}
```

**Integración con Frontend**:
- Actualizar [`dashboardService.ts`](pastisserie-front/src/services/dashboardService.ts) para usar endpoints reales
- Conectar con [`dashboard.tsx`](pastisserie-front/src/pages/admin/dashboard.tsx)

---

### 7. UsersController (Gestión de Usuarios)

**Propósito**: Gestionar perfiles de usuarios, direcciones y preferencias.

**Repositorio disponible**: [`UserRepository`](Pastisserie.Infrastructure/Repositories/UserRepository.cs) ✅ existe

**Entidades**: [`User`](Pastisserie.Domain/Entities/User.cs), [`Address`](Pastisserie.Domain/Entities/Address.cs)

**Endpoints requeridos**:

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/usuarios/perfil` | Obtener perfil del usuario actual |
| PUT | `/api/usuarios/perfil` | Actualizar perfil del usuario |
| GET | `/api/usuarios/direcciones` | Listar direcciones del usuario |
| POST | `/api/usuarios/direcciones` | Agregar nueva dirección |
| PUT | `/api/usuarios/direcciones/{id}` | Actualizar dirección |
| DELETE | `/api/usuarios/direcciones/{id}` | Eliminar dirección |

**Integración con Frontend**:
- Conectar con [`perfil.tsx`](pastisserie-front/src/pages/perfil.tsx) para gestión de perfil
- Conectar con [`checkout.tsx`](pastisserie-front/src/pages/checkout.tsx) para seleccionar dirección de envío

---

## Resumen de Prioridades

| Priority | Controller | Reason |
|----------|------------|--------|
| 🔴 Alta | CartController | Carrito es esencial para compras |
| 🔴 Alta | OrdersController | Checkout y seguimiento de pedidos |
| 🟡 Media | CategoriesController | Filtros en catálogo |
| 🟡 Media | ReviewsController | Reseñas en productos |
| 🟢 Baja | PromotionsController | Promociones |
| 🟢 Baja | DashboardController | Estadísticas admin |
| 🟢 Baja | UsersController | Perfil y direcciones |

---

## Servicios y Repositorios Disponibles

### Repositorios Implementados
- ✅ [`ProductRepository`](Pastisserie.Infrastructure/Repositories/ProductRepository.cs)
- ✅ [`CategoryRepository`](Pastisserie.Infrastructure/Repositories/CategoryRepository.cs)
- ✅ [`OrderRepository`](Pastisserie.Infrastructure/Repositories/OrderRepository.cs)
- ✅ [`PaymentRepository`](Pastisserie.Infrastructure/Repositories/PaymentRepository.cs)
- ✅ [`UserRepository`](Pastisserie.Infrastructure/Repositories/UserRepository.cs)

### Repositorios por Crear
- ⚠️ ReviewRepository (para ReviewsController)
- ⚠️ PromotionRepository (para PromotionsController)
- ⚠️ CartRepository (para CartController) - puede usar CartReservation existente

---

## Patrón de Implementación Recomendado

Seguir el mismo patrón de [`ProductsController.cs`](Pastisserie.API/Controllers/ProductsController.cs):

1. Usar `[ApiController]` y `[Route("api/[controller]")]`
2. Inyectar repositorio через constructor
3. Usar DTOs para requests y responses
4. Implementar autenticación con `[Authorize]` y roles
5. Mapear entidades a responses usando métodos privados
6. Manejo de errores con try-catch y logs
