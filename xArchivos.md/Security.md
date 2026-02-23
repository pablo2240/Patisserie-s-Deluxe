# Sistema de Seguridad - PastisserieAPI

## Descripción General

El sistema de seguridad de PastisserieAPI implementa autenticación y autorización siguiendo **Clean Architecture** con separación estricta de responsabilidades:

- **Domain Layer**: Entidades y enumeraciones del negocio
- **Application Layer**: Interfaces y comandos de la lógica de aplicación
- **Infrastructure Layer**: Implementaciones concretas (JWT, hashing, base de datos)
- **API Layer**: Controladores y configuración HTTP

---

## Autenticación JWT (JSON Web Tokens)

### Flujo de Autenticación

```
┌──────────┐    POST /api/auth/login    ┌──────────┐
│  Cliente │ ──────────────────────────▶│   API   │
└──────────┘                            └────┬─────┘
     │                                          │
     │         {"token": "eyJ...",              │
     │          "user": {...}}                  │
     │◀─────────────────────────────────────────┘
     │                                          │
     │  Authorization: Bearer {token}          │
     │ ──────────────────────────────────────▶  │
     │                                          │
     │         Recurso protegido                │
     │◀─────────────────────────────────────────┘
```

### Estructura del JWT

El token JWT contiene los siguientes **claims**:

| Claim | Descripción | Ejemplo |
|-------|-------------|---------|
| `sub` | ID del usuario | "1" |
| `email` | Correo electrónico | "user@example.com" |
| `nameid` | Identificador de nombre | "1" |
| `name` | Nombre completo | "Juan Pérez" |
| `role` | Rol del usuario | "Administrador" |
| `jti` | Identificador único del token | "550e8400-e29b..." |

### Configuración del JWT

El sistema lee la configuración desde **variables de entorno** (prioritarias) o `appsettings.json`:

| Variable de Entorno | Descripción | Valor Predeterminado |
|---------------------|-------------|----------------------|
| `JWT_SECRET_KEY` | Clave secreta (mínimo 256 bits) | (Requerido) |
| `JWT_ISSUER` | Emisor del token | "PastisserieAPI" |
| `JWT_AUDIENCE` | Audiencia del token | "PastisserieApp" |
| `JWT_EXPIRATION_MINUTES` | Tiempo de expiración | 60 |

**Ejemplo de configuración en Windows:**
```cmd
setx JWT_SECRET_KEY "PastisserieSuperSecretKey2024!@#$%^&*()" /M
setx JWT_ISSUER "PastisserieAPI" /M
setx JWT_AUDIENCE "PastisserieApp" /M
setx JWT_EXPIRATION_MINUTES "60" /M
```

---

## Roles y Autorización (RBAC)

### Roles Definidos

| Rol | Descripción | Permisos |
|-----|-------------|----------|
| `Administrador` | Administrador del sistema | Acceso completo |
| `Cliente` | Cliente que realiza pedidos | Acceso a sus propios recursos |
| `Domiciliario` | Repartidor de pedidos | Acceso a pedidos asignados |
| `Guest` | Usuario invitado (extensible) | Acceso limitado |

### Implementación de Autorización

Los endpoints protegidos utilizan el atributo `[Authorize]`:

```csharp
// Solo administradores pueden acceder
[Authorize(Roles = "Administrador")]
[HttpDelete("{id}")]
public async Task<IActionResult> DeleteUser(int id)

// Administradores y clientes pueden modificar sus datos
[Authorize(Roles = "Administrador,Cliente")]
[HttpPut("profile")]
public async Task<IActionResult> UpdateProfile
```

---

## Endpoints de Autenticación

### POST /api/auth/register

Registra un nuevo usuario en el sistema.

**Request:**
```json
{
  "email": "usuario@ejemplo.com",
  "password": "Password123!",
  "fullName": "Juan Pérez",
  "phoneNumber": "+573001234567",
  "role": 1
}
```

**Respuesta (201 Created):**
```json
{
  "success": true,
  "userId": 1,
  "message": "Usuario registrado exitosamente",
  "user": {
    "id": 1,
    "email": "usuario@ejemplo.com",
    "fullName": "Juan Pérez",
    "role": "Cliente"
  }
}
```

### POST /api/auth/login

Inicia sesión y retorna el token JWT.

**Request:**
```json
{
  "email": "usuario@ejemplo.com",
  "password": "Password123!"
}
```

**Respuesta (200 OK):**
```json
{
  "success": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "dGhpcyBpcyBhIHJlZnJlc2ggdG9rZW4...",
  "tokenExpiry": "2024-01-01T12:00:00Z",
  "user": {
    "id": 1,
    "email": "usuario@ejemplo.com",
    "fullName": "Juan Pérez",
    "role": "Cliente"
  },
  "message": "Login exitoso"
}
```

**Respuesta (429 Too Many Requests) - Rate Limiting:**
```json
{
  "success": false,
  "message": "Demasiados intentos de inicio de sesión. Intenta de nuevo en un minuto."
}
```

### POST /api/auth/refresh

Renueva el token de acceso usando el refresh token.

### GET /api/auth/me

Obtiene la información del usuario actual (requiere autenticación).

**Headers:**
```
Authorization: Bearer {token}
```

**Respuesta (200 OK):**
```json
{
  "id": 1,
  "email": "usuario@ejemplo.com",
  "fullName": "Juan Pérez",
  "phoneNumber": "+573001234567",
  "role": "Cliente",
  "isActive": true,
  "createdAt": "2024-01-01T00:00:00Z"
}
```

---

## Seguridad de Contraseñas

### Hashing con BCrypt

Las contraseñas se hashean usando **BCrypt** con factor de trabajo 12:

```csharp
// Hash de contraseña
string hash = BCrypt.Net.BCrypt.HashPassword(password, 12);

// Verificación
bool isValid = BCrypt.Net.BCrypt.Verify(password, storedHash);
```

### Requisitos de Contraseña

- Mínimo 8 caracteres
- Al menos una mayúscula
- Al menos un número
- Al menos un carácter especial

### Configuración

| Variable de Entorno | Descripción | Valor Predeterminado |
|---------------------|-------------|----------------------|
| `BCRYPT_WORK_FACTOR` | Factor de trabajo | 12 |

---

## Rate Limiting

### Protección de Endpoints

El sistema implementa rate limiting para prevenir ataques de fuerza bruta:

- **Login**: Máximo 5 intentos por minuto por IP
- **Registro**: Máximo 3 registros por minuto por IP

### Configuración

| Variable de Entorno | Descripción | Valor Predeterminado |
|---------------------|-------------|----------------------|
| `RATE_LIMIT_LOGIN_ATTEMPTS` | Intentos máximos login | 5 |
| `RATE_LIMIT_WINDOW_SECONDS` | Ventana de tiempo | 60 |

---

## Middleware de Seguridad

### JwtMiddleware

El middleware intercepta cada request y valida el token JWT:

```csharp
app.UseJwtMiddleware();
```

**Funcionalidades:**
1. Extrae el token del header `Authorization: Bearer {token}`
2. Valida la firma, expiración, issuer y audience
3. Inyecta el `ClaimsPrincipal` en `HttpContext.User`

---

## Amenazas Mitigadas

| Amenaza | Mitigación |
|---------|------------|
| **Ataque de fuerza bruta** | Rate limiting en login (5 intentos/min) |
| **Manipulación de tokens** | Validación de firma HS256 |
| **Acceso no autorizado** | Autorización por roles (RBAC) |
| **Exposición de contraseñas** | Hashing irreversible con BCrypt |
| **Token hijacking** | Expiración corta (1 hora) + refresh tokens |
| **SQL Injection** | Entity Framework Core con parámetros |
| **XSS** | Sanitización de inputs |
| **CSRF** | Tokens JWT en headers |

---

## Variables de Entorno Requeridas

Para ejecutar la aplicación, configure las siguientes variables de entorno:

```bash
# Seguridad
JWT_SECRET_KEY=PastisserieSuperSecretKey2024!@#$%^&*()  # Mínimo 256 bits
JWT_ISSUER=PastisserieAPI
JWT_AUDIENCE=PastisserieApp
JWT_EXPIRATION_MINUTES=60

# Base de datos
ConnectionStrings__DefaultConnection=Server=...;Database=...

# Seguridad adicional
BCRYPT_WORK_FACTOR=12
RATE_LIMIT_LOGIN_ATTEMPTS=5
RATE_LIMIT_WINDOW_SECONDS=60
```

---

## Pruebas con cURL

### Registro de Usuario
```bash
curl -X POST https://localhost:5001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "Password123!",
    "fullName": "Test User",
    "phoneNumber": "+573001234567",
    "role": 1
  }'
```

### Inicio de Sesión
```bash
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "Password123!"
  }'
```

### Obtener Usuario Actual
```bash
curl -X GET https://localhost:5001/api/auth/me \
  -H "Authorization: Bearer {TOKEN}"
```

### Crear Producto (Solo Admin)
```bash
curl -X POST https://localhost:5001/api/products \
  -H "Authorization: Bearer {TOKEN}" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Cupcake",
    "price": 5000,
    "categoryId": 1
  }'
```

---

## Diagrama de Flujo - Login

```
┌─────────────────┐
│  Usuario envía  │
│ credenciales    │
└────────┬────────┘
         │
         ▼
┌─────────────────┐
│  Verificar rate │──── Too Many Requests ───▶ 429
│  limit          │
└────────┬────────┘
         │ OK
         ▼
┌─────────────────┐
│  Buscar usuario │
│  por email      │
└────────┬────────┘
         │ No existe
         ▼ 401 Unauthorized
┌─────────────────┐
│  Verificar      │
│  contraseña     │
└────────┬────────
         │ Inválida
         ▼ 401 Unauthorized
┌─────────────────┐
│  Generar JWT    │
│  con claims     │
└────────┬────────
         │
         ▼
┌─────────────────┐
│  Generar        │
│  refresh token  │
└────────┬────────
         │
         ▼
┌─────────────────┐
│  Retornar token │
│  y usuario      │
└─────────────────┘
```

---

## Compilación y Verificación

### Verificar que Domain no tenga dependencias de seguridad

```powershell
# No debe haber referencias a System.IdentityModel.Tokens ni librerías de hashing
Get-ChildItem -Path Pastisserie.Domain -Filter *.cs | Select-String -Pattern "BCrypt|JwtSecurityToken|HashPassword"
```

### Verificar que Application no tenga implementaciones concretas

```powershell
# Solo debe haber interfaces
Get-ChildItem -Path Pastisserie.Application/Interfaces -Filter *.cs
```

### Compilar el proyecto

```powershell
dotnet build Pastisserie.sln
```

### Ejecutar pruebas

```powershell
dotnet test
```

---

## Notas de Seguridad

1. **Nunca exponga credenciales en logs** - Los mensajes de error nunca deben revelar información sensible
2. **Use HTTPS en producción** - Configure HSTS para mayor seguridad
3. **Rote las claves regularmente** - Cambie JWT_SECRET_KEY periódicamente
4. **Monitoree intentos de login** - Configure alertas para actividad sospechosa
5. **Backups seguros** - Mantenga backups de la base de datos en ubicaciones seguras
