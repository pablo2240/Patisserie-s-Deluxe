# Pastisserie API - Documentación

## Descripción General

La API REST de Pastisserie es un servicio backend desarrollado en ASP.NET Core 9.0 que permite la gestión completa de una pastelería, incluyendo autenticación de usuarios, gestión de productos, pedidos, categorías y más.

### Características Principales

- **Autenticación JWT**: Sistema de autenticación basado en tokens JWT con soporte para refresh tokens
- **Gestión de Usuarios**: Registro, login, logout y gestión de perfiles
- **Gestión de Productos**: CRUD completo de productos con paginación y búsqueda
- **Categorías**: Organización de productos por categorías
- **Pedidos**: Gestión completa del flujo de pedidos
- **Pagos**: Integración con MercadoPago
- **Documentación Swagger**: Documentación interactiva de la API

### Tecnologías

- **Framework**: ASP.NET Core 9.0
- **Base de Datos**: SQL Server (localdb)
- **ORM**: Entity Framework Core 9.0
- **Autenticación**: JWT (JSON Web Tokens)
- **Documentación**: Swagger/OpenAPI con Swashbuckle

---

## Autenticación

### Descripción de Autenticación

La API utiliza autenticación basada en JWT (JSON Web Tokens) para proteger los endpoints sensibles. El sistema incluye:

- **Access Token**: Token de corta duración (60 minutos por defecto) para acceso a recursos
- **Refresh Token**: Token de larga duración (7 días por defecto) para renovación de access tokens

### Flujo de Autenticación

#### 1. Registro de Usuario

```
POST /api/auth/register
```

**Request:**
```json
{
  "email": "usuario@ejemplo.com",
  "password": "Contraseña123!",
  "fullName": "Juan Pérez",
  "phoneNumber": "+573001234567",
  "role": "Cliente"
}
```

**Response (201 Created):**
```json
{
  "success": true,
  "userId": 1,
  "message": "Usuario registrado exitosamente",
  "user": {
    "id": 1,
    "email": "usuario@ejemplo.com",
    "fullName": "Juan Pérez",
    "phoneNumber": "+573001234567",
    "role": 1,
    "isActive": true,
    "createdAt": "2024-01-15T10:30:00Z",
    "updatedAt": null
  }
}
```

#### 2. Login

```
POST /api/auth/login
```

**Request:**
```json
{
  "email": "usuario@ejemplo.com",
  "password": "Contraseña123!"
}
```

**Response (200 OK):**
```json
{
  "success": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "a1b2c3d4e5f6...",
  "tokenExpiry": "2024-01-15T11:30:00Z",
  "user": {
    "id": 1,
    "email": "usuario@ejemplo.com",
    "fullName": "Juan Pérez",
    "phoneNumber": "+573001234567",
    "role": 1,
    "isActive": true,
    "createdAt": "2024-01-15T10:30:00Z",
    "updatedAt": null
  },
  "message": "Login exitoso"
}
```

#### 3. Uso del Token

Una vez obtenido el token de acceso, debes incluirlo en el header de Authorization de cada solicitud a endpoints protegidos:

```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

#### 4. Renovación del Token (Refresh)

Cuando el access token expira, puedes renovarlo usando el refresh token:

```
POST /api/auth/refresh
```

**Request:**
```json
{
  "refreshToken": "a1b2c3d4e5f6..."
}
```

**Response (200 OK):**
```json
{
  "success": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "nuevorefreshtoken...",
  "tokenExpiry": "2024-01-22T10:30:00Z",
  "message": "Token renovado exitosamente"
}
```

#### 5. Logout

```
POST /api/auth/logout
```

**Headers:**
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Response (200 OK):**
```json
{
  "success": true,
  "message": "Sesión cerrada exitosamente"
}
```

### Manejo de Expiración

- **Access Token**: Expira en 60 minutos (configurable en appsettings.json)
- **Refresh Token**: Expira en 7 días (configurable en appsettings.json)
- Cuando el access token expira, el servidor retorna 401 Unauthorized
- El cliente debe entonces usar el refresh token para obtener nuevos tokens
- Si el refresh token también expira, el usuario debe iniciar sesión nuevamente

---

## Endpoints

### AuthController

#### Registro de Usuario

| 属性 | 值 |
|------|-----|
| **Método** | POST |
| **Ruta** | `/api/auth/register` |
| **Autenticación** | No requerida |
| **Permisos** | Público |

**Parámetros del Cuerpo:**
| Campo | Tipo | Requerido | Descripción |
|-------|------|-----------|-------------|
| email | string | Sí | Correo electrónico único |
| password | string | Sí | Contraseña (mín. 6 caracteres) |
| fullName | string | Sí | Nombre completo |
| phoneNumber | string | No | Número de teléfono |
| role | int | No | Rol (1=Cliente, 2=Administrador, 3=Domiciliario) |

**Códigos de Estado:**
- 201: Creado exitosamente
- 400: Datos inválidos o email ya existe
- 500: Error del servidor

---

#### Inicio de Sesión

| 属性 | 值 |
|------|-----|
| **Método** | POST |
| **Ruta** | `/api/auth/login` |
| **Autenticación** | No requerida |
| **Permisos** | Público |

**Parámetros del Cuerpo:**
| Campo | Tipo | Requerido | Descripción |
|-------|------|-----------|-------------|
| email | string | Sí | Correo electrónico registrado |
| password | string | Sí | Contraseña |

**Códigos de Estado:**
- 200: Login exitoso
- 401: Credenciales inválidas
- 500: Error del servidor

---

#### Renovación de Token

| 属性 | 值 |
|------|-----|
| **Método** | POST |
| **Ruta** | `/api/auth/refresh` |
| **Autenticación** | Requerida |
| **Permisos** | Usuario autenticado |

**Parámetros del Cuerpo:**
| Campo | Tipo | Requerido | Descripción |
|-------|------|-----------|-------------|
| refreshToken | string | Sí | Token de actualización |

**Códigos de Estado:**
- 200: Token renovado exitosamente
- 401: Token inválido o expirado
- 500: Error del servidor

---

#### Cierre de Sesión

| 属性 | 值 |
|------|-----|
| **Método** | POST |
| **Ruta** | `/api/auth/logout` |
| **Autenticación** | Requerida |
| **Permisos** | Usuario autenticado |

**Códigos de Estado:**
- 200: Sesión cerrada exitosamente
- 401: No autorizado
- 500: Error del servidor

---

#### Obtener Usuario Actual

| 属性 | 值 |
|------|-----|
| **Método** | GET |
| **Ruta** | `/api/auth/me` |
| **Autenticación** | Requerida |
| **Permisos** | Usuario autenticado |

**Códigos de Estado:**
- 200: Usuario encontrado
- 401: No autorizado
- 404: Usuario no encontrado
- 500: Error del servidor

---

### ProductsController

#### Obtener Todos los Productos

| 属性 | 值 |
|------|-----|
| **Método** | GET |
| **Ruta** | `/api/products` |
| **Autenticación** | No requerida |
| **Permisos** | Público |

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "name": "Torta de Chocolate",
    "description": "Deliciosa torta de chocolate con cobertura",
    "price": 25000,
    "stock": 10,
    "availableStock": 10,
    "imageUrl": "https://ejemplo.com/imagen.jpg",
    "categoryId": 1,
    "categoryName": "Tortas",
    "isActive": true,
    "maxPerOrder": 5,
    "weightInGrams": 500,
    "allergenInfo": "Contiene gluten y lácteos",
    "createdAt": "2024-01-15T10:30:00Z",
    "updatedAt": null
  }
]
```

**Códigos de Estado:**
- 200: Lista de productos
- 500: Error del servidor

---

#### Obtener Producto por ID

| 属性 | 值 |
|------|-----|
| **Método** | GET |
| **Ruta** | `/api/products/{id}` |
| **Autenticación** | No requerida |
| **Permisos** | Público |

**Parámetros de Ruta:**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| id | int | ID del producto |

**Códigos de Estado:**
- 200: Producto encontrado
- 404: Producto no encontrado
- 500: Error del servidor

---

#### Obtener Productos por Categoría

| 属性 | 值 |
|------|-----|
| **Método** | GET |
| **Ruta** | `/api/products/category/{categoryId}` |
| **Autenticación** | No requerida |
| **Permisos** | Público |

**Parámetros de Ruta:**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| categoryId | int | ID de la categoría |

**Códigos de Estado:**
- 200: Lista de productos
- 500: Error del servidor

---

#### Buscar Productos

| 属性 | 值 |
|------|-----|
| **Método** | GET |
| **Ruta** | `/api/products/search?search={term}` |
| **Autenticación** | No requerida |
| **Permisos** | Público |

**Parámetros de Query:**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| search | string | Término de búsqueda |

**Códigos de Estado:**
- 200: Lista de productos
- 500: Error del servidor

---

#### Crear Producto

| 属性 | 值 |
|------|-----|
| **Método** | POST |
| **Ruta** | `/api/products` |
| **Autenticación** | Requerida |
| **Permisos** | Administrador |

**Parámetros del Cuerpo:**
| Campo | Tipo | Requerido | Descripción |
|-------|------|-----------|-------------|
| name | string | Sí | Nombre del producto |
| description | string | No | Descripción |
| price | decimal | Sí | Precio |
| stock | int | Sí | Stock inicial |
| categoryId | int | Sí | ID de categoría |
| imageUrl | string | No | URL de imagen |
| maxPerOrder | int | No | Máximo por pedido (default: 10) |
| weightInGrams | decimal | No | Peso en gramos |
| allergenInfo | string | No | Información de alérgenos |

**Headers:**
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Códigos de Estado:**
- 201: Producto creado
- 400: Datos inválidos
- 401: No autorizado
- 403: Forbidden (solo administradores)
- 500: Error del servidor

---

#### Actualizar Producto

| 属性 | 值 |
|------|-----|
| **Método** | PUT |
| **Ruta** | `/api/products/{id}` |
| **Autenticación** | Requerida |
| **Permisos** | Administrador |

**Parámetros de Ruta:**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| id | int | ID del producto |

**Parámetros del Cuerpo:**
| Campo | Tipo | Requerido | Descripción |
|-------|------|-----------|-------------|
| id | int | Sí | ID del producto |
| name | string | Sí | Nombre del producto |
| description | string | No | Descripción |
| price | decimal | Sí | Precio |
| categoryId | int | Sí | ID de categoría |
| imageUrl | string | No | URL de imagen |
| maxPerOrder | int | No | Máximo por pedido |
| weightInGrams | decimal | No | Peso en gramos |
| allergenInfo | string | No | Información de alérgenos |

**Headers:**
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Códigos de Estado:**
- 200: Producto actualizado
- 400: Datos inválidos
- 401: No autorizado
- 403: Forbidden
- 404: Producto no encontrado
- 500: Error del servidor

---

#### Actualizar Stock

| 属性 | 值 |
|------|-----|
| **Método** | PATCH |
| **Ruta** | `/api/products/{id}/stock` |
| **Autenticación** | Requerida |
| **Permisos** | Administrador |

**Parámetros de Ruta:**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| id | int | ID del producto |

**Parámetros del Cuerpo:**
| Campo | Tipo | Requerido | Descripción |
|-------|------|-----------|-------------|
| id | int | Sí | ID del producto |
| quantity | int | Sí | Cantidad a agregar |

**Headers:**
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Códigos de Estado:**
- 200: Stock actualizado
- 400: Cantidad inválida
- 401: No autorizado
- 403: Forbidden
- 404: Producto no encontrado
- 500: Error del servidor

---

#### Cambiar Estado del Producto

| 属性 | 值 |
|------|-----|
| **Método** | PATCH |
| **Ruta** | `/api/products/{id}/status?active={bool}` |
| **Autenticación** | Requerida |
| **Permisos** | Administrador |

**Parámetros de Ruta:**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| id | int | ID del producto |

**Parámetros de Query:**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| active | bool | Estado activo |

**Headers:**
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Códigos de Estado:**
- 200: Estado actualizado
- 401: No autorizado
- 403: Forbidden
- 404: Producto no encontrado
- 500: Error del servidor

---

#### Eliminar Producto

| 属性 | 值 |
|------|-----|
| **Método** | DELETE |
| **Ruta** | `/api/products/{id}` |
| **Autenticación** | Requerida |
| **Permisos** | Administrador |

**Parámetros de Ruta:**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| id | int | ID del producto |

**Headers:**
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Códigos de Estado:**
- 200: Producto eliminado (soft delete)
- 401: No autorizado
- 403: Forbidden
- 404: Producto no encontrado
- 500: Error del servidor

---

## Uso de Swagger

### Acceder a Swagger UI

En entorno de desarrollo, Swagger UI está disponible en la raíz del proyecto:
```
http://localhost:5000/
```

### Autenticación en Swagger

1. Haz clic en el botón **Authorize** en la esquina superior derecha
2. Ingresa el token JWT en el campo "Bearer"
3. Haz clic en "Authorize" para aplicar el token a todas las solicitudes
4. Una vez autenticado, puedes probar todos los endpoints protegidos

### Esquema de Seguridad

La API implementa el esquema de seguridad JWT Bearer:
- **Type**: apiKey
- **Name**: Authorization
- **In**: header
- **Description**: JWT Bearer token

---

## Configuración

### appsettings.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=PastisserieDB;Trusted_Connection=true;TrustServerCertificate=true;"
  },
  "Jwt": {
    "Key": "PastisserieSuperSecretKey2024!@#$%^&*()",
    "Issuer": "PastisserieAPI",
    "Audience": "PastisserieApp",
    "ExpiryMinutes": 60,
    "RefreshTokenExpiryDays": 7
  },
  "Swagger": {
    "Title": "Pastisserie API",
    "Description": "API REST para la gestión de la pastelería Pastisserie",
    "Version": "v1"
  }
}
```

### Roles de Usuario

| ID | Rol | Descripción |
|----|-----|-------------|
| 1 | Cliente | Usuario final que realiza pedidos |
| 2 | Administrador | Administrador del sistema |
| 3 | Domiciliario | Personal de entrega |

---

## Códigos de Estado HTTP

| Código | Descripción |
|--------|-------------|
| 200 | OK - Solicitud exitosa |
| 201 | Created - Recurso creado exitosamente |
| 400 | Bad Request - Datos inválidos |
| 401 | Unauthorized - No autenticado |
| 403 | Forbidden - No tiene permisos |
| 404 | Not Found - Recurso no encontrado |
| 500 | Internal Server Error - Error del servidor |

---

## Ejemplos de Uso

### Ejemplo 1: Registro y Login

```bash
# 1. Registrar un nuevo usuario
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "cliente@ejemplo.com",
    "password": "MiPassword123!",
    "fullName": "Juan Pérez",
    "phoneNumber": "+573001234567",
    "role": 1
  }'

# 2. Iniciar sesión
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "cliente@ejemplo.com",
    "password": "MiPassword123!"
  }'

# Respuesta incluye token y refreshToken
```

### Ejemplo 2: Acceder a Recursos Protegidos

```bash
# Obtener productos (público)
curl http://localhost:5000/api/products

# Crear producto (requiere admin)
curl -X POST http://localhost:5000/api/products \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "name": "Nueva Torta",
    "price": 30000,
    "stock": 5,
    "categoryId": 1
  }'
```

### Ejemplo 3: Renovación de Token

```bash
# Cuando el token expira, usar refresh token
curl -X POST http://localhost:5000/api/auth/refresh \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer EXPIRED_JWT_TOKEN" \
  -d '{
    "refreshToken": "YOUR_REFRESH_TOKEN"
  }'

# Respuesta incluye nuevos token y refreshToken
```

---

## Notas Adicionales

- La eliminación de productos es un "soft delete" (desactivación) para mantener integridad referencial
- Todos los timestamps están en formato UTC
- Los IDs de entidades son autoincrementales
- La paginación está implementada en endpoints de lista (donde aplica)
