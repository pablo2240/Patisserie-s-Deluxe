# Integración con Mercado Pago

## Tabla de Contenidos

1. [Descripción General](#descripción-general)
2. [Configuración](#configuración)
3. [Endpoints de la API](#endpoints-de-la-api)
4. [Flujo de Pago Completo](#flujo-de-pago-completo)
5. [Códigos de Estado HTTP](#códigos-de-estado-http)
6. [Ejemplos de Request y Response](#ejemplos-de-request-y-response)
7. [Manejo de Webhooks](#manejo-de-webhooks)
8. [Consideraciones de Seguridad](#consideraciones-de-seguridad)
9. [Diagramas de Flujo](#diagramas-de-flujo)
10. [Pruebas en Modo Sandbox](#pruebas-en-modo-sandbox)

---

## Descripción General

Este documento describe la integración completa del sistema de pagos PastisserieAPI con **Mercado Pago** en modo prueba (sandbox). La integración permite procesar pagos de pedidos de pasteles y gestiona el estado de las transacciones de manera segura y conforme a las normativas PCI-DSS.

### Características Principales

- **Procesamiento de pagos** en entorno sandbox (pruebas) y producción
- **Almacenamiento seguro** solo de información esencial (EstadoPago e IdTransaccion)
- **Webhooks** para actualización automática de estados de pago
- **API RESTful** para gestión de pagos
- **Cumplimiento PCI-DSS** - No se almacenan datos sensibles de tarjetas

---

## Configuración

### Variables de Entorno

La configuración de Mercado Pago se encuentra en [`appsettings.json`](Pastisserie.API/appsettings.json):

```json
{
  "MercadoPago": {
    "AccessToken": "TU_ACCESS_TOKEN_DE_MERCADO_PAGO",
    "SandboxMode": true,
    "CallbackUrl": "https://tu-dominio.com/api/payments/webhook",
    "WebhookUrl": "https://tu-dominio.com/api/payments/webhook"
  }
}
```

### Descripción de Variables

| Variable | Descripción | Ejemplo |
|----------|-------------|---------|
| `AccessToken` | Token de acceso de Mercado Pago (obtenido del panel de desarrollador) | `APP_USR-xxxxxxxx-xxxxx-xxxxx-xxxxxxxxxxxx` |
| `SandboxMode` | Habilita el modo de pruebas | `true` (pruebas) / `false` (producción) |
| `CallbackUrl` | URL de retorno después del pago | `https://tu-dominio.com/api/payments/webhook` |
| `WebhookUrl` | URL para recibir notificaciones de Mercado Pago | `https://tu-dominio.com/api/payments/webhook` |

### Obtención de Credenciales

1. Ve a [Mercado Pago Developers](https://www.mercadopago.com.co/developers)
2. Crea una aplicación en el Panel de Desarrolladores
3. Obtén el **Access Token** de prueba
4. Configura las credenciales en `appsettings.json`

---

## Endpoints de la API

### 1. Crear Pago

**Endpoint:** `POST /api/payments`

Crea un nuevo pago en Mercado Pago para una orden existente.

#### Parámetros del Request

```json
{
  "orderId": 123,
  "amount": 50000.00,
  "currency": "COP",
  "description": "Pago pedido PAT-2024-00001",
  "customerEmail": "cliente@email.com",
  "customerName": "Juan Perez",
  "customerPhone": "+573001234567",
  "returnUrl": "https://tu-dominio.com/pedido/123"
}
```

#### Parámetros Requeridos

| Parámetro | Tipo | Requerido | Descripción |
|-----------|------|-----------|-------------|
| `orderId` | int | Sí | ID de la orden en nuestro sistema |
| `amount` | decimal | Sí | Monto total del pago |
| `currency` | string | No | Código de moneda (default: COP) |
| `description` | string | No | Descripción del pago |
| `customerEmail` | string | No | Email del cliente |
| `customerName` | string | No | Nombre del cliente |
| `customerPhone` | string | No | Teléfono del cliente |
| `returnUrl` | string | No | URL de retorno después del pago |

---

### 2. Obtener Pago por Orden

**Endpoint:** `GET /api/payments/order/{orderId}`

Obtiene los detalles del pago asociado a una orden específica.

#### Parámetros

| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `orderId` | int | ID de la orden |

---

### 3. Obtener Pago por ID

**Endpoint:** `GET /api/payments/{id}`

Obtiene los detalles de un pago específico.

#### Parámetros

| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `id` | int | ID del pago |

---

### 4. Consultar Estado de Pago

**Endpoint:** `GET /api/payments/{paymentId}/status`

Consulta el estado actual de un pago en Mercado Pago y actualiza el registro local.

#### Parámetros

| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `paymentId` | int | ID del pago |

---

### 5. Procesar Webhook

**Endpoint:** `POST /api/payments/webhook`

Recibe notificaciones de Mercado Pago sobre cambios en el estado de los pagos.

> **Nota:** Este endpoint está marcado con `[AllowAnonymous]` para que Mercado Pago pueda enviar notificaciones sin autenticación.

---

### 6. Confirmar Pago Manualmente

**Endpoint:** `POST /api/payments/confirm`

Permite confirmar manualmente un pago (útil para casos de prueba o recuperación).

#### Request

```json
{
  "paymentId": 1,
  "transactionId": "1234567890"
}
```

---

## Flujo de Pago Completo

### Diagrama de Flujo

```
┌─────────────────────────────────────────────────────────────────────────┐
│                         FLUJO DE PAGO COMPLETO                         │
└─────────────────────────────────────────────────────────────────────────┘

    CLIENTE              APLICACIÓN              MERCADO PAGO           BASE DE DATOS
       │                     │                        │                        │
       │  1. Selecciona      │                        │                        │
       │  productos y        │                        │                        │
       │  realiza checkout   │                        │                        │
       │───────────────────>│                        │                        │
       │                     │                        │                        │
       │                     │  2. Crea orden        │                        │
       │                     │──────────────────────>│                        │
       │                     │<───────────────────────│                        │
       │                     │                        │                        │
       │                     │  3. POST /api/payments │                       │
       │                     │  (orderId, amount)     │                        │
       │                     │───────────────────────>│                        │
       │                     │                        │                        │
       │                     │  4. Crea pago en MP   │                        │
       │                     │  (QR/Checkout)        │                        │
       │                     │───────────────────────>│                        │
       │                     │<───────────────────────│ (TransactionId)        │
       │                     │                        │                        │
       │                     │  5. Guarda Payment     │                        │
       │                     │  (TransactionId,       │                        │
       │                     │   Status=Pending)      │                        │
       │                     │───────────────────────>│                        │
       │                     │                        │                        │
       │  6. Redirect a URL  │                        │                        │
       │  de pago MP         │                        │                        │
       │<────────────────────│                        │                        │
       │                     │                        │                        │
       │  7. Usuario         │                        │                        │
       │  realiza pago      │                        │                        │
       │  en Mercado Pago    │                        │                        │
       │─────────────────────>│                        │                        │
       │                     │                        │                        │
       │                     │  8. Webhook           │                        │
       │                     │  (payment.updated)     │                        │
       │                     │<──────────────────────│                        │
       │                     │                        │                        │
       │                     │  9. Consulta estado    │                        │
       │                     │  en MP                │                        │
       │                     │───────────────────────>│                        │
       │                     │<───────────────────────│                        │
       │                     │                        │                        │
       │                     │  10. Actualiza Payment │                        │
       │                     │  (Status=Approved)     │                        │
       │                     │───────────────────────>│                        │
       │                     │                        │                        │
       │                     │  11. Confirma Orden   │                        │
       │                     │  (Status=Pagado)      │                        │
       │                     │───────────────────────>│                        │
       │                     │                        │                        │
       │  12. Notificación   │                        │                        │
       │  de éxito           │                        │                        │
       │<────────────────────│                        │                        │
       │                     │                        │                        │
```

### Descripción del Flujo

1. **Selección de Productos**: El cliente selecciona los productos en la aplicación y procede al checkout.

2. **Creación de Orden**: La aplicación crea una orden en estado `PendientePago` en la base de datos.

3. **Solicitud de Pago**: El cliente inicia el pago y la aplicación envía una solicitud al endpoint `/api/payments` con el ID de la orden y el monto.

4. **Creación en Mercado Pago**: La aplicación crea el pago en Mercado Pago y obtiene un `TransactionId`.

5. **Registro Inicial**: Se guarda el pago en la base de datos con:
   - `TransactionId`: ID de Mercado Pago
   - `Status`: Pending (pendiente)
   - **NO se guarda ningún token de tarjeta**

6. **Redirect al Pago**: El cliente es redirigido a la URL de pago de Mercado Pago.

7. **Pago del Cliente**: El cliente completa el pago en la interfaz de Mercado Pago.

8. **Webhook**: Mercado Pago envía una notificación webhook al endpoint `/api/payments/webhook`.

9. **Consulta de Estado**: La aplicación consulta el estado del pago en Mercado Pago.

10. **Actualización del Pago**: Se actualiza el registro en la base de datos con el nuevo estado.

11. **Confirmación de Orden**: La orden cambia a estado `Pagado` y puede proceder a preparación.

12. **Notificación al Cliente**: El cliente recibe confirmación del pago exitoso.

---

## Códigos de Estado HTTP

### Códigos de Éxito

| Código | Descripción |
|--------|-------------|
| `200` | OK - Solicitud procesada correctamente |
| `201` | Created - Pago creado exitosamente |

### Códigos de Error del Cliente

| Código | Descripción |
|--------|-------------|
| `400` | Bad Request - Datos inválidos o error al procesar pago |
| `401` | Unauthorized - No autenticado |
| `404` | Not Found - Orden o pago no encontrado |
| `409` | Conflict - Ya existe un pago pendiente para esta orden |

### Códigos de Error del Servidor

| Código | Descripción |
|--------|-------------|
| `500` | Internal Server Error - Error interno del servidor |

---

## Ejemplos de Request y Response

### Ejemplo 1: Crear Pago Exitoso

**Request:**
```http
POST /api/payments
Content-Type: application/json
Authorization: Bearer <token>

{
  "orderId": 123,
  "amount": 50000.00,
  "currency": "COP",
  "description": "Pago pedido PAT-2024-00001",
  "customerEmail": "cliente@email.com"
}
```

**Response (201 Created):**
```json
{
  "success": true,
  "paymentId": 1,
  "transactionId": "1234567890",
  "paymentUrl": "https://www.mercadopago.com.co/payment/1234567890",
  "status": 1,
  "message": "Pago creado exitosamente"
}
```

### Ejemplo 2: Error - Orden No Encontrada

**Response (404 Not Found):**
```json
{
  "success": false,
  "message": "Orden no encontrada"
}
```

### Ejemplo 3: Error - Pago Existente

**Response (409 Conflict):**
```json
{
  "success": false,
  "message": "Ya existe un pago pendiente para esta orden"
}
```

### Ejemplo 4: Obtener Detalles del Pago

**Response (200 OK):**
```json
{
  "id": 1,
  "orderId": 123,
  "orderCode": "PAT-2024-00001",
  "transactionId": "1234567890",
  "status": 2,
  "statusMessage": "Pago aprobado",
  "amount": 50000.00,
  "currency": "COP",
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": "2024-01-15T10:35:00Z"
}
```

### Ejemplo 5: Consulta de Estado

**Response (200 OK):**
```json
{
  "success": true,
  "transactionId": "1234567890",
  "mercadoPagoStatus": "approved",
  "status": 2,
  "amount": 50000.00,
  "message": "Estado consultado exitosamente"
}
```

---

## Manejo de Webhooks

### Configuración del Webhook

Para recibir notificaciones de Mercado Pago:

1. Configura la URL del webhook en el panel de Mercado Pago:
   ```
   https://tu-dominio.com/api/payments/webhook
   ```

2. El endpoint está expuesto sin autenticación (`[AllowAnonymous]`)

3. Mercado Pago enviará notificaciones cuando:
   - El pago sea aprobado
   - El pago sea rechazado
   - El pago sea reembolsado
   - El pago esté en mediación

### Formato del Payload

Mercado Pago envía el payload en formato JSON:

```json
{
  "type": "payment",
  "data": {
    "id": "1234567890"
  }
}
```

### Procesamiento del Webhook

1. El endpoint recibe el payload
2. Se extrae el ID del pago
3. Se busca el pago en la base de datos
4. Se consulta el estado actual en Mercado Pago
5. Se actualiza el registro local
6. Si el pago fue aprobado, se confirma la orden automáticamente

### Verificación de Firma

> **Nota:** En una implementación de producción, se debe verificar la firma del webhook para asegurar que la notificación proviene de Mercado Pago.

---

## Consideraciones de Seguridad

### Cumplimiento PCI-DSS

**IMPORTANTE:** El sistema está diseñado para cumplir con PCI-DSS:

1. **NO se almacenan datos de tarjetas**: No se guarda ningún `token`, `card_number`, `cvv` o datos sensibles de tarjetas en la base de datos.

2. **Solo información esencial**: Se almacena únicamente:
   - `TransactionId`: ID de transacción de Mercado Pago
   - `Status`: Estado del pago (aprobado, rechazado, pendiente, reembolsado)

3. **Tokens en memoria**: Los tokens de tarjeta (si se usan) solo existen en memoria durante el proceso de pago y nunca se persisten.

4. **Comunicación segura**: Todas las comunicaciones con Mercado Pago se realizan mediante HTTPS.

### Buenas Prácticas Implementadas

| Práctica | Implementación |
|----------|---------------|
| Validación de datos | Validación de parámetros en el controller |
| Manejo de errores | Try-catch con logging |
| Autenticación | JWT para endpoints protegidos |
| Rate limiting | Configurable en el servidor |
| Logging | Registro de todas las operaciones |

### Lista de Elementos PROHIBIDOS

Los siguientes datos **NUNCA** deben ser almacenados en la base de datos:

- ❌ Números de tarjetas de crédito/débito
- ❌ Códigos de seguridad (CVV/CVC)
- ❌ Tokens de tarjetas
- ❌ Tokens de acceso de Mercado Pago
- ❌ Contraseñas
- ❌ Datos del historial crediticio

---

## Diagramas de Flujo

### Diagrama de Estados del Pago

```
                    ┌──────────────┐
                    │   PENDING   │
                    │  (Pendiente) │
                    └──────┬───────┘
                           │
            ┌──────────────┴──────────────┐
            │                             │
    ┌───────▼───────┐           ┌────────▼────────┐
    │   APPROVED    │           │    REJECTED     │
    │  (Aprobado)   │           │   (Rechazado)   │
    └───────┬───────┘           └─────────────────┘
            │
            │
    ┌───────▼───────┐
    │   REFUNDED    │
    │  (Reembolsado) │
    └────────────────┘
```

### Diagrama de Secuencia - Crear Pago

```
┌────────┐     ┌──────────┐     ┌────────────┐     ┌─────────┐
│Cliente │     │ Controller│     │  Mercado   │     │   BD    │
└───┬────┘     └────┬─────┘     │   Pago    │     └────┬────┘
    │               │            └─────┬──────┘          │
    │ POST /payments│                │                   │
    │──────────────>│                │                   │
    │               │                │                   │
    │               │ Validar orden  │                   │
    │               │───────────────>│                   │
    │               │<───────────────│                   │
    │               │                │                   │
    │               │ Crear pago MP  │                   │
    │               │───────────────>│                   │
    │               │<───────────────│ TransactionId    │
    │               │                │                   │
    │               │ Guardar Payment│                   │
    │               │(TransactionId,│                   │
    │               │ Status)        │                   │
    │               │───────────────>│                   │
    │               │<───────────────│                   │
    │               │                │                   │
    │ 201 Created   │                │                   │
    │<──────────────│                │                   │
    │               │                │                   │
```

---

## Pruebas en Modo Sandbox

### Configuración Inicial

El sistema está configurado por defecto en **modo sandbox**. Para probar:

1. **Sin configuración** (modo mock automático):
   ```json
   "MercadoPago": {
     "AccessToken": "",
     "SandboxMode": true
   }
   ```
   El sistema generará pagos simulados automáticamente.

2. **Con credenciales de prueba**:
   - Obtén credenciales de prueba desde [Mercado Pago Developers](https://www.mercadopago.com.co/developers)
   - Configura tu `AccessToken` de prueba en `appsettings.json`
   - Asegúrate de que `SandboxMode` esté en `true`

### Pruebas con Postman/cURL

#### 1. Crear un pago de prueba

```bash
curl -X POST https://localhost:5001/api/payments \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer <tu_token_jwt>" \
  -d '{
    "orderId": 1,
    "amount": 50000,
    "currency": "COP",
    "description": "Prueba de pago"
  }'
```

#### 2. Consultar estado

```bash
curl -X GET https://localhost:5001/api/payments/1/status \
  -H "Authorization: Bearer <tu_token_jwt>"
```

#### 3. Simular webhook (pruebas locales)

```bash
curl -X POST https://localhost:5001/api/payments/webhook \
  -H "Content-Type: application/json" \
  -d '{
    "type": "payment",
    "data": {
      "id": "1234567890"
    }
  }'
```

### Tarjetas de Prueba

Mercado Pago proporciona tarjetas de prueba:

| Tipo | Número | CVV | Resultado |
|------|--------|-----|-----------|
| Mastercard | 5031 7557 3453 0604 | 123 | Aprobado |
| Visa | 4509 9535 0133 4443 | 123 | Aprobado |
| Mastercard | 5031 7557 3453 0605 | 123 | Rechazado |
| Visa | 4000 0000 0000 0002 | 123 | Rechazado |

### Verificación del Flujo Completo

1. ✅ Crear una orden (vía endpoint de órdenes)
2. ✅ Crear un pago con el ID de la orden
3. ✅ Verificar que el pago está en estado "Pending"
4. ✅ Consultar el estado del pago
5. ✅ Confirmar manualmente el pago (para pruebas)
6. ✅ Verificar que la orden cambió a "Pagado"

---

## Notas Adicionales

### Manejo de Errores

Todos los errores son manejados y registrados. Los mensajes de errorgenéricos se muestran al cliente para evitar exponer información sensible.

### Límites y Restricciones

- El monto mínimo es 0.01 (en la moneda especificada)
- El tiempo de espera para pagos es determinado por Mercado Pago
- Las notificaciones webhook tienen un retry automático por parte de MP

### Recomendaciones de Producción

1. Implementar verificación de firma de webhook
2. Configurar certificados SSL válidos
3. Usar variables de entorno para credenciales sensibles
4. Implementar logs estructurados
5. Configurar alertas para pagos fallidos
6. Realizar pruebas de penetración periódicas

---

## Referencias

- [Documentación Oficial de Mercado Pago](https://www.mercadopago.com.co/developers)
- [API de Pagos Mercado Pago](https://www.mercadopago.com.co/developers/es/reference)
- [Normativas PCI-DSS](https://www.pcisecuritystandards.org/)

---

*Última actualización: 2024*
