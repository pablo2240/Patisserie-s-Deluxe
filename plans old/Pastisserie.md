# 🍰 Patisserie's Deluxe - Documentación Técnica Completa del Proyecto

> **Versión:** 2.0 (Versión Completa Integrada)  
> **Fecha:** 20 de febrero de 2026  
> **Stack:** .NET 8+, Entity Framework Core, SQL Server, React  
> **Estado:** Reinicio arquitectónico - Documentación consolidada  
> **Ubicación:** Medellín, Colombia - Comuna 11 (Laureles-Estadio) y Comuna 12 (La América)

---

## 📋 Tabla de Contenidos

1. [Contexto del Proyecto](#1-contexto-del-proyecto)
2. [Modelo de Negocio](#2-modelo-de-negocio)
3. [Reglas de Negocio (CRÍTICAS)](#3-reglas-de-negocio-críticas)
4. [Requisitos Funcionales y No Funcionales](#4-requisitos-funcionales-y-no-funcionales)
5. [Arquitectura del Sistema](#5-arquitectura-del-sistema)
6. [Modelo de Dominio Completo](#6-modelo-de-dominio-completo)
7. [Máquina de Estados del Pedido](#7-máquina-de-estados-del-pedido)
8. [Casos de Uso por Actor](#8-casos-de-uso-por-actor)
9. [Funcionalidades del MVP](#9-funcionalidades-del-mvp)
10. [Estructura del Proyecto](#10-estructura-del-proyecto)
11. [Roadmap Técnico](#11-roadmap-técnico)
12. [Decisiones Técnicas Críticas](#12-decisiones-técnicas-críticas)
13. [Setup Inicial](#13-setup-inicial)

---

## 1. Contexto del Proyecto

### 1.1 ¿Qué es Patisserie's Deluxe?

**Patisserie's Deluxe** es una panadería/pastelería tradicional de barrio con sede física fija en Medellín que decidió dar el salto tecnológico. **NO es una pastelería nueva**, sino un negocio establecido que busca expandirse digitalmente sin abrir nuevos locales físicos.

### 1.2 Características Clave del Negocio

#### **Canal 100% Digital**
- ✅ Venta exclusivamente online
- ❌ **NO hay atención presencial en mostrador** para este modelo
- ❌ **NO hay opción de "Recoger en tienda"**
- ✅ **Delivery obligatorio** como única forma de entrega

#### **Restricción Geográfica Estricta**
- 📍 Opera ÚNICAMENTE en:
  - **Comuna 11:** Laureles-Estadio
  - **Comuna 12:** La América
- ⚠️ Backend DEBE validar coordenadas geográficas
- ⚠️ No se permite registro fuera de estas zonas

#### **Modelo Simplificado**
- ❌ **NO hay pedidos personalizados** (solo catálogo estándar)
- ❌ **NO hay chat en vivo**
- ❌ **NO hay edición de ingredientes**
- ✅ Venta SOLO de productos estandarizados

#### **Horario Operativo Estricto (Regla R2)**
- ⏰ **8:00 AM - 7:00 PM**
- ✅ Fuera de horario: catálogo visible pero **checkout bloqueado**
- ✅ Pedidos iniciados antes del cierre continúan normalmente

### 1.3 Objetivos del Reinicio

Este proyecto se reinicia desde cero porque:

1. ❌ **No había arquitectura definida**
2. ❌ **Lógica de negocio dispersa y confusa**
3. ❌ **No había reglas claras implementadas**
4. ❌ **Imposible de mantener o escalar**

**Objetivos del nuevo proyecto:**

1. ✅ **Arquitectura Clean Architecture profesional**
2. ✅ **Todas las reglas de negocio documentadas e implementadas**
3. ✅ **Backend robusto listo para consumo desde frontend**
4. ✅ **Código mantenible y escalable**
5. ✅ **Entrega rápida pero sin deuda técnica**

### 1.4 Diferenciadores Técnicos

- **Cálculo justo de envío:** Fórmula de Haversine (distancia real en km)
- **Inmutabilidad de precios:** Pedidos congelan precio histórico
- **Sistema de reportes:** Gestión de entregas fallidas
- **Billetera domiciliarios:** Pago justo por kilómetros recorridos
- **Reserva temporal de stock:** 5 minutos exactos
- **Límites anti-acaparamiento:** 10 unidades/producto, 20/pedido

---

## 2. Modelo de Negocio

### 2.1 Flujo Operativo Principal

```
Cliente ve catálogo → Agrega al carrito (reserva 5 min) → Checkout
    ↓
Sistema calcula distancia (Haversine) + costo envío
    ↓
Redirección a Wompi (pago)
    ↓
Webhook confirma pago → Descuenta stock → Genera factura PDF
    ↓
Admin prepara pedido → Asigna domiciliario
    ↓
Domiciliario entrega → Marca como "Entregado"
    ↓
Sistema actualiza billetera domiciliario
    ↓
Cliente puede dejar reseña
```

### 2.2 Usuarios del Sistema

#### 👤 **Cliente (Usuario Final)**

**Registro y Perfil:**
- ✅ Registro con validación de email único
- ✅ **Una sola dirección permitida** (no múltiples)
- ⚠️ **DEBE estar en Comuna 11 o 12** (validación geográfica)
- ✅ Almacena coordenadas (latitud/longitud) para cálculo de envío
- ✅ CRUD de perfil (nombre, teléfono, contraseña)

**Compras:**
- ✅ Ve catálogo activo
- ✅ Busca y filtra productos
- ✅ Agrega al carrito (reserva temporal 5 min)
- ✅ **Límites:** 10 unidades/producto, 20 unidades/pedido total
- ✅ Paga vía Wompi (tarjeta, Nequi, PSE)
- ❌ **NO hay pago contra entrega** (productos delicados)

**Post-Compra:**
- ✅ Recibe factura PDF automática (formato PAT-YYYY-XXXXX)
- ✅ Rastrea estado del pedido en tiempo real
- ✅ Ve historial completo de pedidos
- ✅ **CRUD de reseñas** (solo si pedido está "Entregado")

**Reportes:**
- ✅ Si pedido es "NoEntregado", tiene **3 días** para reclamar presencialmente
- ✅ Opciones: Devolución de pago o reprogramación de entrega

#### 🛠️ **Administrador (Operativo/Encargado)**

**Gestión de Catálogo:**
- ✅ CRUD de productos (crear, editar, activar/inactivar)
- ✅ CRUD de categorías
- ✅ Gestión de promociones con reglas específicas
- ✅ Control de stock en tiempo real

**Gestión de Personal:**
- ✅ CRUD de usuarios (bloqueo/activación)
- ✅ CRUD de domiciliarios
- ✅ CRUD de otros administradores

**Logística:**
- ✅ Ve todos los pedidos por estado
- ✅ Cambia estados: "PendientePago" → "EnPreparación" → "ListoParaEntrega"
- ✅ **Asigna domiciliarios manualmente**
- ✅ Gestiona pedidos "NoEntregado" (Regla RI)

**Resolución de Conflictos (Regla RI):**
- ✅ Panel de reportes de entregas fallidas
- ✅ Gestión presencial en caja:
  - **Devolución de Pago:** Entrega dinero en efectivo
  - **Devolución de Compra:** Valida stock y reprograma entrega

**Análisis:**
- ✅ Dashboard con métricas clave
- ✅ Gráficos de ventas semanales
- ✅ Productos más vendidos
- ✅ Transacciones de Wompi

#### 🚴 **Domiciliario (Logística)**

**Vista de Trabajo:**
- ✅ Lista de pedidos asignados a él
- ✅ Dirección del cliente + mapa
- ✅ Hoja de ruta optimizada

**Acciones:**
- ✅ Cambia estado a "EnCamino" al recoger pedido
- ✅ Marca como "Entregado" al completar
- ✅ Marca como "NoEntregado" si cliente no aparece
- ❌ **NO puede cambiar estados de pedidos no asignados**

**Billetera Virtual:**
- ✅ Ve acumulado mensual de ganancias
- ✅ Cálculo: `DistanciaKm × TarifaPorKm`
- ✅ Solo cuenta pedidos en estado "Entregado"
- ✅ Historial mensual detallado

### 2.3 Cálculo de Envío (Haversine)

**Fórmula:**
```
a = sin²(Δlat/2) + cos(lat1) × cos(lat2) × sin²(Δlon/2)
c = 2 × atan2(√a, √(1−a))
distancia = R × c

Donde:
- R = 6371 km (radio de la Tierra)
- Δlat = lat2 - lat1
- Δlon = lon2 - lon1
```

**Implementación:**
- ✅ Coordenadas pastelería (X) vs coordenadas cliente (Y)
- ✅ Cálculo directo, gratuito y rápido
- ✅ Se calcula ANTES del pago
- ✅ Resultado se congela en el pedido (inmutabilidad)

**Tarifas:**
```
CostoEnvio = DistanciaKm × TarifaBasePorKm
GananciaDomiciliario = DistanciaKm × TarifaPorKm
```

### 2.4 Gestión de Inventario

#### **Stock Temporal (Reserva de 5 minutos)**
```
Al agregar al carrito:
  StockReservado += cantidad
  Timestamp = ahora
  
Después de 5 minutos (si no pagó):
  StockReservado -= cantidad
  Producto vuelve a estar disponible
```

#### **Stock Real (Deducción definitiva)**
```
Al confirmar pago (webhook Wompi):
  StockReal -= cantidad
  StockReservado -= cantidad
```

#### **Liberación de Stock**
```
Si pago es rechazado:
  StockReservado -= cantidad
  (Stock real nunca se tocó)
```

### 2.5 Sistema de Promociones

**Reglas especiales:**
- ✅ Promoción aplica a nivel de producto individual
- ✅ Si `CompraMaximaPorUsuario = 1`:
  - Backend valida si usuario ya compró ese producto (estado "Entregado")
  - Bloquea agregar al carrito si ya lo compró
- ✅ Promoción puede tener fecha de inicio/fin
- ✅ Promoción puede combinarse con límites de stock

### 2.6 Facturación Automática

**Generación:**
```
Trigger: Webhook Wompi confirma pago exitoso
Formato: PAT-YYYY-XXXXX (ej: PAT-2026-00001)
Contenido PDF inmutable:
  - Datos del cliente (nombre, dirección, teléfono)
  - Detalle de productos (nombre, cantidad, precio histórico)
  - Subtotal + Costo de envío = Total
  - TransactionId de Wompi
  - Fecha y hora de generación
```

**Envío:**
- ✅ PDF enviado automáticamente al email del cliente
- ✅ Plazo máximo: 5 minutos después del pago
- ✅ Factura almacenada en servidor
- ✅ Cliente puede descargar desde su historial

---

## 3. Reglas de Negocio (CRÍTICAS)

> ⚠️ **ESTAS REGLAS SON OBLIGATORIAS Y DEBEN SER VALIDADAS POR EL BACKEND**

### 3.1 Reglas Generales (RG)

#### **RG-01: Roles del Sistema**
```
Roles válidos: Cliente, Administrador, Domiciliario
- NO existe rol "Invitado" para acciones transaccionales
- Un usuario solo puede tener UN rol asignado
- El rol determina los permisos y endpoints accesibles
```

#### **RG-02: Geolocalización Obligatoria**
```
Restricción geográfica ESTRICTA:
- Solo se permiten direcciones en:
  * Comuna 11 (Laureles–Estadio)
  * Comuna 12 (La América)
  
Validación:
- Backend debe tener tabla de Barrios con comunas permitidas
- Al registrar/editar dirección, validar BarrioId pertenece a comuna 11 o 12
- Rechazar con error 400 si comuna no válida
```

#### **RG-03: Dirección Única por Usuario**
```
- Cada usuario tiene EXACTAMENTE una dirección
- NO se permite tener múltiples direcciones
- Para cambiar dirección, se actualiza la existente (no se crea nueva)
- La dirección incluye:
  * AddressLine (texto)
  * BarrioId (FK a tabla Barrio)
  * Latitude (decimal)
  * Longitude (decimal)
```

#### **RG-04: Disponibilidad de Productos**
```
Un producto SOLO puede agregarse al carrito si:
  Stock > 0 AND IsActive = true
  
Backend debe retornar:
  - 400 Bad Request si Stock = 0
  - 400 Bad Request si IsActive = false
  - Flag "outOfStock": true en respuesta GET de productos con Stock = 0
```

#### **RG-05: Deducción de Inventario**
```
El stock REAL se descuenta ÚNICAMENTE cuando:
  - Webhook de Mercado Pago confirma pago exitoso
  - Estado del pedido cambia de "PendientePago" a "Pagado"
  
NUNCA antes. El stock reservado es temporal y no afecta el stock real.
```

### 3.2 Reglas de Negocio (RN)

#### **RN-01: Reserva Temporal de Stock**
```
Al agregar producto al carrito:
  1. Crear registro en tabla CarritoReserva
  2. StockReservado += cantidad
  3. FechaReserva = DateTime.Now
  4. FechaExpiracion = DateTime.Now.AddMinutes(5)
  
Job automático cada minuto:
  1. Buscar reservas donde FechaExpiracion < DateTime.Now
  2. StockReservado -= cantidad
  3. Eliminar registro de CarritoReserva
  4. Notificar al frontend (opcional: WebSocket)
```

#### **RN-02: Límites de Compra Anti-Acaparamiento**
```
Por producto:
  - Máximo 10 unidades del mismo producto por pedido
  
Por pedido total:
  - Máximo 20 unidades sumando todos los productos
  
Validación en checkout:
  if (item.Cantidad > 10) 
    throw new Exception("Máximo 10 unidades por producto")
  
  if (pedido.Items.Sum(x => x.Cantidad) > 20)
    throw new Exception("Máximo 20 unidades por pedido")
```

#### **RN-03: Inmutabilidad de Precio**
```
Momento del congelamiento:
  - Al crear el pedido en estado "PendientePago"
  
Campos que se congelan:
  DetallePedido.PrecioUnitarioHistorico = Product.Price
  DetallePedido.NombreProducto = Product.Name
  Pedido.CostoEnvio = calculado en ese momento
  Pedido.DistanciaKm = calculada en ese momento
  
IMPORTANTE:
  - Aunque el admin cambie Product.Price después, el pedido mantiene el histórico
  - La factura PDF se genera desde DetallePedido.PrecioUnitarioHistorico
  - NO usar Product.Price para cálculos de pedidos existentes
```

### 3.3 Reglas de Catálogo (RC)

#### **RC-01: Ordenamiento del Catálogo**
```
GET /api/products:
  - Productos ordenados alfabéticamente por Name (A-Z)
  - Filtrar solo IsActive = true
  - Incluir flag "outOfStock": true si Stock = 0
  
Tiempo de respuesta requerido:
  - ≤ 4 segundos en red 4G
  - Implementar paginación (20 productos por página)
```

#### **RC-02: Promociones con Límite por Usuario**
```
Si Promocion.CompraMaximaPorUsuario = 1:
  
Al agregar al carrito, validar:
  SELECT COUNT(*) FROM Pedido P
  INNER JOIN DetallePedido DP ON P.Id = DP.PedidoId
  WHERE P.ClienteId = @userId
    AND DP.ProductoId = @productId
    AND P.Estado = 'Entregado'
  
  If count > 0:
    throw new Exception("Ya compraste este producto en una promoción anterior")
```

### 3.4 Reglas de Pago (RP)

#### **RP-01: Creación del Pedido**
```
Al confirmar checkout:
  1. Validar horario operativo (8AM-7PM)
  2. Validar stock disponible (real - reservado)
  3. Crear Pedido con Estado = "PendientePago"
  4. Calcular DistanciaKm (Haversine)
  5. Calcular CostoEnvio
  6. Calcular TotalFinal
  7. Crear registros en DetallePedido (congelar precios)
  8. Generar TransactionId (UUID)
  9. Retornar URL de pago de Wompi
```

#### **RP-02: Webhook de Wompi**
```
POST /api/webhooks/wompi:
  1. Validar firma del webhook (EventsSecret)
  2. Extraer TransactionId
  3. Buscar Pedido por TransactionId
  
  If pago exitoso:
    4. Cambiar Estado a "Pagado"
    5. Descontar stock real: Product.Stock -= DetallePedido.Cantidad
    6. Liberar stock reservado
    7. Generar factura PDF (PAT-YYYY-XXXXX)
    8. Enviar email con factura
    9. Crear registro en HistorialEstadoPedido
  
  If pago rechazado:
    4. Cambiar Estado a "PagoRechazado"
    5. Liberar stock reservado (NO tocar stock real)
    6. Notificar al cliente
```

### 3.5 Regla de Horario Operativo (R2)

#### **R2: Validación de Horario 8AM-7PM**
```
Al intentar checkout (POST /api/orders/checkout):
  
  var now = DateTime.Now.TimeOfDay;
  var inicio = new TimeSpan(8, 0, 0);  // 8:00 AM
  var fin = new TimeSpan(19, 0, 0);    // 7:00 PM
  
  if (now < inicio || now >= fin)
    return 403 Forbidden {
      "message": "El horario de compras es de 8:00 AM a 7:00 PM",
      "currentTime": now.ToString("HH:mm"),
      "allowedStart": "08:00",
      "allowedEnd": "19:00"
    }
  
IMPORTANTE:
  - Pedidos creados ANTES del cierre siguen su flujo normal
  - Esta validación NO aplica a admin/domiciliario
  - Solo bloquea creación de NUEVOS pedidos de clientes
```

### 3.6 Reglas de Transición de Estados (TR)

#### **TR-06: Estados Válidos y Transiciones**
```
Estados del sistema (11 estados):
  1. PendientePago
  2. Pagado
  3. PagoRechazado
  4. EnPreparacion
  5. ListoParaEntrega
  6. EnCamino
  7. Entregado
  8. NoEntregado
  9. ReporteGenerado
  10. Cerrado
  11. Cancelado (excepcional)

Transiciones PERMITIDAS:
  PendientePago → Pagado (webhook Wompi)
  PendientePago → PagoRechazado (webhook Wompi)
  Pagado → EnPreparacion (Admin)
  EnPreparacion → ListoParaEntrega (Admin)
  ListoParaEntrega → EnCamino (Domiciliario)
  EnCamino → Entregado (Domiciliario)
  EnCamino → NoEntregado (Domiciliario)
  NoEntregado → ReporteGenerado (Admin registra reporte)
  Entregado → Cerrado (Sistema, después de 3 días)
  ReporteGenerado → Cerrado (Admin resuelve reporte)

Transiciones PROHIBIDAS:
  - Cualquier salto de estado (ej: Pagado → EnCamino)
  - Retrocesos (ej: EnCamino → EnPreparacion)
  - Cerrado → cualquier otro estado (es final)
```

### 3.7 Reglas de Historial (RH)

#### **RH-01: Trazabilidad Obligatoria**
```
Cada cambio de estado DEBE crear registro en HistorialEstadoPedido:
  
  new HistorialEstadoPedido {
    PedidoId = pedido.Id,
    EstadoAnterior = pedido.EstadoActual,
    EstadoNuevo = nuevoEstado,
    UsuarioId = currentUser.Id,
    Rol = currentUser.Rol,
    FechaCambio = DateTime.Now,
    Comentario = "Razón del cambio (opcional)"
  }
  
NUNCA cambiar estado sin registrar en historial.
```

### 3.8 Reglas de Logística Inversa (RI)

#### **RI: Gestión de Pedidos No Entregados**
```
Trigger: Domiciliario marca pedido como "NoEntregado"
  
  1. Cambiar Estado a "NoEntregado"
  2. Crear registro en tabla ReportePedido:
     {
       PedidoId,
       FechaReporte = DateTime.Now,
       FechaLimiteReclamacion = DateTime.Now.AddDays(3),
       Estado = "Pendiente",
       TipoResolucion = null
     }
  
  3. Notificar al cliente (email + SMS opcional)
  4. Notificar al admin (panel de reportes)

Cliente tiene 3 días para reclamar presencialmente.

Admin gestiona en caja física:
  
  Opción A - Devolución de Pago:
    1. Entregar dinero en efectivo
    2. Actualizar ReportePedido.TipoResolucion = "DevolucionPago"
    3. Actualizar ReportePedido.FechaResolucion = DateTime.Now
    4. Cambiar Pedido.Estado = "Cerrado"
    5. Devolver stock: Product.Stock += DetallePedido.Cantidad
  
  Opción B - Devolución de Compra (Reprogramar):
    1. Validar stock disponible
    2. Si stock OK:
       - Actualizar ReportePedido.TipoResolucion = "DevolucionCompra"
       - Cambiar Pedido.Estado = "EnPreparacion"
       - Asignar nuevo domiciliario
    3. Si NO hay stock:
       - Forzar Opción A (Devolución de Pago)
```

### 3.9 Reglas de Domiciliarios (RD)

#### **RD-01: Asignación de Domiciliario**
```
Condiciones para asignar:
  - Pedido DEBE estar en estado "ListoParaEntrega"
  - Domiciliario DEBE tener IsActive = true
  - Domiciliario DEBE tener Rol = "Domiciliario"
  
Al asignar:
  1. Pedido.DomiciliarioId = domiciliario.Id
  2. Pedido.FechaAsignacion = DateTime.Now
  3. Crear registro en HistorialEstadoPedido
```

#### **RD-02: Cálculo de Remuneración**
```
Por pedido:
  GananciaDomiciliario = Pedido.DistanciaKm × TarifaPorKm
  
Billetera mensual (acumulado):
  SELECT SUM(GananciaDomiciliario) 
  FROM Pedido
  WHERE DomiciliarioId = @id
    AND Estado = 'Entregado'
    AND MONTH(FechaEntrega) = @mes
    AND YEAR(FechaEntrega) = @año
    
IMPORTANTE:
  - Solo cuenta pedidos "Entregados"
  - "NoEntregado" NO genera ganancia
  - La billetera es de solo lectura para domiciliario
```

### 3.10 Reglas de Reseñas (RR)

#### **RR-01: Validación para Crear Reseña**
```
Condiciones obligatorias:
  
  1. El usuario debe haber comprado el producto:
     SELECT COUNT(*) FROM Pedido P
     INNER JOIN DetallePedido DP ON P.Id = DP.PedidoId
     WHERE P.ClienteId = @userId
       AND DP.ProductoId = @productId
       AND P.Estado = 'Entregado'
     
     If count = 0: return 403 Forbidden
  
  2. El pedido debe estar en estado "Entregado"
  3. Una reseña por producto por pedido (validar duplicados)
  
  4. Rating debe ser entre 1 y 5
  5. Comentario máximo 500 caracteres
```

#### **RR-02: Moderación de Reseñas**
```
Al crear reseña:
  - IsApproved = false (por defecto)
  - Admin debe aprobar desde panel
  
GET /api/products/{id}/reviews:
  - Solo retornar reseñas con IsApproved = true
  
Admin puede:
  - Aprobar: IsApproved = true
  - Rechazar: eliminar registro
```

### 3.11 Reglas de Seguridad (RS)

#### **RS-01: Privilegios por Rol**
```
Cliente:
  - NO puede cambiar estados de pedido
  - Solo ve SUS pedidos
  - Solo puede crear reseñas de productos que compró
  
Domiciliario:
  - Solo puede cambiar estados de pedidos ASIGNADOS a él
  - Solo ve pedidos asignados a él
  - NO puede ver pedidos de otros domiciliarios
  
Administrador:
  - Acceso total
  - Puede cambiar cualquier estado
  - Ve todos los pedidos
```

#### **RS-02: Validación de Email y Contraseña**
```
Email:
  - Validación con regex: RFC 5322
  - Único en el sistema (constraint UNIQUE)
  
Contraseña:
  - Encriptación OBLIGATORIA con BCrypt
  - Mínimo 8 caracteres
  - Debe incluir: mayúsculas, minúsculas, números
  - NUNCA almacenar en texto plano
```

#### **RS-03: Intentos de Pago**
```
Máximo 3 intentos de pago fallidos:
  - Al tercer rechazo de Wompi, bloquear sesión de pago
  - Cliente debe volver a crear el pedido
  - Liberar stock reservado
```

### 2.1 Flujo Operativo Principal

```
Cliente ve catálogo → Agrega al carrito (reserva 5 min) → Checkout
    ↓
Sistema calcula distancia (Haversine) + costo envío
    ↓
Redirección a Wompi (pago)
    ↓
Webhook confirma pago → Descuenta stock → Genera factura PDF
    ↓
Admin prepara pedido → Asigna domiciliario
    ↓
Domiciliario entrega → Marca como "Entregado"
    ↓
Sistema actualiza billetera domiciliario
    ↓
Cliente puede dejar reseña
```

### 2.2 Usuarios del Sistema

#### 👤 **Cliente (Usuario Final)**

**Registro y Perfil:**
- ✅ Registro con validación de email único
- ✅ **Una sola dirección permitida** (no múltiples)
- ⚠️ **DEBE estar en Comuna 11 o 12** (validación geográfica)
- ✅ Almacena coordenadas (latitud/longitud) para cálculo de envío
- ✅ CRUD de perfil (nombre, teléfono, contraseña)

**Compras:**
- ✅ Ve catálogo activo
- ✅ Busca y filtra productos
- ✅ Agrega al carrito (reserva temporal 5 min)
- ✅ **Límites:** 10 unidades/producto, 20 unidades/pedido total
- ✅ Paga vía Wompi (tarjeta, Nequi, PSE)
- ❌ **NO hay pago contra entrega** (productos delicados)

**Post-Compra:**
- ✅ Recibe factura PDF automática (formato PAT-YYYY-XXXXX)
- ✅ Rastrea estado del pedido en tiempo real
- ✅ Ve historial completo de pedidos
- ✅ **CRUD de reseñas** (solo si pedido está "Entregado")

**Reportes:**
- ✅ Si pedido es "NoEntregado", tiene **3 días** para reclamar presencialmente
- ✅ Opciones: Devolución de pago o reprogramación de entrega

#### 🛠️ **Administrador (Operativo/Encargado)**

**Gestión de Catálogo:**
- ✅ CRUD de productos (crear, editar, activar/inactivar)
- ✅ CRUD de categorías
- ✅ Gestión de promociones con reglas específicas
- ✅ Control de stock en tiempo real

**Gestión de Personal:**
- ✅ CRUD de usuarios (bloqueo/activación)
- ✅ CRUD de domiciliarios
- ✅ CRUD de otros administradores

**Logística:**
- ✅ Ve todos los pedidos por estado
- ✅ Cambia estados: "PendientePago" → "EnPreparación" → "ListoParaEntrega"
- ✅ **Asigna domiciliarios manualmente**
- ✅ Gestiona pedidos "NoEntregado" (Regla RI)

**Resolución de Conflictos (Regla RI):**
- ✅ Panel de reportes de entregas fallidas
- ✅ Gestión presencial en caja:
  - **Devolución de Pago:** Entrega dinero en efectivo
  - **Devolución de Compra:** Valida stock y reprograma entrega

**Análisis:**
- ✅ Dashboard con métricas clave
- ✅ Gráficos de ventas semanales
- ✅ Productos más vendidos
- ✅ Transacciones de Wompi

#### 🚴 **Domiciliario (Logística)**

**Vista de Trabajo:**
- ✅ Lista de pedidos asignados a él
- ✅ Dirección del cliente + mapa
- ✅ Hoja de ruta optimizada

**Acciones:**
- ✅ Cambia estado a "EnCamino" al recoger pedido
- ✅ Marca como "Entregado" al completar
- ✅ Marca como "NoEntregado" si cliente no aparece
- ❌ **NO puede cambiar estados de pedidos no asignados**

**Billetera Virtual:**
- ✅ Ve acumulado mensual de ganancias
- ✅ Cálculo: `DistanciaKm × TarifaPorKm`
- ✅ Solo cuenta pedidos en estado "Entregado"
- ✅ Historial mensual detallado

### 2.3 Cálculo de Envío (Haversine)

**Fórmula:**
```
a = sin²(Δlat/2) + cos(lat1) × cos(lat2) × sin²(Δlon/2)
c = 2 × atan2(√a, √(1−a))
distancia = R × c

Donde:
- R = 6371 km (radio de la Tierra)
- Δlat = lat2 - lat1
- Δlon = lon2 - lon1
```

**Implementación:**
- ✅ Coordenadas pastelería (X) vs coordenadas cliente (Y)
- ✅ Cálculo directo, gratuito y rápido
- ✅ Se calcula ANTES del pago
- ✅ Resultado se congela en el pedido (inmutabilidad)

**Tarifas:**
```
CostoEnvio = DistanciaKm × TarifaBasePorKm
GananciaDomiciliario = DistanciaKm × TarifaPorKm
```

### 2.4 Gestión de Inventario

#### **Stock Temporal (Reserva de 5 minutos)**
```
Al agregar al carrito:
  StockReservado += cantidad
  Timestamp = ahora
  
Después de 5 minutos (si no pagó):
  StockReservado -= cantidad
  Producto vuelve a estar disponible
```

#### **Stock Real (Deducción definitiva)**
```
Al confirmar pago (webhook Wompi):
  StockReal -= cantidad
  StockReservado -= cantidad
```

#### **Liberación de Stock**
```
Si pago es rechazado:
  StockReservado -= cantidad
  (Stock real nunca se tocó)
```

### 2.5 Sistema de Promociones

**Reglas especiales:**
- ✅ Promoción aplica a nivel de producto individual
- ✅ Si `CompraMaximaPorUsuario = 1`:
  - Backend valida si usuario ya compró ese producto (estado "Entregado")
  - Bloquea agregar al carrito si ya lo compró
- ✅ Promoción puede tener fecha de inicio/fin
- ✅ Promoción puede combinarse con límites de stock

### 2.6 Facturación Automática

**Generación:**
```
Trigger: Webhook Wompi confirma pago exitoso
Formato: PAT-YYYY-XXXXX (ej: PAT-2026-00001)
Contenido PDF inmutable:
  - Datos del cliente (nombre, dirección, teléfono)
  - Detalle de productos (nombre, cantidad, precio histórico)
  - Subtotal + Costo de envío = Total
  - TransactionId de Wompi
  - Fecha y hora de generación
```

**Envío:**
- ✅ PDF enviado automáticamente al email del cliente
- ✅ Plazo máximo: 5 minutos después del pago
- ✅ Factura almacenada en servidor
- ✅ Cliente puede descargar desde su historial

---

---

## 4. Requisitos Funcionales y No Funcionales

### 4.1 Requisitos Funcionales (F)

Define las acciones concretas que la API debe ejecutar.

#### **F1. Gestión de Catálogo**
```
Endpoint: GET /api/products
Comportamiento:
  - Mostrar productos activos (IsActive = true)
  - Ordenados alfabéticamente por Name
  - Excluir productos inactivos
  - Enviar flag "outOfStock": true cuando Stock = 0
  
Performance:
  - Tiempo de carga ≤ 4 segundos en red 4G
  - Implementar paginación (20 items/página)
  - Caché de 2 minutos en frontend
```

#### **F2. Búsqueda y Filtrado**
```
Endpoint: GET /api/products/search
Parámetros:
  - query: string (insensible a mayúsculas y acentos)
  - categoryId: Guid (opcional)
  - minPrice: decimal (opcional)
  - maxPrice: decimal (opcional)
  - onlyAvailable: bool (opcional, default: false)
  
Comportamiento:
  - Búsqueda en Name y Description
  - Normalizar acentos (é → e, á → a)
  - Case-insensitive
  - Combinación de filtros con AND
  
Performance:
  - Respuesta ≤ 3 segundos
```

#### **F3. Gestión de Carrito**
```
Endpoints:
  POST /api/cart/add
  PUT /api/cart/update
  DELETE /api/cart/remove/{productId}
  
Validaciones:
  - Cantidad solicitada ≤ (Stock real - Stock reservado)
  - Aplicar reserva temporal de 5 minutos
  - Validar límites (10/producto, 20/total)
  
Job background:
  - Ejecutar cada 1 minuto
  - Liberar reservas expiradas (> 5 min)
```

#### **F4. Seguridad y Autenticación**
```
Endpoints:
  POST /api/auth/register
  POST /api/auth/login
  POST /api/auth/refresh-token
  POST /api/auth/forgot-password
  
Validaciones en registro:
  - Email: formato válido + único
  - Contraseña: BCrypt (obligatorio)
  - Comuna: validar que BarrioId esté en comuna 11 o 12
  
JWT:
  - Expiración: 60 minutos
  - Refresh token: 7 días
  - Incluir claims: userId, email, role
```

#### **F5. Pasarela de Pagos (Wompi Sandbox)**
```
Flujo:
  1. POST /api/orders/checkout
     - Retorna URL de pago de Wompi
     - Crea pedido en "PendientePago"
  
  2. POST /api/webhooks/wompi (callback)
     - Valida firma del evento
     - Actualiza estado según resultado
  
Límites:
  - Máximo 3 intentos fallidos por sesión
  - Al tercer fallo: bloquear y liberar stock
  
TransactionId:
  - Formato UUID
  - Único por pedido
  - Almacenado en Pedido.PaymentTransactionId
```

#### **F6. Facturación y Notificaciones**
```
Trigger: Webhook Wompi confirma pago exitoso
  
1. Generar factura PDF:
   - Formato: PAT-YYYY-XXXXX
   - Contenido inmutable (precios históricos)
   - Almacenar en servidor (/facturas/{año}/{mes}/{facturaId}.pdf)
  
2. Enviar email:
   - Destinatario: cliente.email
   - Asunto: "Factura de tu pedido PAT-YYYY-XXXXX"
   - Adjunto: factura.pdf
   - Plazo: ≤ 5 minutos después del pago
  
3. Registrar acción:
   - Tabla Notificaciones
   - Tipo: "FacturaEnviada"
   - Estado: "Enviado" / "Fallido"
```

### 4.2 Requisitos No Funcionales (NF)

Definen restricciones tecnológicas, de seguridad y rendimiento.

#### **NF1. Rendimiento**
```
Endpoints críticos (catálogo, carrito, checkout):
  - Optimizados para Google Lighthouse ≥ 80
  - Usar índices en base de datos
  - Implementar caché (Redis opcional)
  - Compresión Gzip en respuestas
  - Paginación obligatoria en listados
```

#### **NF2. Disponibilidad Operativa**
```
Horario: 8:00 AM – 7:00 PM
  
Validación en checkout:
  - Rechazar POST /api/orders/checkout fuera de horario
  - Código de error: 403 Forbidden
  - Mensaje claro para frontend
  
Excepciones:
  - Endpoints de Admin y Domiciliario: sin restricción
  - Consulta de catálogo: sin restricción
```

#### **NF3. Seguridad de Datos**
```
1. HTTPS obligatorio:
   - Redirección automática HTTP → HTTPS
   - Certificado SSL válido
  
2. Prevención de ataques:
   - XSS: Escapar HTML en inputs
   - CSRF: Token de validación en formularios
   - SQL Injection: Usar parámetros en queries (NO concatenación)
  
3. Cumplimiento PCI-DSS:
   - NUNCA almacenar datos de tarjetas en BD
   - Wompi maneja datos sensibles
   - Solo guardar TransactionId
```

#### **NF4. Accesibilidad e Interfaz**
```
Mensajes de error claros:
  - Código HTTP apropiado (400, 401, 403, 404, 500)
  - Mensaje legible para screen-readers
  - Estructura JSON estandarizada:
    {
      "success": false,
      "message": "Descripción clara del error",
      "errors": { "field": ["detalle"] },
      "statusCode": 400
    }
```

#### **NF5. Manejo Seguro de Excepciones**
```
NUNCA retornar al cliente:
  - Stack traces de .NET
  - Errores de SQL Server
  - Rutas de archivos del servidor
  - Información de debugging
  
Logging interno:
  - Registrar errores en archivo/base de datos
  - Incluir: timestamp, userId, endpoint, stack trace
  - NO exponer logs públicamente
  
Respuesta al cliente:
  - Mensaje genérico: "Ha ocurrido un error interno"
  - Código 500 Internal Server Error
  - ID de error para trazabilidad
```

#### **NF6. Integridad Transaccional**
```
Operaciones que DEBEN ejecutarse en transacciones atómicas:
  
1. Creación de pedido:
   - INSERT Pedido
   - INSERT DetallePedido (múltiples)
   - UPDATE Stock (reserva temporal)
   - Todo o nada (rollback si falla cualquier paso)
  
2. Confirmación de pago:
   - UPDATE Pedido.Estado
   - UPDATE Product.Stock (deducción real)
   - INSERT HistorialEstadoPedido
   - INSERT Notificacion
  
3. Resolución de reportes:
   - UPDATE ReportePedido
   - UPDATE Product.Stock (devolución)
   - UPDATE Pedido.Estado
  
Implementación:
  using var transaction = await _context.Database.BeginTransactionAsync();
  try {
    // operaciones
    await transaction.CommitAsync();
  } catch {
    await transaction.RollbackAsync();
    throw;
  }
```

---

## 5. Arquitectura del Sistema

## 5. Arquitectura del Sistema

### 5.1 Patrón Arquitectónico: Clean Architecture

```
┌─────────────────────────────────────────┐
│         Pastisserie.API                 │  ← Controllers, Middleware, Webhooks
│         (Presentation Layer)            │
└─────────────────┬───────────────────────┘
                  │
┌─────────────────▼───────────────────────┐
│      Pastisserie.Application            │  ← Use Cases, DTOs, Services
│      (Application Layer)                │     Commands/Queries (CQRS ligero)
└─────────────────┬───────────────────────┘
                  │
┌─────────────────▼───────────────────────┐
│        Pastisserie.Domain               │  ← Entities, ValueObjects, Enums
│        (Domain Layer - Core)            │     Interfaces, Business Rules
└─────────────────┬───────────────────────┘
                  │
┌─────────────────▼───────────────────────┐
│     Pastisserie.Infrastructure          │  ← EF Core, Repositories
│     (Infrastructure Layer)              │     Wompi, Email, Haversine
└─────────────────────────────────────────┘
```

### 5.2 Capas y Responsabilidades

#### **Domain Layer** (Pastisserie.Domain)
```
Responsabilidades:
  - Definir entidades del negocio
  - Validaciones de dominio
  - Lógica de negocio pura (reglas RG, RN, etc.)
  - Interfaces de repositorios
  - Excepciones de negocio
  
Principio: NO DEPENDE de ninguna otra capa
```

#### **Application Layer** (Pastisserie.Application)
```
Responsabilidades:
  - Casos de uso (Commands & Queries)
  - DTOs (Data Transfer Objects)
  - Validadores (FluentValidation)
  - Mappers (AutoMapper)
  - Interfaces de servicios externos
  - Orquestación de lógica de negocio
  
Dependencias: SOLO Domain
```

#### **Infrastructure Layer** (Pastisserie.Infrastructure)
```
Responsabilidades:
  - DbContext de Entity Framework
  - Implementación de repositorios
  - Entity Configurations (Fluent API)
  - Servicios externos:
    * WompiPaymentService
    * EmailService
    * HaversineDistanceCalculator
    * PdfGeneratorService
  - Migraciones de base de datos
  
Dependencias: Domain + Application
```

#### **API Layer** (Pastisserie.API)
```
Responsabilidades:
  - Controllers (REST endpoints)
  - Middleware (autenticación, excepciones)
  - Filters (autorización por roles)
  - Configuración de DI (Dependency Injection)
  - Swagger/OpenAPI
  - Configuración de CORS
  - Webhooks (Wompi callback)
  
Dependencias: Application + Infrastructure
```

### 5.3 Patrones Utilizados

| Patrón | Uso | Justificación |
|--------|-----|---------------|
| **Repository** | Abstracción de acceso a datos | Desacopla lógica de negocio de EF Core |
| **Unit of Work** | Gestión de transacciones | Garantiza atomicidad en operaciones complejas |
| **CQRS Ligero** | Commands vs Queries | Separa escrituras de lecturas complejas |
| **DTO Pattern** | Transferencia de datos | Evita exponer entidades directamente |
| **Specification** | Consultas reutilizables | Queries complejas encapsuladas |
| **Factory** | Creación de entidades | Construcción de objetos complejos |
| **Strategy** | Cálculo de envío | Diferentes métodos de cálculo de distancia |
| **Observer** | Notificaciones | Eventos de cambio de estado |

### 5.4 Estructura de Servicios Clave

#### **WompiPaymentService**
```csharp
public interface IPaymentService
{
    Task<string> CreatePaymentUrl(Order order);
    Task<bool> ValidateWebhookSignature(string signature, string payload);
    Task<PaymentResult> ProcessWebhook(WompiWebhookDto webhook);
}
```

#### **HaversineDistanceCalculator**
```csharp
public interface IDistanceCalculator
{
    double CalculateDistanceKm(double lat1, double lon1, double lat2, double lon2);
}
```

#### **PdfGeneratorService**
```csharp
public interface IPdfService
{
    Task<byte[]> GenerateInvoicePdf(Order order);
    Task<string> SaveInvoicePdf(byte[] pdf, string invoiceNumber);
}
```

---

## 6. Modelo de Dominio Completo

### 6.1 Entidades Principales (14 entidades)

#### **User** (Usuario del sistema)
```csharp
public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; }              // UNIQUE
    public string PasswordHash { get; set; }       // BCrypt
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PhoneNumber { get; set; }
    public UserRole Role { get; set; }             // Cliente, Admin, Domiciliario
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navegación
    public Address Address { get; set; }           // 1:1 (una sola dirección)
    public ICollection<Order> Orders { get; set; } // 1:N
    public ICollection<Review> Reviews { get; set; }
    public ICollection<Order> DeliveryAssignments { get; set; } // Si es domiciliario
}
```

#### **Address** (Dirección única por usuario)
```csharp
public class Address
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }               // FK - UNIQUE (solo una dirección)
    public string AddressLine { get; set; }        // Calle, número, apartamento
    public Guid BarrioId { get; set; }             // FK - Validar comuna 11 o 12
    public double Latitude { get; set; }           // Para Haversine
    public double Longitude { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navegación
    public User User { get; set; }                 // N:1
    public Barrio Barrio { get; set; }             // N:1
}
```

#### **Barrio** (Barrios permitidos - Comunas 11 y 12)
```csharp
public class Barrio
{
    public Guid Id { get; set; }
    public string Name { get; set; }               // Ej: "Laureles", "Estadio", "La América"
    public int ComunaNumber { get; set; }          // 11 o 12 únicamente
    public bool IsActive { get; set; }
    
    // Navegación
    public ICollection<Address> Addresses { get; set; }
}
```

#### **Category** (Categorías de productos)
```csharp
public class Category
{
    public Guid Id { get; set; }
    public string Name { get; set; }               // UNIQUE
    public string Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Navegación
    public ICollection<Product> Products { get; set; }
}
```

#### **Product** (Producto del catálogo)
```csharp
public class Product
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }           // FK
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }             // Precio ACTUAL
    public int StockReal { get; set; }             // Stock disponible
    public int StockReservado { get; set; }        // Stock en carritos (temporal)
    public string ImageUrl { get; set; }
    public bool IsActive { get; set; }
    public int? MaxQuantityPerOrder { get; set; } // Límite opcional por producto
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navegación
    public Category Category { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; }
    public ICollection<Review> Reviews { get; set; }
    public Promotion Promotion { get; set; }       // 1:0..1
}
```

#### **Promotion** (Promociones de productos)
```csharp
public class Promotion
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }            // FK - UNIQUE (1 promoción por producto)
    public string Name { get; set; }
    public decimal DiscountPercentage { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? CompraMaximaPorUsuario { get; set; } // null = sin límite, 1 = una vez
    public bool IsActive { get; set; }
    
    // Navegación
    public Product Product { get; set; }
}
```

#### **Order** (Pedido)
```csharp
public class Order
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; }        // PAT-YYYY-XXXXX (UNIQUE)
    public Guid CustomerId { get; set; }           // FK
    public OrderStatus Status { get; set; }        // Enum (11 estados)
    public PaymentStatus PaymentStatus { get; set; }
    
    // Datos inmutables (congelados al crear pedido)
    public decimal Subtotal { get; set; }          // Suma de OrderItems
    public double DistanciaKm { get; set; }        // Calculado con Haversine
    public decimal CostoEnvio { get; set; }        // DistanciaKm × TarifaBase
    public decimal TotalFinal { get; set; }        // Subtotal + CostoEnvio
    public decimal GananciaDomiciliario { get; set; } // DistanciaKm × TarifaDomiciliario
    
    // Dirección snapshot (por si usuario cambia su dirección después)
    public string DeliveryAddressLine { get; set; }
    public string DeliveryBarrio { get; set; }
    public double DeliveryLatitude { get; set; }
    public double DeliveryLongitude { get; set; }
    
    // Pago
    public string PaymentMethod { get; set; }      // "Wompi"
    public string PaymentTransactionId { get; set; } // UUID de Wompi
    
    // Logística
    public Guid? DeliveryPersonId { get; set; }    // FK (nullable)
    public DateTime? AssignedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    
    // Auditoría
    public string CustomerNotes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navegación
    public User Customer { get; set; }
    public User DeliveryPerson { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; }
    public ICollection<OrderStateHistory> StateHistory { get; set; }
    public OrderReport Report { get; set; }        // 1:0..1
    public Invoice Invoice { get; set; }           // 1:0..1
}
```

#### **OrderItem** (Detalle del pedido)
```csharp
public class OrderItem
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }              // FK
    public Guid ProductId { get; set; }            // FK
    
    // Snapshot inmutable del producto
    public string ProductName { get; set; }        // Nombre en el momento de compra
    public decimal PrecioUnitarioHistorico { get; set; } // Precio congelado
    public int Quantity { get; set; }
    public decimal Subtotal { get; set; }          // Quantity × PrecioUnitarioHistorico
    
    public string CustomerNote { get; set; }       // Personalización simple (opcional)
    
    // Navegación
    public Order Order { get; set; }
    public Product Product { get; set; }
}
```

#### **OrderStateHistory** (Historial de cambios de estado)
```csharp
public class OrderStateHistory
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }              // FK
    public OrderStatus PreviousStatus { get; set; }
    public OrderStatus NewStatus { get; set; }
    public Guid UserId { get; set; }               // Quién hizo el cambio
    public UserRole UserRole { get; set; }         // Rol del usuario
    public string Comment { get; set; }            // Opcional
    public DateTime ChangedAt { get; set; }
    
    // Navegación
    public Order Order { get; set; }
    public User User { get; set; }
}
```

#### **OrderReport** (Reportes de entregas fallidas)
```csharp
public class OrderReport
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }              // FK - UNIQUE (1 reporte por pedido)
    public DateTime ReportDate { get; set; }
    public DateTime DeadlineDate { get; set; }     // ReportDate + 3 días
    public ReportStatus Status { get; set; }       // Pendiente, Resuelto, Expirado
    public ResolutionType? ResolutionType { get; set; } // DevolucionPago, DevolucionCompra
    public DateTime? ResolvedAt { get; set; }
    public Guid? ResolvedByUserId { get; set; }    // Admin que resolvió
    public string ResolutionNotes { get; set; }
    
    // Navegación
    public Order Order { get; set; }
    public User ResolvedBy { get; set; }
}
```

#### **Invoice** (Factura PDF)
```csharp
public class Invoice
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }              // FK - UNIQUE
    public string InvoiceNumber { get; set; }      // PAT-YYYY-XXXXX (igual que OrderNumber)
    public string PdfPath { get; set; }            // Ruta del archivo PDF
    public DateTime GeneratedAt { get; set; }
    public bool EmailSent { get; set; }
    public DateTime? EmailSentAt { get; set; }
    
    // Navegación
    public Order Order { get; set; }
}
```

#### **Review** (Reseña de producto)
```csharp
public class Review
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }            // FK
    public Guid UserId { get; set; }               // FK
    public Guid OrderId { get; set; }              // FK - Validar que compró el producto
    public int Rating { get; set; }                // 1-5
    public string Comment { get; set; }            // Máximo 500 caracteres
    public bool IsApproved { get; set; }           // Moderación por admin
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navegación
    public Product Product { get; set; }
    public User User { get; set; }
    public Order Order { get; set; }
}
```

#### **CartReservation** (Reserva temporal de stock)
```csharp
public class CartReservation
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }               // FK
    public Guid ProductId { get; set; }            // FK
    public int Quantity { get; set; }
    public DateTime ReservedAt { get; set; }
    public DateTime ExpiresAt { get; set; }        // ReservedAt + 5 minutos
    
    // Navegación
    public User User { get; set; }
    public Product Product { get; set; }
}
```

#### **Notification** (Notificaciones del sistema)
```csharp
public class Notification
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }               // FK
    public NotificationType Type { get; set; }     // Email, SMS, Push
    public string Subject { get; set; }
    public string Message { get; set; }
    public bool IsSent { get; set; }
    public DateTime? SentAt { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Navegación
    public User User { get; set; }
}
```

### 6.2 Enumeraciones

#### **UserRole**
```csharp
public enum UserRole
{
    Cliente = 1,
    Administrador = 2,
    Domiciliario = 3
}
```

#### **OrderStatus** (11 estados)
```csharp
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
    Cancelado = 11            // Excepcional
}
```

#### **PaymentStatus**
```csharp
public enum PaymentStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3,
    Refunded = 4
}
```

#### **ReportStatus**
```csharp
public enum ReportStatus
{
    Pendiente = 1,
    Resuelto = 2,
    Expirado = 3
}
```

#### **ResolutionType**
```csharp
public enum ResolutionType
{
    DevolucionPago = 1,
    DevolucionCompra = 2
}
```

#### **NotificationType**
```csharp
public enum NotificationType
{
    Email = 1,
    SMS = 2,
    Push = 3
}
```

### 6.3 Value Objects

#### **Money**
```csharp
public class Money
{
    public decimal Amount { get; private set; }
    public string Currency { get; private set; }
    
    public Money(decimal amount, string currency = "COP")
    {
        if (amount < 0) throw new ArgumentException("Amount cannot be negative");
        Amount = amount;
        Currency = currency;
    }
}
```

#### **Coordinates**
```csharp
public class Coordinates
{
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    
    public Coordinates(double latitude, double longitude)
    {
        if (latitude < -90 || latitude > 90) 
            throw new ArgumentException("Invalid latitude");
        if (longitude < -180 || longitude > 180) 
            throw new ArgumentException("Invalid longitude");
            
        Latitude = latitude;
        Longitude = longitude;
    }
}
```

### 6.4 Diagrama de Relaciones

```
User (Cliente) ──┬─ 1:1 ──→ Address ── N:1 ──→ Barrio (Comuna 11 o 12)
                  │
                  ├─ 1:N ──→ Order ──┬─ 1:N ──→ OrderItem ── N:1 ──→ Product ── N:1 ──→ Category
                  │                   │                                │
                  │                   ├─ 1:N ──→ OrderStateHistory     ├─ 1:0..1 ──→ Promotion
                  │                   │                                │
                  │                   ├─ 1:0..1 ──→ OrderReport        └─ 1:N ──→ Review ── N:1 ──→ User
                  │                   │
                  │                   └─ 1:0..1 ──→ Invoice
                  │
                  ├─ 1:N ──→ Review ── N:1 ──→ Product
                  │
                  ├─ 1:N ──→ CartReservation ── N:1 ──→ Product
                  │
                  └─ 1:N ──→ Notification

User (Domiciliario) ─ 1:N ──→ Order (DeliveryPerson)
```

---

## 4. Modelo de Dominio

### 4.1 Entidades Principales

#### **User** (Usuario del sistema)
```csharp
- Id: Guid (PK)
- Email: string (unique)
- PasswordHash: string
- FirstName: string
- LastName: string
- PhoneNumber: string
- Role: UserRole (enum: Customer, Admin, Delivery)
- IsActive: bool
- CreatedAt: DateTime
- UpdatedAt: DateTime

Relaciones:
- Orders: List<Order> (1:N)
- Reviews: List<Review> (1:N)
- DeliveryAssignments: List<Order> (1:N) [solo si Role = Delivery]
```

#### **Category** (Categoría de productos)
```csharp
- Id: Guid (PK)
- Name: string (unique) [ej: "Tortas", "Postres", "Bebidas"]
- Description: string
- IsActive: bool
- CreatedAt: DateTime

Relaciones:
- Products: List<Product> (1:N)
```

#### **Product** (Producto del catálogo)
```csharp
- Id: Guid (PK)
- CategoryId: Guid (FK)
- Name: string
- Description: string
- Price: decimal (18,2)
- StockQuantity: int
- ImageUrl: string
- IsActive: bool
- MaxQuantityPerOrder: int? (nullable, límite opcional)
- CreatedAt: DateTime
- UpdatedAt: DateTime

Relaciones:
- Category: Category (N:1)
- OrderItems: List<OrderItem> (1:N)
- Reviews: List<Review> (1:N)
```

#### **Order** (Pedido)
```csharp
- Id: Guid (PK)
- CustomerId: Guid (FK → User)
- OrderNumber: string (único, ej: "ORD-20260220-0001")
- Status: OrderStatus (enum)
- TotalAmount: decimal (18,2) [calculado desde OrderItems]
- PaymentStatus: PaymentStatus (enum)
- PaymentMethod: string [ej: "Wompi", "Cash"]
- PaymentTransactionId: string? (ID de Wompi)
- DeliveryAddressId: Guid (FK → Address)
- DeliveryPersonId: Guid? (FK → User, nullable)
- AssignedAt: DateTime?
- DeliveredAt: DateTime?
- CancelledAt: DateTime?
- CancellationReason: string?
- CustomerNotes: string?
- CreatedAt: DateTime
- UpdatedAt: DateTime

Relaciones:
- Customer: User (N:1)
- OrderItems: List<OrderItem> (1:N)
- DeliveryAddress: Address (N:1)
- DeliveryPerson: User (N:1)
```

#### **OrderItem** (Item del pedido)
```csharp
- Id: Guid (PK)
- OrderId: Guid (FK)
- ProductId: Guid (FK)
- ProductName: string [snapshot del nombre en el momento]
- Quantity: int
- UnitPrice: decimal (18,2) [precio histórico congelado]
- Subtotal: decimal (18,2) [Quantity * UnitPrice]
- CustomerNote: string? [personalización simple]

Relaciones:
- Order: Order (N:1)
- Product: Product (N:1)
```

#### **Address** (Dirección de entrega)
```csharp
- Id: Guid (PK)
- UserId: Guid (FK)
- Label: string [ej: "Casa", "Oficina"]
- AddressLine1: string
- AddressLine2: string?
- City: string
- PostalCode: string?
- PhoneNumber: string
- IsDefault: bool
- CreatedAt: DateTime

Relaciones:
- User: User (N:1)
- Orders: List<Order> (1:N)
```

#### **Review** (Reseña de producto)
```csharp
- Id: Guid (PK)
- ProductId: Guid (FK)
- UserId: Guid (FK)
- OrderId: Guid (FK) [garantiza que compró el producto]
- Rating: int [1-5]
- Comment: string?
- IsApproved: bool [moderación por admin]
- CreatedAt: DateTime
- UpdatedAt: DateTime

Relaciones:
- Product: Product (N:1)
- User: User (N:1)
- Order: Order (N:1)
```

### 4.2 Value Objects

#### **Money** (Valor monetario)
```csharp
- Amount: decimal
- Currency: string (default: "COP")
```

### 4.3 Enumeraciones

#### **UserRole**
```csharp
Customer = 1
Admin = 2
Delivery = 3
```

#### **OrderStatus**
```csharp
Pending = 1           // Creado pero pago no confirmado
Confirmed = 2         // Pago confirmado
Preparing = 3         // En preparación
Assigned = 4          // Asignado a domiciliario
InTransit = 5         // En camino
Delivered = 6         // Entregado
Closed = 7            // Cerrado (después de entrega + revisión)
Cancelled = 8         // Cancelado
```

#### **PaymentStatus**
```csharp
Pending = 1
Approved = 2
Rejected = 3
Refunded = 4
```

### 4.4 Diagrama de Relaciones

```
User (Customer) ──┬─ 1:N ─→ Order ──┬─ 1:N ─→ OrderItem ─ N:1 ─→ Product ─ N:1 ─→ Category
                  │                  │
                  ├─ 1:N ─→ Address  └─ N:1 ─→ Address
                  │
                  └─ 1:N ─→ Review ─ N:1 ─→ Product

User (Delivery) ─ 1:N ─→ Order (DeliveryPerson)
```

---

---

## 7. Máquina de Estados del Pedido

### 7.1 Diagrama de Estados (11 estados)

```
┌────────────────┐
│ PendientePago  │  (Pedido creado, esperando webhook Wompi)
└───────┬────────┘
        │
        ├──────→ (Webhook: pago aprobado) ──→ ┌─────────┐
        │                                      │ Pagado  │
        │                                      └────┬────┘
        │                                           │
        │                                           ▼ (Admin inicia)
        │                                      ┌────────────────┐
        │                                      │ EnPreparacion  │
        │                                      └───────┬────────┘
        │                                              │
        │                                              ▼ (Admin completa)
        │                                      ┌───────────────────┐
        │                                      │ ListoParaEntrega  │
        │                                      └────────┬──────────┘
        │                                               │
        │                                               ▼ (Domiciliario recoge)
        │                                      ┌─────────────┐
        │                                      │  EnCamino   │
        │                                      └──────┬──────┘
        │                                             │
        │                                    ┌────────┴────────┐
        │                                    │                 │
        │                                    ▼                 ▼
        │                            ┌────────────┐   ┌──────────────┐
        │                            │ Entregado  │   │ NoEntregado  │
        │                            └─────┬──────┘   └──────┬───────┘
        │                                  │                  │
        │                                  │                  ▼ (Admin crea reporte)
        │                                  │          ┌──────────────────┐
        │                                  │          │ ReporteGenerado  │
        │                                  │          └────────┬─────────┘
        │                                  │                   │
        │                                  │                   ▼ (Admin resuelve)
        │                                  │          ┌─────────────┐
        │                                  └─────────→│   Cerrado   │←─────┐
        │                                             └─────────────┘      │
        │                                                                  │
        └──────→ (Webhook: pago rechazado) ──→ ┌────────────────┐        │
                                                │ PagoRechazado  │────────┘
                                                └────────────────┘
                                                (libera stock, cierra)
```

### 7.2 Matriz de Transiciones Permitidas

| Estado Actual | Puede cambiar a | Quién puede | Condición |
|---------------|-----------------|-------------|-----------|
| **PendientePago** | Pagado | Sistema (webhook) | Pago aprobado por Wompi |
| **PendientePago** | PagoRechazado | Sistema (webhook) | Pago rechazado por Wompi |
| **Pagado** | EnPreparacion | Administrador | Stock disponible |
| **EnPreparacion** | ListoParaEntrega | Administrador | Productos listos |
| **ListoParaEntrega** | EnCamino | Domiciliario | Pedido asignado y recogido |
| **EnCamino** | Entregado | Domiciliario | Cliente recibe pedido |
| **EnCamino** | NoEntregado | Domiciliario | Cliente no aparece |
| **NoEntregado** | ReporteGenerado | Administrador | Reporte creado |
| **Entregado** | Cerrado | Sistema (auto) | Después de 3 días |
| **ReporteGenerado** | Cerrado | Administrador | Reporte resuelto |
| **PagoRechazado** | Cerrado | Sistema (auto) | Inmediato |

### 7.3 Reglas por Estado

#### **1. PendientePago**
```
Acciones permitidas:
  ✅ Cliente: Ver detalles del pedido
  ✅ Sistema: Esperar webhook de Wompi
  ⏳ Timeout: 30 minutos (después liberar stock y cerrar)
  
Stock:
  ⚠️ Stock RESERVADO (temporal)
  ❌ Stock real AÚN NO descontado
  
Cancelación:
  ✅ Cliente puede cancelar sin penalización
  ✅ Admin puede cancelar
```

#### **2. Pagado**
```
Trigger: Webhook Wompi confirma pago exitoso
  
Acciones automáticas:
  1. Descontar stock real: Product.StockReal -= cantidad
  2. Liberar stock reservado: Product.StockReservado -= cantidad
  3. Generar factura PDF
  4. Enviar email con factura
  5. Registrar en HistorialEstadoPedido
  
Acciones permitidas:
  ✅ Admin: Cambiar a "EnPreparacion"
  ⚠️ Admin: Cancelar (solo con devolución de pago)
  ❌ Cliente: NO puede cancelar
```

#### **3. PagoRechazado**
```
Trigger: Webhook Wompi rechaza pago
  
Acciones automáticas:
  1. Liberar stock reservado
  2. NO tocar stock real
  3. Marcar como "Cerrado" automáticamente
  4. Notificar al cliente
  
Reintentos:
  ✅ Cliente puede crear nuevo pedido
  ⚠️ Máximo 3 intentos fallidos → bloquear por 1 hora
```

#### **4. EnPreparacion**
```
Acciones permitidas:
  ✅ Admin: Cambiar a "ListoParaEntrega"
  ⚠️ Admin: Cancelar (excepcional, requiere devolución)
  
Notificaciones:
  ✅ Enviar email al cliente: "Tu pedido está en preparación"
```

#### **5. ListoParaEntrega**
```
Acciones permitidas:
  ✅ Admin: Asignar domiciliario
  ✅ Admin: Reasignar si domiciliario no disponible
  
Al asignar:
  1. Order.DeliveryPersonId = domiciliario.Id
  2. Order.AssignedAt = DateTime.Now
  3. Notificar a domiciliario
```

#### **6. EnCamino**
```
Acciones permitidas:
  ✅ Domiciliario: Cambiar a "Entregado"
  ✅ Domiciliario: Cambiar a "NoEntregado"
  ❌ Admin: Solo puede reasignar (vuelve a "ListoParaEntrega")
  
Notificaciones:
  ✅ Enviar email al cliente: "Tu pedido está en camino"
```

#### **7. Entregado**
```
Trigger: Domiciliario confirma entrega
  
Acciones automáticas:
  1. Order.DeliveredAt = DateTime.Now
  2. Actualizar billetera domiciliario:
     BilleteraDomiciliario += Order.GananciaDomiciliario
  3. Registrar en HistorialEstadoPedido
  4. Notificar al cliente
  
Auto-cierre:
  ⏳ Sistema cambia a "Cerrado" después de 3 días
  
Acciones permitidas:
  ✅ Cliente: Crear reseña de productos
```

#### **8. NoEntregado**
```
Trigger: Domiciliario marca como no entregado
  
Acciones automáticas:
  1. Crear registro en OrderReport:
     - ReportDate = DateTime.Now
     - DeadlineDate = DateTime.Now.AddDays(3)
     - Status = "Pendiente"
  2. Cambiar a estado "ReporteGenerado"
  3. Notificar al cliente (email + SMS opcional)
  4. Notificar al admin (panel de reportes)
  
Cliente tiene 3 días para reclamar presencialmente.
```

#### **9. ReporteGenerado**
```
Acciones del Admin en caja física:
  
  Opción A - Devolución de Pago:
    1. Entregar dinero en efectivo
    2. ReportePedido.ResolutionType = "DevolucionPago"
    3. ReportePedido.ResolvedAt = DateTime.Now
    4. Devolver stock: Product.StockReal += cantidad
    5. Cambiar Order.Status = "Cerrado"
  
  Opción B - Devolución de Compra:
    1. Validar stock disponible
    2. Si stock OK:
       - ReportePedido.ResolutionType = "DevolucionCompra"
       - Cambiar Order.Status = "EnPreparacion"
       - Asignar nuevo domiciliario
    3. Si NO hay stock:
       - Forzar Opción A
  
Expiración:
  ⏳ Si pasan 3 días sin resolución:
    - ReportePedido.Status = "Expirado"
    - Order.Status = "Cerrado"
    - Devolver stock automáticamente
```

#### **10. Cerrado**
```
Estado FINAL. NO reversible.
  
Casos de cierre:
  - Entrega exitosa (después de 3 días)
  - Pago rechazado (inmediato)
  - Reporte resuelto por admin
  - Reporte expirado (3 días sin reclamo)
  
Datos inmutables:
  ✅ Factura PDF
  ✅ Precios históricos
  ✅ Datos de cliente
  ✅ Historial completo
```

#### **11. Cancelado** (Estado excepcional)
```
Solo en casos MUY excepcionales:
  - Error crítico del sistema
  - Fraude detectado
  - Solicitud legal
  
Requiere:
  ✅ Aprobación de nivel superior
  ✅ Devolución automática de pago
  ✅ Registro en auditoría
```

### 7.4 Validaciones de Transición (Código)

```csharp
public class OrderStateValidator
{
    public static bool CanTransition(OrderStatus currentStatus, OrderStatus newStatus, UserRole userRole)
    {
        return (currentStatus, newStatus, userRole) switch
        {
            // Transiciones del sistema (webhook)
            (OrderStatus.PendientePago, OrderStatus.Pagado, _) => true,
            (OrderStatus.PendientePago, OrderStatus.PagoRechazado, _) => true,
            
            // Transiciones del Admin
            (OrderStatus.Pagado, OrderStatus.EnPreparacion, UserRole.Administrador) => true,
            (OrderStatus.EnPreparacion, OrderStatus.ListoParaEntrega, UserRole.Administrador) => true,
            (OrderStatus.NoEntregado, OrderStatus.ReporteGenerado, UserRole.Administrador) => true,
            (OrderStatus.ReporteGenerado, OrderStatus.Cerrado, UserRole.Administrador) => true,
            
            // Transiciones del Domiciliario
            (OrderStatus.ListoParaEntrega, OrderStatus.EnCamino, UserRole.Domiciliario) => true,
            (OrderStatus.EnCamino, OrderStatus.Entregado, UserRole.Domiciliario) => true,
            (OrderStatus.EnCamino, OrderStatus.NoEntregado, UserRole.Domiciliario) => true,
            
            // Auto-cierre del sistema
            (OrderStatus.Entregado, OrderStatus.Cerrado, _) => true,
            (OrderStatus.PagoRechazado, OrderStatus.Cerrado, _) => true,
            
            _ => false
        };
    }
}
```

---

## 8. Casos de Uso por Actor

---

## 6. Funcionalidades del MVP

### 6.1 Módulos Obligatorios (MVP 1.0)

#### ✅ **1. Autenticación y Autorización**
- Registro de usuarios (Customer)
- Login con JWT
- Roles: Customer, Admin, Delivery
- Refresh tokens
- Reset de contraseña (vía email)

#### ✅ **2. Catálogo de Productos**
- CRUD de categorías (Admin)
- CRUD de productos (Admin)
- Listado público con filtros (categoría, precio, disponibilidad)
- Búsqueda por nombre
- Paginación

#### ✅ **3. Carrito de Compras**
- Agregar/quitar productos
- Actualizar cantidades
- Validación de stock en tiempo real
- Cálculo de total
- Persistencia temporal (opcional: localStorage o DB)

#### ✅ **4. Checkout y Pago**
- Selección de dirección de entrega
- Integración con Wompi (modo sandbox)
- Webhook para confirmación de pago
- Validación final de stock
- Creación de pedido

#### ✅ **5. Gestión de Pedidos**
- Cliente: Ver historial de pedidos
- Cliente: Ver detalle de pedido
- Cliente: Rastreo de estado
- Admin: Lista de pedidos por estado
- Admin: Actualizar estado
- Admin: Asignar domiciliario

#### ✅ **6. Asignación de Domiciliarios**
- Admin asigna manualmente
- Domiciliario ve pedidos asignados
- Domiciliario actualiza estado (InTransit, Delivered)

#### ✅ **7. Gestión de Direcciones**
- CRUD de direcciones (Customer)
- Marcar dirección por defecto

#### ✅ **8. Sistema de Reseñas**
- Cliente deja reseña (solo si compró el producto)
- Rating 1-5 + comentario
- Moderación por Admin (aprobar/rechazar)
- Listado de reseñas aprobadas por producto

### 6.2 Funcionalidades NO incluidas en MVP

❌ **Fase 2:**
- Personalización avanzada de productos
- Sistema de descuentos/cupones
- Notificaciones push
- Chat en vivo
- Reportes avanzados
- Integración con WhatsApp
- Asignación automática de domiciliarios
- Sistema de puntos/fidelización
- Multi-tenant (sucursales)

---

## 7. Estructura del Proyecto

### 7.1 Estructura de Carpetas

```
PastisserieAPI/
│
│   ├── Pastisserie.Domain/               # Capa de Dominio
│   │   ├── Entities/
│   │   │   ├── User.cs
│   │   │   ├── Product.cs
│   │   │   ├── Category.cs
│   │   │   ├── Order.cs
│   │   │   ├── OrderItem.cs
│   │   │   ├── Address.cs
│   │   │   └── Review.cs
│   │   ├── Enums/
│   │   │   ├── UserRole.cs
│   │   │   ├── OrderStatus.cs
│   │   │   └── PaymentStatus.cs
│   │   ├── ValueObjects/
│   │   │   └── Money.cs
│   │   ├── Interfaces/
│   │   │   ├── IRepository.cs
│   │   │   ├── IUnitOfWork.cs
│   │   │   └── IProductRepository.cs
│   │   └── Exceptions/
│   │       ├── DomainException.cs
│   │       └── InsufficientStockException.cs
│   │
│   ├── Pastisserie.Application/          # Capa de Aplicación
│   │   ├── DTOs/
│   │   │   ├── Auth/
│   │   │   ├── Products/
│   │   │   ├── Orders/
│   │   │   └── Reviews/
│   │   ├── Commands/
│   │   │   ├── Orders/
│   │   │   │   ├── CreateOrderCommand.cs
│   │   │   │   └── CreateOrderCommandHandler.cs
│   │   │   └── Products/
│   │   ├── Queries/
│   │   │   ├── Products/
│   │   │   │   ├── GetProductsQuery.cs
│   │   │   │   └── GetProductsQueryHandler.cs
│   │   │   └── Orders/
│   │   ├── Validators/
│   │   │   ├── CreateProductValidator.cs
│   │   │   └── CreateOrderValidator.cs
│   │   ├── Mappers/
│   │   │   └── MappingProfile.cs
│   │   └── Interfaces/
│   │       ├── IAuthService.cs
│   │       ├── IEmailService.cs
│   │       └── IPaymentService.cs
│   │
│   ├── Pastisserie.Infrastructure/       # Capa de Infraestructura
│   │   ├── Data/
│   │   │   ├── ApplicationDbContext.cs
│   │   │   ├── Configurations/
│   │   │   │   ├── UserConfiguration.cs
│   │   │   │   ├── ProductConfiguration.cs
│   │   │   │   └── OrderConfiguration.cs
│   │   │   └── Migrations/
│   │   ├── Repositories/
│   │   │   ├── Repository.cs              # Genérico
│   │   │   ├── UnitOfWork.cs
│   │   │   ├── ProductRepository.cs
│   │   │   └── OrderRepository.cs
│   │   └── Services/
│   │       ├── AuthService.cs
│   │       ├── EmailService.cs
│   │       └── WompiPaymentService.cs
│   │
│   └── Pastisserie.API/                  # Capa de Presentación
│       ├── Controllers/
│       │   ├── AuthController.cs
│       │   ├── ProductsController.cs
│       │   ├── CategoriesController.cs
│       │   ├── OrdersController.cs
│       │   ├── ReviewsController.cs
│       │   └── WebhooksController.cs      # Para Wompi
│       ├── Middleware/
│       │   ├── ExceptionMiddleware.cs
│       │   └── JwtMiddleware.cs
│       ├── Filters/
│       │   └── AuthorizeAttribute.cs
│       ├── Program.cs
│       └── appsettings.json
│
├── tests/                                # Tests (futura implementación)
│   ├── Pastisserie.Domain.Tests/
│   ├── Pastisserie.Application.Tests/
│   └── Pastisserie.API.Tests/
│
├── docs/                                 # Documentación
│   ├── Pastisserie.md                    # Este documento
│   ├── API.md                            # Documentación de endpoints
│   └── Database.md                       # Diagrama de base de datos
│
├── Pastisserie.sln
└── README.md
```

---

## 8. Roadmap Técnico

### Semana 1: Fundación
**Objetivo:** Proyecto funcional con arquitectura base

#### Días 1-2: Setup inicial
- ✅ Instalar .NET 8 SDK
- ✅ Crear solución y proyectos
- ✅ Configurar referencias entre capas
- ✅ Instalar paquetes NuGet base
- ✅ Configurar Git + .gitignore

#### Días 3-4: Capa de Dominio
- ✅ Crear todas las entidades
- ✅ Crear enums
- ✅ Crear interfaces de repositorios
- ✅ Crear excepciones de dominio

#### Días 5-7: Capa de Infraestructura
- ✅ Configurar DbContext
- ✅ Configurar Entity Configurations
- ✅ Implementar Repository genérico
- ✅ Implementar UnitOfWork
- ✅ Crear primera migración
- ✅ Ejecutar migración en SQL Server

### Semana 2: Funcionalidades Core
**Objetivo:** Autenticación + CRUD básico

#### Días 1-3: Autenticación
- ✅ JWT configuration
- ✅ AuthService
- ✅ AuthController (Register, Login)
- ✅ Middleware de autenticación
- ✅ Testing manual con Postman/Thunder Client

#### Días 4-7: Catálogo de Productos
- ✅ DTOs de Productos y Categorías
- ✅ Commands/Queries con MediatR
- ✅ Validators con FluentValidation
- ✅ ProductsController
- ✅ CategoriesController
- ✅ Testing de endpoints

### Semana 3: Carrito y Pedidos
**Objetivo:** Flujo completo de compra

#### Días 1-3: Carrito
- ✅ Lógica de carrito (temporal o DB)
- ✅ Validación de stock
- ✅ CartController
- ✅ Testing

#### Días 4-7: Órdenes
- ✅ CreateOrderCommand
- ✅ OrdersController
- ✅ Lógica de reserva de stock
- ✅ Estados de orden
- ✅ Testing de flujo completo

### Semana 4: Integración de Pago y Domiciliarios
**Objetivo:** MVP funcional end-to-end

#### Días 1-3: Wompi Integration
- ✅ WompiPaymentService
- ✅ Webhook controller
- ✅ Confirmación de pago
- ✅ Testing en modo sandbox

#### Días 4-5: Domiciliarios
- ✅ Asignación manual (Admin)
- ✅ Actualización de estados (Delivery)
- ✅ Testing de flujo

#### Días 6-7: Reseñas + Pulido
- ✅ ReviewsController
- ✅ Moderación (Admin)
- ✅ Testing general
- ✅ Documentación de API
- ✅ Preparación para frontend

---

## 9. Decisiones Técnicas Críticas

### 9.1 Base de Datos

#### **SQL Server Local**
- ✅ Ya instalado
- ✅ Sin necesidad de Docker inicialmente
- ✅ Connection string en appsettings.json
- ⚠️ Migrar a contenedores en fase de producción

#### **Entity Framework Core 8**
- Code-First approach
- Migrations automáticas
- Lazy loading deshabilitado (explícito con Include)

### 9.2 Autenticación

#### **JWT Bearer Tokens**
```json
{
  "Jwt": {
    "Key": "your-super-secret-key-min-32-characters",
    "Issuer": "PastisserieAPI",
    "Audience": "PastisserieClient",
    "ExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 7
  }
}
```

#### **Password Hashing**
- Usar `BCrypt.Net` o `AspNetCore.Identity` hasher
- NO almacenar contraseñas en texto plano

### 9.3 Pago con Wompi

#### **Flujo:**
1. Cliente confirma orden
2. Frontend llama a Wompi Checkout
3. Cliente paga
4. Wompi envía webhook a `/api/webhooks/wompi`
5. Backend valida firma
6. Backend actualiza orden a `Confirmed`
7. Backend libera stock reservado

#### **Configuración:**
```json
{
  "Wompi": {
    "PublicKey": "pub_test_xxxxx",
    "PrivateKey": "prv_test_xxxxx",
    "EventsSecret": "test_events_xxxxx",
    "BaseUrl": "https://sandbox.wompi.co/v1"
  }
}
```

### 9.4 Inmutabilidad de Precios

**Regla crítica:**
- `OrderItem.UnitPrice` se copia desde `Product.Price` al crear el pedido
- Aunque el producto cambie de precio después, el pedido mantiene el histórico
- La factura se calcula desde `OrderItem.UnitPrice`, NO desde `Product.Price`

**Implementación:**
```csharp
var orderItem = new OrderItem
{
    ProductId = product.Id,
    ProductName = product.Name,  // Snapshot del nombre
    Quantity = cartItem.Quantity,
    UnitPrice = product.Price,   // Precio congelado
    Subtotal = product.Price * cartItem.Quantity
};
```

### 9.5 Gestión de Stock

#### **Reserva de Stock**
Al crear orden con estado `Confirmed`:
```csharp
product.StockQuantity -= orderItem.Quantity;
```

#### **Liberación de Stock**
Si orden se cancela antes de `Preparing`:
```csharp
product.StockQuantity += orderItem.Quantity;
```

#### **Validación en Checkout**
```csharp
if (product.StockQuantity < requestedQuantity)
    throw new InsufficientStockException();
```

### 9.6 Validación de Reseñas

**Reglas:**
1. Cliente solo puede reseñar si compró el producto (`OrderId` requerido)
2. Una reseña por producto por pedido
3. Admin debe aprobar antes de mostrarse públicamente

**Query de validación:**
```csharp
var hasPurchased = await _context.Orders
    .Include(o => o.OrderItems)
    .AnyAsync(o => 
        o.CustomerId == userId && 
        o.Status == OrderStatus.Delivered &&
        o.OrderItems.Any(oi => oi.ProductId == productId));
```

### 9.7 Soft Delete vs Hard Delete

**Estrategia:**
- ✅ **Soft delete** para: Users, Products, Categories, Orders
- ✅ **Hard delete** para: Direcciones (solo si no hay órdenes asociadas)

**Implementación:**
```csharp
public class Product
{
    public bool IsActive { get; set; } = true;
    public DateTime? DeletedAt { get; set; }
}

// Filtro global en DbContext
modelBuilder.Entity<Product>()
    .HasQueryFilter(p => p.DeletedAt == null);
```

### 9.8 Paginación

**Estándar:**
```csharp
public class PaginatedResult<T>
{
    public List<T> Items { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
```

### 9.9 Manejo de Errores

#### **Estructura de respuesta de error:**
```json
{
  "success": false,
  "message": "Error descriptivo",
  "errors": {
    "Field": ["Error específico del campo"]
  },
  "statusCode": 400,
  "timestamp": "2026-02-20T10:30:00Z"
}
```

#### **Excepciones personalizadas:**
```csharp
public class DomainException : Exception { }
public class NotFoundException : DomainException { }
public class InsufficientStockException : DomainException { }
public class UnauthorizedException : DomainException { }
```

### 9.10 CORS Configuration

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000") // React dev server
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});
```

---

## 10. Setup Inicial

### 10.1 Prerequisitos

- ✅ .NET 8 SDK instalado
- ✅ SQL Server local funcionando
- ✅ Antigravity (o VS Code) instalado
- ✅ Git configurado

### 10.2 Script de Setup (Copiar y ejecutar)

```bash
# Navegar a tu carpeta de proyectos
cd ~/Projects  # O la ruta que prefieras

# Crear carpeta del proyecto
mkdir PastisserieAPI
cd PastisserieAPI

# Crear solución
dotnet new sln -n Pastisserie

# Crear proyectos por capa
dotnet new classlib -n Pastisserie.Domain -o Pastisserie.Domain
dotnet new classlib -n Pastisserie.Application -o Pastisserie.Application
dotnet new classlib -n Pastisserie.Infrastructure -o Pastisserie.Infrastructure
dotnet new webapi -n Pastisserie.API -o Pastisserie.API

# Agregar proyectos a la solución
dotnet sln add Pastisserie.Domain/Pastisserie.Domain.csproj
dotnet sln add Pastisserie.Application/Pastisserie.Application.csproj
dotnet sln add Pastisserie.Infrastructure/Pastisserie.Infrastructure.csproj
dotnet sln add Pastisserie.API/Pastisserie.API.csproj

# Configurar referencias entre capas
cd Pastisserie.Application
dotnet add reference ../Pastisserie.Domain/Pastisserie.Domain.csproj

cd ../Pastisserie.Infrastructure
dotnet add reference ../Pastisserie.Domain/Pastisserie.Domain.csproj
dotnet add reference ../Pastisserie.Application/Pastisserie.Application.csproj

cd ../Pastisserie.API
dotnet add reference ../Pastisserie.Application/Pastisserie.Application.csproj
dotnet add reference ../Pastisserie.Infrastructure/Pastisserie.Infrastructure.csproj

cd ../../

# Instalar paquetes NuGet (API)
cd Pastisserie.API
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package Swashbuckle.AspNetCore

# Instalar paquetes NuGet (Infrastructure)
cd ../Pastisserie.Infrastructure
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package BCrypt.Net-Next

# Instalar paquetes NuGet (Application)
cd ../Pastisserie.Application
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection
dotnet add package FluentValidation.DependencyInjectionExtensions
dotnet add package MediatR

cd ../../

# Inicializar Git
git init
echo "bin/" > .gitignore
echo "obj/" >> .gitignore
echo "*.user" >> .gitignore
echo ".vs/" >> .gitignore
echo "appsettings.Development.json" >> .gitignore

git add .
git commit -m "Initial project structure"

# Verificar que todo compila
dotnet build

echo "✅ Setup completado!"
```

### 10.3 Configuración de Connection String

Editar `Pastisserie.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PastisserieDB;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "your-super-secret-key-must-be-at-least-32-characters-long",
    "Issuer": "PastisserieAPI",
    "Audience": "PastisserieClient",
    "ExpirationMinutes": 60
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### 10.4 Primera Migración (después de crear DbContext)

```bash
cd Pastisserie.API

# Crear migración inicial
dotnet ef migrations add InitialCreate --project ../Pastisserie.Infrastructure

# Aplicar migración
dotnet ef database update --project ../Pastisserie.Infrastructure
```

### 10.5 Ejecutar el proyecto

```bash
cd Pastisserie.API
dotnet run

# Navegar a:
# https://localhost:7xxx/swagger
```

---

## 📌 Siguientes Pasos Inmediatos

1. ✅ **Ejecutar script de setup**
2. ✅ **Crear entidades en Domain**
3. ✅ **Configurar DbContext en Infrastructure**
4. ✅ **Crear primera migración**
5. ✅ **Implementar AuthController**
6. ✅ **Testing de login/register**
7. ✅ **Continuar con ProductsController**

---

## 🎯 Objetivos del Proyecto

- ✅ Arquitectura limpia y escalable
- ✅ Código testeable y mantenible
- ✅ Documentación clara y pragmática
- ✅ Backend listo para frontend en 4 semanas
- ✅ MVP funcional para validar negocio

---

**Última actualización:** 20 de febrero de 2026  
**Próxima revisión:** Después de implementar autenticación

---

## 📞 Preguntas Frecuentes

### ¿Por qué Clean Architecture?
- Separación clara de responsabilidades
- Facilita testing unitario
- Independencia de frameworks
- Escalable a largo plazo

### ¿Por qué CQRS ligero?
- Separación de lecturas y escrituras complejas
- Mejora performance en queries pesadas
- No implementamos CQRS completo (sin event sourcing) para evitar complejidad

### ¿Por qué Entity Framework y no Dapper?
- Menos boilerplate para CRUD básico
- Migraciones automáticas
- Change tracking útil para updates
- Para queries complejas podemos usar SQL raw si es necesario

### ¿Cuándo migramos a Docker?
- Después del MVP funcional
- Para facilitar deploys y CI/CD
- No es prioridad ahora

---

**Fin del documento**

### 8.1 Actor: Invitado (No autenticado)

**Permisos:**
- ✅ GET - Ver catálogo de productos
- ✅ GET - Ver detalle de producto
- ✅ GET - Buscar y filtrar productos
- ✅ POST - Registrarse como cliente
- ✅ POST - Iniciar sesión
- ❌ NO puede agregar al carrito
- ❌ NO puede hacer checkout

### 8.2 Actor: Cliente (Autenticado)

#### **Gestión de Cuenta**
```
POST /api/auth/register
  - Validar email único
  - Validar comuna 11 o 12
  - Encriptar contraseña (BCrypt)
  - Crear usuario + dirección

PUT /api/users/profile
  - Actualizar nombre, teléfono
  - NO puede cambiar email (es unique key)

PUT /api/users/address
  - Una sola dirección (update, no create)
  - Validar comuna

POST /api/auth/forgot-password
  - Enviar email con token
  - Token expira en 1 hora
```

#### **Compras**
```
POST /api/cart/add
  - Validar stock disponible
  - Crear reserva temporal (5 min)
  - Validar límites (10/producto, 20/total)

POST /api/orders/checkout
  - Validar horario (8AM-7PM)
  - Calcular distancia (Haversine)
  - Congelar precios
  - Crear pedido en "PendientePago"
  - Retornar URL de Wompi

GET /api/orders/my-orders
  - Solo SUS pedidos
  - Filtrar por estado

GET /api/orders/{id}
  - Solo si es SU pedido
  - Ver detalle completo
```

#### **Reseñas**
```
POST /api/reviews
  - Validar que compró el producto
  - Validar que pedido está "Entregado"
  - Rating 1-5
  - IsApproved = false (pendiente moderación)

PUT /api/reviews/{id}
  - Solo SUS reseñas
  - Solo si no está aprobada aún

DELETE /api/reviews/{id}
  - Solo SUS reseñas
```

### 8.3 Actor: Domiciliario

#### **Vista de Pedidos**
```
GET /api/delivery/assigned-orders
  - Solo pedidos asignados a ÉL
  - Estados: ListoParaEntrega, EnCamino

GET /api/delivery/order/{id}
  - Solo si está asignado a él
  - Ver dirección, mapa, cliente
```

#### **Actualización de Estados**
```
PUT /api/delivery/orders/{id}/start-delivery
  - Cambiar a "EnCamino"
  - Solo si está en "ListoParaEntrega"
  - Solo si está asignado a él

PUT /api/delivery/orders/{id}/complete
  - Cambiar a "Entregado"
  - Order.DeliveredAt = DateTime.Now
  - Actualizar billetera

PUT /api/delivery/orders/{id}/mark-undelivered
  - Cambiar a "NoEntregado"
  - Crear OrderReport
  - Notificar admin y cliente
```

#### **Billetera**
```
GET /api/delivery/wallet/monthly
  - Ver acumulado del mes actual
  - Solo pedidos "Entregado"
  - Suma de GananciaDomiciliario

GET /api/delivery/wallet/history
  - Historial de ganancias por mes
```

### 8.4 Actor: Administrador

#### **Gestión de Catálogo**
```
POST /api/admin/products
PUT /api/admin/products/{id}
DELETE /api/admin/products/{id} (soft delete)

POST /api/admin/categories
PUT /api/admin/categories/{id}

POST /api/admin/promotions
  - Asociar a producto
  - Configurar CompraMaximaPorUsuario
```

#### **Gestión de Pedidos**
```
GET /api/admin/orders
  - Ver TODOS los pedidos
  - Filtrar por estado, fecha, cliente

PUT /api/admin/orders/{id}/prepare
  - Cambiar a "EnPreparacion"

PUT /api/admin/orders/{id}/ready
  - Cambiar a "ListoParaEntrega"

POST /api/admin/orders/{id}/assign-delivery
  - Asignar domiciliario
  - Validar que domiciliario está activo
```

#### **Gestión de Reportes (RI)**
```
GET /api/admin/reports/pending
  - Pedidos en "ReporteGenerado"
  - Ordenados por DeadlineDate

POST /api/admin/reports/{id}/resolve-refund
  - Devolución de pago
  - Devolver stock
  - Cerrar pedido

POST /api/admin/reports/{id}/resolve-redeliver
  - Validar stock
  - Cambiar a "EnPreparacion"
  - Asignar nuevo domiciliario
```

#### **Gestión de Personal**
```
POST /api/admin/users/delivery
  - Crear domiciliario
  - Rol = Domiciliario

PUT /api/admin/users/{id}/toggle-active
  - Activar/desactivar usuario
```

#### **Dashboard y Reportes**
```
GET /api/admin/dashboard/summary
  - Ventas del día/semana/mes
  - Pedidos por estado
  - Productos más vendidos

GET /api/admin/reports/sales
  - Gráfico de ventas
  - Filtros por fecha
```

---

## 9. Funcionalidades del MVP

### 9.1 Módulos Obligatorios (Versión Completa)

#### ✅ **1. Autenticación y Autorización**
- Registro con validación de comuna
- Login con JWT
- Roles: Cliente, Admin, Domiciliario
- Refresh tokens
- Reset de contraseña
- **NUEVO:** Validación geográfica obligatoria

#### ✅ **2. Catálogo de Productos**
- CRUD de categorías (Admin)
- CRUD de productos (Admin)
- Listado público con paginación
- Búsqueda insensible a acentos
- Filtros combinados
- **NUEVO:** Flag de stock en respuesta

#### ✅ **3. Sistema de Promociones**
- CRUD de promociones (Admin)
- Validación de CompraMaximaPorUsuario
- Fechas de inicio/fin
- Aplicación automática en precio

#### ✅ **4. Carrito de Compras**
- Agregar/quitar productos
- **NUEVO:** Reserva temporal 5 minutos
- **NUEVO:** Límites (10/producto, 20/pedido)
- Validación de stock en tiempo real
- Job automático para liberar reservas

#### ✅ **5. Checkout y Pago**
- **NUEVO:** Validación horario 8AM-7PM
- Cálculo de distancia con Haversine
- Congelamiento de precios
- Integración Wompi (sandbox)
- Webhook para confirmación
- **NUEVO:** Máximo 3 intentos fallidos

#### ✅ **6. Facturación Automática**
- Generación PDF (formato PAT-YYYY-XXXXX)
- Envío automático por email
- **NUEVO:** Plazo 5 minutos
- Almacenamiento en servidor

#### ✅ **7. Gestión de Pedidos**
- Cliente: historial y rastreo
- Admin: panel completo
- **NUEVO:** 11 estados (no 8)
- Máquina de estados estricta
- Historial de cambios obligatorio

#### ✅ **8. Sistema de Domiciliarios**
- Asignación manual por admin
- Vista de pedidos asignados
- Actualización de estados
- **NUEVO:** Billetera virtual
- **NUEVO:** Cálculo de ganancias por km

#### ✅ **9. Sistema de Reportes (RI)**
- **NUEVO:** Gestión de "NoEntregado"
- Plazo 3 días para reclamar
- Resolución en caja:
  - Devolución de pago
  - Devolución de compra
- Devolución automática de stock

#### ✅ **10. Sistema de Reseñas**
- CRUD de reseñas (Cliente)
- Validación de compra previa
- Moderación por Admin
- Rating 1-5

#### ✅ **11. Notificaciones**
- Email transaccional (facturas, estados)
- Notificaciones de cambio de estado
- **NUEVO:** Alertas de reportes

#### ✅ **12. Dashboard Admin**
- Métricas de ventas
- Productos más vendidos
- Pedidos por estado
- Panel de reportes pendientes

### 9.2 NO Incluido en MVP (Fase 2)

❌ **Fuera del alcance actual:**
- Pago contra entrega
- Chat en vivo
- Notificaciones push en app móvil
- Personalización de productos
- Sistema de cupones/descuentos
- Múltiples direcciones por usuario
- Asignación automática de domiciliarios
- Expansión a otras comunas
- Multi-idioma
- App móvil nativa

---

## 10. Estructura del Proyecto

### 10.1 Estructura de Carpetas Completa

```
PastisserieAPI/
│
│   ├── Pastisserie.Domain/
│   │   ├── Entities/
│   │   │   ├── User.cs
│   │   │   ├── Address.cs
│   │   │   ├── Barrio.cs
│   │   │   ├── Product.cs
│   │   │   ├── Category.cs
│   │   │   ├── Promotion.cs
│   │   │   ├── Order.cs
│   │   │   ├── OrderItem.cs
│   │   │   ├── OrderStateHistory.cs
│   │   │   ├── OrderReport.cs
│   │   │   ├── Invoice.cs
│   │   │   ├── Review.cs
│   │   │   ├── CartReservation.cs
│   │   │   └── Notification.cs
│   │   ├── Enums/
│   │   │   ├── UserRole.cs
│   │   │   ├── OrderStatus.cs
│   │   │   ├── PaymentStatus.cs
│   │   │   ├── ReportStatus.cs
│   │   │   ├── ResolutionType.cs
│   │   │   └── NotificationType.cs
│   │   ├── ValueObjects/
│   │   │   ├── Money.cs
│   │   │   └── Coordinates.cs
│   │   ├── Interfaces/
│   │   │   ├── IRepository.cs
│   │   │   ├── IUnitOfWork.cs
│   │   │   ├── IProductRepository.cs
│   │   │   └── IOrderRepository.cs
│   │   └── Exceptions/
│   │       ├── DomainException.cs
│   │       ├── InsufficientStockException.cs
│   │       ├── InvalidComunaException.cs
│   │       ├── OutsideOperatingHoursException.cs
│   │       └── InvalidStateTransitionException.cs
│   │
│   ├── Pastisserie.Application/
│   │   ├── DTOs/
│   │   │   ├── Auth/
│   │   │   ├── Products/
│   │   │   ├── Orders/
│   │   │   ├── Reviews/
│   │   │   └── Delivery/
│   │   ├── Commands/
│   │   │   ├── Orders/
│   │   │   │   ├── CreateOrderCommand.cs
│   │   │   │   ├── CreateOrderCommandHandler.cs
│   │   │   │   └── UpdateOrderStatusCommand.cs
│   │   │   ├── Products/
│   │   │   └── Reviews/
│   │   ├── Queries/
│   │   │   ├── Products/
│   │   │   ├── Orders/
│   │   │   └── Reports/
│   │   ├── Validators/
│   │   │   ├── CreateOrderValidator.cs
│   │   │   ├── RegisterUserValidator.cs
│   │   │   └── AddToCartValidator.cs
│   │   ├── Mappers/
│   │   │   └── MappingProfile.cs
│   │   └── Interfaces/
│   │       ├── IAuthService.cs
│   │       ├── IEmailService.cs
│   │       ├── IPaymentService.cs
│   │       ├── IDistanceCalculator.cs
│   │       └── IPdfService.cs
│   │
│   ├── Pastisserie.Infrastructure/
│   │   ├── Data/
│   │   │   ├── ApplicationDbContext.cs
│   │   │   ├── Configurations/
│   │   │   │   ├── UserConfiguration.cs
│   │   │   │   ├── ProductConfiguration.cs
│   │   │   │   ├── OrderConfiguration.cs
│   │   │   │   └── [todas las demás entidades]
│   │   │   ├── Migrations/
│   │   │   └── Seeds/
│   │   │       ├── BarrioSeeder.cs
│   │   │       └── CategorySeeder.cs
│   │   ├── Repositories/
│   │   │   ├── Repository.cs
│   │   │   ├── UnitOfWork.cs
│   │   │   ├── ProductRepository.cs
│   │   │   └── OrderRepository.cs
│   │   ├── Services/
│   │   │   ├── AuthService.cs
│   │   │   ├── EmailService.cs
│   │   │   ├── WompiPaymentService.cs
│   │   │   ├── HaversineDistanceCalculator.cs
│   │   │   └── PdfGeneratorService.cs
│   │   └── BackgroundJobs/
│   │       ├── ReleaseExpiredReservationsJob.cs
│   │       └── AutoCloseDeliveredOrdersJob.cs
│   │
│   └── Pastisserie.API/
│       ├── Controllers/
│       │   ├── AuthController.cs
│       │   ├── ProductsController.cs
│       │   ├── CategoriesController.cs
│       │   ├── CartController.cs
│       │   ├── OrdersController.cs
│       │   ├── ReviewsController.cs
│       │   ├── DeliveryController.cs
│       │   ├── AdminController.cs
│       │   └── WebhooksController.cs
│       ├── Middleware/
│       │   ├── ExceptionMiddleware.cs
│       │   ├── JwtMiddleware.cs
│       │   └── OperatingHoursMiddleware.cs
│       ├── Filters/
│       │   └── RoleAuthorizationFilter.cs
│       ├── Program.cs
│       ├── appsettings.json
│       └── appsettings.Development.json
│
├── tests/ (implementación futura)
│
├── docs/
│   ├── Pastisserie.md (ESTE DOCUMENTO)
│   └── API-Endpoints.md (próximo)
│
├── Pastisserie.sln
└── README.md
```

---

## 11. Roadmap Técnico Actualizado

### Semana 1: Fundación y Entidades (5-7 días)

#### Día 1: Setup y Configuración
- ✅ Crear solución y proyectos
- ✅ Configurar referencias
- ✅ Instalar paquetes NuGet
- ✅ Configurar Git

#### Días 2-3: Domain Layer
- ✅ Crear las 14 entidades
- ✅ Crear los 6 enums
- ✅ Crear value objects (Money, Coordinates)
- ✅ Crear interfaces de repositorios
- ✅ Crear excepciones de dominio

#### Días 4-5: Infrastructure - Data
- ✅ Configurar DbContext
- ✅ Crear Entity Configurations (14 archivos)
- ✅ Configurar relaciones
- ✅ Crear seeds (Barrios, Categorías)

#### Días 6-7: Primera Migración
- ✅ Crear migración inicial
- ✅ Ejecutar en SQL Server
- ✅ Verificar tablas creadas
- ✅ Ejecutar seeds

### Semana 2: Autenticación y Catálogo (7 días)

#### Días 1-2: Autenticación
- ✅ Configurar JWT
- ✅ Implementar AuthService
- ✅ Crear AuthController
- ✅ Endpoints: Register, Login, RefreshToken
- ✅ Validación de comuna 11/12
- ✅ Testing con Postman

#### Días 3-4: Catálogo
- ✅ CRUD de Categorías
- ✅ CRUD de Productos
- ✅ Búsqueda y filtros
- ✅ Paginación
- ✅ Testing

#### Días 5-6: Promociones
- ✅ CRUD de Promociones
- ✅ Validación CompraMaximaPorUsuario
- ✅ Testing

#### Día 7: Pulido y Documentación
- ✅ Swagger configurado
- ✅ Validadores FluentValidation
- ✅ Manejo de errores

### Semana 3: Carrito y Pedidos (7 días)

#### Días 1-2: Sistema de Carrito
- ✅ Endpoint agregar al carrito
- ✅ Reserva temporal (CartReservation)
- ✅ Validación de límites (10/producto, 20/total)
- ✅ Background job para liberar reservas
- ✅ Testing

#### Días 3-4: Cálculo de Distancia
- ✅ Implementar Haversine
- ✅ Seed de coordenadas de pastelería
- ✅ Testing con diferentes direcciones

#### Días 5-7: Creación de Pedidos
- ✅ CreateOrderCommand
- ✅ Validación de horario (8AM-7PM)
- ✅ Congelamiento de precios
- ✅ Endpoint de checkout
- ✅ Testing completo

### Semana 4: Wompi y Estados (7 días)

#### Días 1-3: Integración Wompi
- ✅ WompiPaymentService
- ✅ Generar URL de pago
- ✅ Webhook controller
- ✅ Validación de firma
- ✅ Actualización de estado "Pagado"
- ✅ Testing en sandbox

#### Días 4-5: Máquina de Estados
- ✅ OrderStateValidator
- ✅ Endpoints de cambio de estado
- ✅ Historial de estados (HistorialEstadoPedido)
- ✅ Testing de transiciones

#### Días 6-7: Facturación
- ✅ PdfGeneratorService
- ✅ Template de factura
- ✅ EmailService
- ✅ Envío automático
- ✅ Testing

### Semana 5: Domiciliarios y Reportes (7 días)

#### Días 1-3: Panel Domiciliarios
- ✅ DeliveryController
- ✅ Vista de pedidos asignados
- ✅ Cambio de estados
- ✅ Billetera virtual
- ✅ Testing

#### Días 4-6: Sistema de Reportes (RI)
- ✅ Lógica de "NoEntregado"
- ✅ Creación de OrderReport
- ✅ Panel de admin para resolver
- ✅ Devolución de pago
- ✅ Devolución de compra
- ✅ Job de auto-expiración (3 días)
- ✅ Testing

#### Día 7: Reseñas
- ✅ ReviewsController
- ✅ Validación de compra previa
- ✅ Moderación admin
- ✅ Testing

### Semana 6: Dashboard y Pulido Final (5-7 días)

#### Días 1-2: Dashboard Admin
- ✅ Métricas de ventas
- ✅ Gráficos
- ✅ Reportes pendientes

#### Días 3-4: Background Jobs
- ✅ Liberar reservas expiradas
- ✅ Auto-cerrar pedidos entregados
- ✅ Expirar reportes (3 días)

#### Días 5-7: Testing y Documentación
- ✅ Testing end-to-end
- ✅ Documentación de API (Swagger)
- ✅ README actualizado
- ✅ Preparación para frontend

**Total estimado: 5-6 semanas**

---

## 12. Decisiones Técnicas Críticas

### 12.1 Validación de Comuna

```csharp
public class ComunaValidator
{
    private static readonly int[] ALLOWED_COMUNAS = { 11, 12 };
    
    public static async Task<bool> ValidateAddress(Guid barrioId, IBarrioRepository repo)
    {
        var barrio = await repo.GetByIdAsync(barrioId);
        if (barrio == null) return false;
        
        return ALLOWED_COMUNAS.Contains(barrio.ComunaNumber);
    }
}
```

### 12.2 Cálculo de Haversine

```csharp
public class HaversineDistanceCalculator : IDistanceCalculator
{
    private const double EARTH_RADIUS_KM = 6371.0;
    
    public double CalculateDistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);
        
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        
        return EARTH_RADIUS_KM * c;
    }
    
    private double ToRadians(double degrees) => degrees * Math.PI / 180.0;
}
```

### 12.3 Validación de Horario Operativo

```csharp
public class OperatingHoursMiddleware
{
    private readonly RequestDelegate _next;
    private static readonly TimeSpan OPEN_TIME = new TimeSpan(8, 0, 0);  // 8:00 AM
    private static readonly TimeSpan CLOSE_TIME = new TimeSpan(19, 0, 0); // 7:00 PM
    
    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value;
        
        // Solo validar en checkout
        if (path.Contains("/checkout", StringComparison.OrdinalIgnoreCase))
        {
            var now = DateTime.Now.TimeOfDay;
            
            if (now < OPEN_TIME || now >= CLOSE_TIME)
            {
                context.Response.StatusCode = 403;
                await context.Response.WriteAsJsonAsync(new
                {
                    success = false,
                    message = "El horario de compras es de 8:00 AM a 7:00 PM",
                    currentTime = now.ToString(@"hh\:mm"),
                    allowedStart = "08:00",
                    allowedEnd = "19:00"
                });
                return;
            }
        }
        
        await _next(context);
    }
}
```

### 12.4 Background Job - Liberar Reservas

```csharp
public class ReleaseExpiredReservationsJob : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                
                var expiredReservations = await context.CartReservations
                    .Where(r => r.ExpiresAt <= DateTime.Now)
                    .ToListAsync(stoppingToken);
                
                foreach (var reservation in expiredReservations)
                {
                    var product = await context.Products.FindAsync(reservation.ProductId);
                    if (product != null)
                    {
                        product.StockReservado -= reservation.Quantity;
                    }
                    context.CartReservations.Remove(reservation);
                }
                
                await context.SaveChangesAsync(stoppingToken);
            }
            
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}
```

### 12.5 Webhook de Wompi

```csharp
public class WompiWebhookHandler
{
    private readonly IConfiguration _config;
    private readonly IOrderRepository _orderRepo;
    private readonly IUnitOfWork _unitOfWork;
    
    public async Task<bool> ProcessWebhook(WompiWebhookDto webhook)
    {
        // 1. Validar firma
        var isValid = ValidateSignature(webhook.Signature, webhook.Data);
        if (!isValid) return false;
        
        // 2. Buscar pedido
        var order = await _orderRepo.GetByTransactionIdAsync(webhook.Data.TransactionId);
        if (order == null) return false;
        
        using (var transaction = await _unitOfWork.BeginTransactionAsync())
        {
            try
            {
                if (webhook.Event == "transaction.updated" && webhook.Data.Status == "APPROVED")
                {
                    // Pago exitoso
                    order.Status = OrderStatus.Pagado;
                    order.PaymentStatus = PaymentStatus.Approved;
                    
                    // Descontar stock real
                    foreach (var item in order.OrderItems)
                    {
                        var product = await _productRepo.GetByIdAsync(item.ProductId);
                        product.StockReal -= item.Quantity;
                        product.StockReservado -= item.Quantity;
                    }
                    
                    // Generar factura
                    await _pdfService.GenerateAndSendInvoice(order);
                }
                else
                {
                    // Pago rechazado
                    order.Status = OrderStatus.PagoRechazado;
                    order.PaymentStatus = PaymentStatus.Rejected;
                    
                    // Liberar stock reservado
                    foreach (var item in order.OrderItems)
                    {
                        var product = await _productRepo.GetByIdAsync(item.ProductId);
                        product.StockReservado -= item.Quantity;
                    }
                }
                
                await _unitOfWork.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
```

---

## 13. Setup Inicial

### 13.1 Script Completo de Setup

```bash
# Navegar a carpeta de proyectos
cd ~/Projects

# Crear carpeta
mkdir PastisserieAPI
cd PastisserieAPI

# Crear solución
dotnet new sln -n Pastisserie

# Crear proyectos
dotnet new classlib -n Pastisserie.Domain -o Pastisserie.Domain
dotnet new classlib -n Pastisserie.Application -o Pastisserie.Application
dotnet new classlib -n Pastisserie.Infrastructure -o Pastisserie.Infrastructure
dotnet new webapi -n Pastisserie.API -o Pastisserie.API

# Agregar a solución
dotnet sln add **/*.csproj

# Referencias
cd Pastisserie.Application && dotnet add reference ../Pastisserie.Domain
cd ../Pastisserie.Infrastructure && dotnet add reference ../Pastisserie.Domain && dotnet add reference ../Pastisserie.Application
cd ../Pastisserie.API && dotnet add reference ../Pastisserie.Application && dotnet add reference ../Pastisserie.Infrastructure
cd ../../

# Paquetes NuGet - API
cd Pastisserie.API
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package Swashbuckle.AspNetCore

# Paquetes NuGet - Infrastructure
cd ../Pastisserie.Infrastructure
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package BCrypt.Net-Next
dotnet add package iTextSharp.LGPLv2.Core

# Paquetes NuGet - Application
cd ../Pastisserie.Application
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection
dotnet add package FluentValidation.DependencyInjectionExtensions
dotnet add package MediatR

cd ../../

# Git
git init
cat > .gitignore << 'GITIGNORE'
bin/
obj/
*.user
.vs/
.vscode/
appsettings.Development.json
*.db
Migrations/
GITIGNORE

git add .
git commit -m "Initial project structure"

# Verificar
dotnet build

echo "✅ Setup completado!"
```

### 13.2 Connection String

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PastisserieDB;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "super-secret-key-min-32-characters-pastisserie-deluxe-2026",
    "Issuer": "PastisserieAPI",
    "Audience": "PastisserieClient",
    "ExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 7
  },
  "Wompi": {
    "PublicKey": "pub_test_xxxxx",
    "PrivateKey": "prv_test_xxxxx",
    "EventsSecret": "test_events_xxxxx",
    "BaseUrl": "https://sandbox.wompi.co/v1"
  },
  "Email": {
    "SmtpServer": "smtp.gmail.com",
    "Port": 587,
    "Username": "noreply@pastisseriedeluxe.com",
    "Password": "your-app-password",
    "FromName": "Patisserie's Deluxe"
  },
  "Pastisserie": {
    "Latitude": 6.2476,
    "Longitude": -75.5658,
    "TarifaBasePorKm": 2000,
    "TarifaDomiciliarioPorKm": 1500
  }
}
```

### 13.3 Primera Migración

```bash
cd Pastisserie.API

# Crear migración
dotnet ef migrations add InitialCreate --project ../Pastisserie.Infrastructure

# Aplicar migración
dotnet ef database update --project ../Pastisserie.Infrastructure

# Ejecutar seeds (después de crear)
dotnet run --seed
```

---

## 📌 Próximos Pasos Inmediatos

1. ✅ Ejecutar script de setup
2. ✅ Crear las 14 entidades en Domain
3. ✅ Configurar DbContext con las 14 configuraciones
4. ✅ Crear seeds de Barrios (Comuna 11 y 12)
5. ✅ Crear primera migración
6. ✅ Implementar AuthController
7. ✅ Testing de registro (validando comuna)

---

## 🎯 Métricas de Éxito del Proyecto

### MVP se considera exitoso si:
- ✅ Cliente puede comprar de 8AM-7PM
- ✅ Solo acepta comunas 11 y 12
- ✅ Reserva de stock funciona (5 min)
- ✅ Límites funcionan (10/producto, 20/pedido)
- ✅ Pago con Wompi funciona en sandbox
- ✅ Factura PDF se genera y envía
- ✅ Máquina de estados respeta las 11 transiciones
- ✅ Sistema de reportes (RI) funciona
- ✅ Billetera de domiciliarios calcula bien
- ✅ Reseñas solo de productos comprados
- ✅ Haversine calcula distancia correctamente

---

**Última actualización:** 20 de febrero de 2026  
**Próxima revisión:** Después de implementar autenticación con validación de comunas

---

**Fin del documento completo**
