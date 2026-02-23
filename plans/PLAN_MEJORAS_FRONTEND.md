# Plan de Mejoras para Pastisserie Frontend

## Resumen Ejecutivo

Este documento presenta un análisis exhaustivo del código completo del proyecto PastisserieAPI, identificando inconsistencias, deuda técnica y áreas de mejora. El plan está organizado en capítulos lógicos por funcionalidad, con detalles específicos sobre cambios requeridos, archivos a modificar, dependencias necesarias y orden de implementación recomendado.

---

## Hallazgos Principales

### Arquitectura del Sistema

El sistema sigue una arquitectura limpia (Clean Architecture) con cuatro proyectos backend:

- **Pastisserie.Domain**: Entidades y lógica de negocio (Order, Product, Category, User, Review, Promotion, Address)
- **Pastisserie.Application**: DTOs, Validadores, MediatR Commands/Queries
- **Pastisserie.Infrastructure**: Repositorios, Servicios externos (MercadoPago, Email)
- **Pastisserie.API**: Controllers Web API

El frontend está construido con React 19 + TypeScript + Vite + Tailwind CSS.

### Problemas Críticos Identificados

1. **Falta de Controladores API**: Solo existen 3 controllers (Auth, Products, Payments). Faltan Orders, Categories, Reviews, Promotions, Users, Cart
2. **Dashboard Mockeado**: El servicio de dashboard retorna datos hardcodeados
3. **Inconsistencias de Tipado**: Frontend usa convenciones inconsistentes (PascalCase vs camelCase)
4. **Carrito Desconectado**: No existe CartController pero el frontend espera endpoints de carrito
5. **Reviews sin Controller**: El frontend tiene reviewService pero no existe ReviewsController
6. **Promociones sin datos**: La página de promociones muestra contenido estático

---

## Capítulo 1: Autenticación y Autorización

### Estado Actual

- ✅ AuthController implementado con login/register
- ✅ JWT con middleware de validación
- ✅ Frontend tiene AuthContext con gestión de tokens
- ⚠️ Validación de roles en frontend es manual

### Cambios Requeridos

#### 1.1 Mejorar validación de roles en frontend

**Archivos a modificar:**
- `src/context/AuthContext.tsx` - Líneas 20-39 (getRoleFromToken)
- `src/components/ProtectedRoute.tsx`

**Descripción:**
El frontend extrae el rol del JWT token manualmente. Esto debe robustedarse para manejar los diferentes formatos de claim que puede usar .NET.

```typescript
// Mejora propuesta para getRoleFromToken
const getRoleFromToken = (token: string): string => {
  try {
    const payload = decodeJWT(token);
    // Intentar múltiples ubicaciones del claim de rol
    return payload["role"] || 
           payload["Role"] ||
           payload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] ||
           payload["roles"]?.[0] ||
           "Cliente";
  } catch {
    return "Cliente";
  }
};
```

**Dependencias necesarias:** Ninguna nueva

**Compatibilidad con backend:**
- El backend usa `UserRole` enum: Cliente, Administrador, Domiciliario
- Los claims se configuran en TokenService

**Orden de implementación:** 1

---

## Capítulo 2: Gestión de Productos y Catálogo

### Estado Actual

- ✅ ProductsController implementado con CRUD
- ✅ Frontend tiene productService con getAll, getById, create, update, delete
- ✅ Tipos estandarizados con mapper
- ✅ **IMPLEMENTADO**: Tipos de Producto estandarizados

### Cambios Realizados

#### 2.1 Estandarizar tipos de Producto - ✅ COMPLETADO

**Archivos modificados:**
- `src/types/index.ts` - Tipos de Producto actualizados
- `src/services/productService.ts` - Actualizado para usar mapper
- `src/mappers/productMapper.ts` - Mapper creado para convertir entre frontend y backend
- `src/pages/catalogo.tsx` - Actualizado para usar el servicio
- `src/pages/admin/productosAdmin.tsx` - Actualizado para usar el servicio
- `src/pages/productDetail.tsx` - Actualizado para usar el servicio

**Solución implementada:**
Se creó el mapper en `src/mappers/productMapper.ts` con las funciones:
- `toBackendProduct()` - Convierte tipos frontend a formato backend (PascalCase)
- `fromBackendProduct()` - Convierte respuesta backend a tipos frontend (camelCase)

**Resultado:** El frontend ahora envía correctamente `Nombre`, `Precio`, `CategoriaId` al backend y recibe respuestas mapeadas correctamente.

---

## Capítulo 3: Sistema de Carrito de Compras

### Estado Actual

- ✅ CartController implementado en backend
- ✅ Frontend usa CartContext con integración a backend
- ✅ **IMPLEMENTADO**: Carrito conectado al backend

### Cambios Realizados

#### 3.1 Integración de carrito con backend - ✅ COMPLETADO

**Archivos modificados/creados:**
- `src/services/cartService.ts` - Actualizado para usar CartController
- `src/context/CartContext.tsx` - Integración con backend
- `src/mappers/cartMapper.ts` - Mapper para respuestas del carrito
- `src/types/index.ts` - Tipos de Carrito actualizados

**Funcionalidades implementadas:**
- GET `/api/carrito` - Obtener carrito del usuario
- POST `/api/carrito/items` - Agregar item al carrito
- PUT `/api/carrito/items/{id}` - Actualizar cantidad
- DELETE `/api/carrito/items/{id}` - Eliminar item
- DELETE `/api/carrito/clear` - Vaciar carrito

---

## Capítulo 4: Gestión de Pedidos

### Estado Actual

- ✅ OrdersController implementado en backend
- ✅ Frontend tiene orderService integrado
- ✅ **IMPLEMENTADO**: Sistema de pedidos conectado al backend

### Cambios Realizados

#### 4.1 Integración de pedidos con backend - ✅ COMPLETADO

**Archivos modificados/creados:**
- `src/services/orderService.ts` - Actualizado para usar OrdersController
- `src/mappers/orderMapper.ts` - Mapper para respuestas de pedidos
- `src/types/index.ts` - Tipos de Pedido actualizados
- `src/pages/checkout.tsx` - Creación de pedidos
- `src/pages/admin/adminOrders.tsx` - Gestión de pedidos admin
- `src/pages/admin/dashboard.tsx` - Integración con estadísticas

**Funcionalidades implementadas:**
- GET `/api/pedidos` - Listar todos los pedidos (Admin)
- GET `/api/pedidos/mis-pedidos` - Pedidos del cliente
- GET `/api/pedidos/{id}` - Detalle de pedido
- POST `/api/pedidos` - Crear nuevo pedido
- PUT `/api/pedidos/{id}/estado` - Actualizar estado (Admin)
- POST `/api/pedidos/{id}/cancelar` - Cancelar pedido

---

## Capítulo 5: Gestión de Categorías

### Estado Actual

- ✅ CategoriesController implementado en backend
- ✅ Frontend tiene categoryService integrado
- ✅ **IMPLEMENTADO**: Sistema de categorías conectado al backend

### Cambios Realizados

#### 5.1 Integración de categorías con backend - ✅ COMPLETADO

**Archivos modificados/creados:**
- `src/services/categoryService.ts` - Nuevo servicio para CategoriesController
- `src/mappers/categoryMapper.ts` - Mapper para respuestas de categorías
- `src/types/index.ts` - Tipo Categoria agregado
- `src/pages/admin/categoriasAdmin.tsx` - CRUD de categorías
- `src/pages/catalogo.tsx` - Carga categorías dinámicamente

**Funcionalidades implementadas:**
- GET `/api/categorias` - Listar todas las categorías
- GET `/api/categorias/{id}` - Obtener categoría por ID
- POST `/api/categorias` - Crear nueva categoría (Admin)
- PUT `/api/categorias/{id}` - Actualizar categoría (Admin)
- DELETE `/api/categorias/{id}` - Eliminar categoría (Admin)

---

## Capítulo 6: Sistema de Reseñas

### Estado Actual

- ✅ ReviewsController implementado en backend
- ✅ Frontend tiene reviewService integrado
- ✅ **IMPLEMENTADO**: Sistema de reseñas conectado al backend

### Cambios Realizados

#### 6.1 Integración de reseñas con backend - ✅ COMPLETADO

**Archivos modificados/creados:**
- `src/services/reviewService.ts` - Actualizado para usar ReviewsController
- `src/mappers/reviewMapper.ts` - Mapper para respuestas de reseñas
- `src/types/index.ts` - Tipos de Reseña agregados
- `src/pages/productDetail.tsx` - Muestra reseñas del producto
- `src/components/ProductReviews.tsx` - Integración completa

**Funcionalidades implementadas:**
- GET `/api/resenas/producto/{id}` - Reseñas de un producto
- GET `/api/resenas/pendientes` - Reseñas pendientes (Admin)
- POST `/api/resenas` - Crear reseña
- PUT `/api/resenas/{id}/aprobar` - Aprobar reseña (Admin)
- DELETE `/api/resenas/{id}` - Eliminar reseña (Admin)

---

## Capítulo 7: Dashboard y Estadísticas

### Estado Actual

- ✅ DashboardController implementado en backend
- ✅ Frontend tiene dashboardService conectado a API real
- ✅ **IMPLEMENTADO**: Dashboard con datos reales del backend

### Cambios Realizados

#### 7.1 Integración de dashboard con backend - ✅ COMPLETADO

**Archivos modificados:**
- `src/services/dashboardService.ts` - Conectado a DashboardController
- `src/pages/admin/dashboard.tsx` - Muestra datos reales

**Funcionalidades implementadas:**
- GET `/api/dashboard/estadisticas` - KPIs y datos para gráficos
- GET `/api/dashboard/ventas-semana` - Ventas por día
- GET `/api/dashboard/top-productos` - Productos más vendidos

**Datos mostrados:**
- Total de ventas
- Pedidos de hoy
- Productos vendidos
- Promociones activas
- Ventas semanales (gráfico)
- Top productos (gráfico)

---

## Capítulo 8: Promociones

### Estado Actual

- ✅ PromotionsController implementado en backend
- ✅ Frontend tiene promotionService conectado
- ✅ **IMPLEMENTADO**: Sistema de promociones conectado al backend

### Cambios Realizados

#### 8.1 Integración de promociones con backend - ✅ COMPLETADO

**Archivos modificados/creados:**
- `src/services/promotionService.ts` - Nuevo servicio para PromotionsController
- `src/mappers/promotionMapper.ts` - Mapper para respuestas de promociones
- `src/types/index.ts` - Tipo Promocion agregado
- `src/pages/promociones.tsx` - Carga promociones desde API

**Funcionalidades implementadas:**
- GET `/api/promociones` - Listar promociones activas
- GET `/api/promociones/{id}` - Obtener promoción por ID
- POST `/api/promociones` - Crear promoción (Admin)
- PUT `/api/promociones/{id}` - Actualizar promoción (Admin)
- DELETE `/api/promociones/{id}` - Eliminar promoción (Admin)

---

## Capítulo 9: Integración de Pagos con MercadoPago

### Estado Actual

- ✅ PaymentsController implementado en backend
- ✅ Frontend tiene paymentService integrado
- ✅ Checkout completo con flujo de MercadoPago
- ✅ **IMPLEMENTADO**: Sistema de pagos con MercadoPago

### Cambios Realizados

#### 9.1 Integración de pagos con MercadoPago - ✅ COMPLETADO

**Archivos modificados/creados:**
- `src/services/paymentService.ts` - Servicio para PaymentsController
- `src/mappers/paymentMapper.ts` - Mapper para respuestas de pagos
- `src/types/index.ts` - Tipos de Pago agregados
- `src/pages/checkout.tsx` - Flujo completo de pago

**Funcionalidades implementadas:**
- POST `/api/payments` - Crear preferencia de pago en MercadoPago
- GET `/api/payments/order/{orderId}` - Obtener pago por orden
- GET `/api/payments/{id}` - Obtener pago por ID
- GET `/api/payments/{paymentId}/status` - Consultar estado en MercadoPago
- POST `/api/payments/confirm` - Confirmar manualmente un pago

**Flujo de pago implementado:**
1. Usuario completa formulario de envío
2. Selecciona método de pago (MercadoPago o ContraEntrega)
3. Se crea el pedido en el backend
4. Si es MercadoPago: se crea el pago y se redirige a la URL de pago
5. Si es ContraEntrega: se confirma el pedido sin pago inmediato

**Tipos de pago soportados:**
- MercadoPago (Tarjeta, PSE, Efectivo)
- ContraEntrega (pago al recibir)

---

## Capítulo 10: Mejoras de UX/UI y Robustez

### Cambios Requeridos

#### 10.1 Manejo de errores global

**Archivos a modificar:**
- `src/api/axios.ts` - Agregar interceptor de errores
- `src/App.tsx` - Agregar ErrorBoundary

```typescript
// En axios.ts - Interceptor de respuesta
api.interceptors.response.use(
  response => response,
  error => {
    if (error.response?.status === 401) {
      localStorage.clear();
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);
```

#### 10.2 Loading states consistentes

**Archivos a modificar:**
- Todos los componentes que hacen llamadas API

#### 10.3 Validación de formularios

**Archivos a modificar:**
- `src/pages/login.tsx`
- `src/pages/register.tsx`
- `src/pages/checkout.tsx`

**Dependencias necesarias:**
- react-hook-form (opcional, mejorar validación)

**Orden de implementación:** 10

---

## Resumen de Implementación

| Orden | Capítulo | Prioridad | Complejidad | Estado |
|-------|----------|-----------|-------------|--------|
| 1 | Autenticación | Alta | Baja | ✅ Completado |
| 2 | Productos/Catálogo | Alta | Media | ✅ Completado |
| 3 | Carrito | Alta | Alta | ✅ Completado |
| 4 | Pedidos | Alta | Alta | ✅ Completado |
| 5 | Categorías | Media | Media | ✅ Completado |
| 6 | Reseñas | Media | Media | ✅ Completado |
| 7 | Dashboard | Alta | Media | ✅ Completado |
| 8 | Promociones | Baja | Baja | ✅ Completado |
| 9 | Pagos | Alta | Alta | ✅ Completado |
| 10 | UX/UI | Media | Baja | ⏳ Pendiente |

---

## Dependencias Entre Capítulos

```
[1. Auth] ─────┬──> [2. Productos]
               │
               ├──> [3. Carrito] ──> [4. Pedidos] ──> [9. Pagos]
               │
               ├──> [5. Categorías] ─> [2. Productos]
               │
               ├──> [6. Reseñas] ──> [2. Productos]
               │
               └──> [7. Dashboard] <── [4. Pedidos]

[8. Promociones] ─────> [2. Productos]

[10. UX/UI] ───> TODOS (mejora transversal)
```

---

## Recomendaciones Adicionales

1. **Tests**: Agregar tests unitarios y de integración
2. **Documentación API**: Swagger ya configurado, asegurar cobertura
3. **Logging**: Agregar logging estructurado en backend
4. **Caching**: Implementar cache para catálogo
5. **Optimización**: Code splitting para bundles menores
