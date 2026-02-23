# Documentación Técnica de Base de Datos - PastisserieAPI

## 1. Estructura de Tablas

### 1.1 Tablas Creadas

La migración inicial `20260223022219_InitialCreate` crea las siguientes 15 tablas:

| Tabla | Descripción |
|-------|-------------|
| **Users** | Usuarios del sistema (clientes, administradores, domiciliarios) |
| **Categories** | Categorías de productos del catálogo |
| **Products** | Catálogo de productos disponibles |
| **Orders** | Pedidos realizados por clientes |
| **OrderItems** | Items individuales dentro de un pedido |
| **OrderStateHistory** | Historial de cambios de estado de pedidos |
| **OrderReports** | Reportes de problemas con pedidos |
| **Invoices** | Facturas generadas por pedidos |
| **Payments** | Registros de pagos (integración MercadoPago) |
| **Addresses** | Direcciones de entrega de usuarios |
| **Barrios** | Barrios/zonas de entrega |
| **Reviews** | Reseñas de productos por clientes |
| **Promotions** | Promociones y descuentos |
| **CartReservations** | Reservas temporales de productos en carrito |
| **Notifications** | Notificaciones del sistema |

### 1.2 Estructura Detallada de Tablas

#### Users
| Columna | Tipo | Restricciones |
|---------|------|---------------|
| Id | int | PK, Identity |
| Email | nvarchar(255) | NOT NULL, UNIQUE |
| PasswordHash | nvarchar(500) | NOT NULL |
| FullName | nvarchar(200) | NOT NULL |
| PhoneNumber | nvarchar(20) | NOT NULL |
| Role | nvarchar(20) | NOT NULL (Enum: Cliente, Administrador, Domiciliario) |
| IsActive | bit | NOT NULL, Default: true |
| CreatedAt | datetime2 | NOT NULL |
| UpdatedAt | datetime2 | NULLABLE |
| RefreshToken | nvarchar(max) | NULLABLE |
| RefreshTokenExpiry | datetime2 | NULLABLE |

#### Categories
| Columna | Tipo | Restricciones |
|---------|------|---------------|
| Id | int | PK, Identity |
| Name | nvarchar(100) | NOT NULL, UNIQUE |
| Description | nvarchar(500) | NULLABLE |
| ImageUrl | nvarchar(500) | NULLABLE |
| DisplayOrder | int | NOT NULL, Default: 0 |
| IsActive | bit | NOT NULL, Default: true |
| CreatedAt | datetime2 | NOT NULL |
| UpdatedAt | datetime2 | NULLABLE |

#### Products
| Columna | Tipo | Restricciones |
|---------|------|---------------|
| Id | int | PK, Identity |
| Name | nvarchar(200) | NOT NULL |
| Description | nvarchar(1000) | NULLABLE |
| Price | decimal(18,2) | NOT NULL |
| Stock | int | NOT NULL, Default: 0 |
| ReservedStock | int | NOT NULL, Default: 0 |
| ImageUrl | nvarchar(500) | NULLABLE |
| CategoryId | int | NOT NULL, FK → Categories |
| IsActive | bit | NOT NULL, Default: true |
| MaxPerOrder | int | NOT NULL, Default: 10 |
| WeightInGrams | decimal(10,2) | NULLABLE |
| AllergenInfo | nvarchar(500) | NULLABLE |
| CreatedAt | datetime2 | NOT NULL |
| UpdatedAt | datetime2 | NULLABLE |

#### Orders
| Columna | Tipo | Restricciones |
|---------|------|---------------|
| Id | int | PK, Identity |
| OrderCode | nvarchar(20) | NOT NULL, UNIQUE |
| ClienteId | int | NOT NULL, FK → Users |
| DomiciliarioId | int | NULLABLE, FK → Users |
| Status | nvarchar(30) | NOT NULL (Enum) |
| Subtotal | decimal(18,2) | NOT NULL |
| ShippingCost | decimal(18,2) | NOT NULL |
| Total | decimal(18,2) | NOT NULL |
| DistanceKm | decimal(10,2) | NOT NULL |
| DeliveryAddress | nvarchar(500) | NOT NULL |
| ClientPhone | nvarchar(20) | NOT NULL |
| TransactionId | nvarchar(100) | NULLABLE |
| PaymentUrl | nvarchar(500) | NULLABLE |
| Notes | nvarchar(1000) | NULLABLE |
| CreatedAt | datetime2 | NOT NULL |
| UpdatedAt | datetime2 | NULLABLE |

#### OrderItems
| Columna | Tipo | Restricciones |
|---------|------|---------------|
| Id | int | PK, Identity |
| OrderId | int | NOT NULL, FK → Orders |
| ProductId | int | NOT NULL, FK → Products |
| ProductName | nvarchar(200) | NOT NULL |
| Quantity | int | NOT NULL |
| UnitPrice | decimal(18,2) | NOT NULL |
| CreatedAt | datetime2 | NOT NULL |

#### Payments
| Columna | Tipo | Restricciones |
|---------|------|---------------|
| Id | int | PK, Identity |
| OrderId | int | NOT NULL, FK → Orders |
| TransactionId | nvarchar(100) | NOT NULL, UNIQUE |
| Status | int | NOT NULL (Enum) |
| Amount | decimal(18,2) | NOT NULL |
| Currency | nvarchar(3) | NOT NULL, Default: 'COP' |
| StatusMessage | nvarchar(500) | NULLABLE |
| CreatedAt | datetime2 | NOT NULL |
| UpdatedAt | datetime2 | NULLABLE |

---

## 2. Diagrama de Relaciones

```
┌─────────────┐       ┌─────────────┐       ┌─────────────┐
│   Users     │       │ Categories  │       │  Barrios    │
├─────────────┤       ├─────────────┤       ├─────────────┤
│ Id (PK)     │◄──┐   │ Id (PK)     │◄──────│ Id (PK)     │
│ Email       │   │   │ Name        │       │ Name        │
│ Role        │   │   └─────────────┘       │ Comuna      │
└─────────────┘   │          │               └─────────────┘
      │           │          │                     │
      │           │          ▼                     │
      │           │   ┌─────────────┐              │
      │           │   │  Products   │              │
      │           └───│ CategoryId  │              │
      │               │ (FK)       │              │
      │               └─────────────┘              │
      │                     │                      │
      ▼                     ▼                      ▼
┌──────────────────────────────────────────────────────────────┐
│                        Orders                                │
├──────────────────────────────────────────────────────────────┤
│ Id (PK)        │ ClienteId (FK) │ DomiciliarioId (FK)      │
│ OrderCode      │ Status         │ Total                     │
└──────────────────────────────────────────────────────────────┘
         │                │                    │
         ▼                ▼                    ▼
┌─────────────────┐ ┌─────────────┐ ┌─────────────────┐
│   OrderItems    │ │  Payments   │ │ OrderStateHist  │
├─────────────────┤ ├─────────────┤ ├─────────────────┤
│ OrderId (FK)   │ │ OrderId     │ │ OrderId (FK)   │
│ ProductId (FK) │ │ Transaction │ │ Status         │
│ Quantity       │ │ Status      │ │ Reason         │
└─────────────────┘ └─────────────┘ └─────────────────┘
         │
         ▼
┌─────────────────┐
│     Reviews     │
├─────────────────┤
│ ClientId (FK)   │
│ ProductId (FK) │
│ OrderId (FK)   │
│ Rating          │
└─────────────────┘
```

---

## 3. Integridad Referencial

### 3.1 Foreign Keys Configuradas

| Tabla | Columna | Referencia | On Delete | On Update |
|-------|---------|------------|-----------|-----------|
| Products | CategoryId | Categories | RESTRICT | NO ACTION |
| Orders | ClienteId | Users | RESTRICT | NO ACTION |
| Orders | DomiciliarioId | Users | RESTRICT | NO ACTION |
| Addresses | UserId | Users | CASCADE | NO ACTION |
| Addresses | BarrioId | Barrios | RESTRICT | NO ACTION |
| OrderItems | OrderId | Orders | CASCADE | NO ACTION |
| OrderItems | ProductId | Products | RESTRICT | NO ACTION |
| Payments | OrderId | Orders | RESTRICT | NO ACTION |
| Invoices | OrderId | Orders | CASCADE | NO ACTION |
| OrderStateHistories | OrderId | Orders | CASCADE | NO ACTION |
| OrderReports | OrderId | Orders | CASCADE | NO ACTION |
| Reviews | OrderId | Orders | RESTRICT | NO ACTION |
| Reviews | ProductId | Products | RESTRICT | NO ACTION |
| Reviews | ClientId | Users | RESTRICT | NO ACTION |
| Notifications | UserId | Users | CASCADE | NO ACTION |
| CartReservations | UserId | Users | CASCADE | NO ACTION |
| CartReservations | ProductId | Products | CASCADE | NO ACTION |
| Promotions | ProductId | Products | CASCADE | NO ACTION |

### 3.2 Índices Únicos

| Tabla | Índice | Columna(s) |
|-------|--------|------------|
| Users | IX_Users_Email | Email |
| Categories | IX_Categories_Name | Name |
| Barrios | IX_Barrios_Name | Name |
| Orders | IX_Orders_OrderCode | OrderCode |
| Payments | IX_Payments_TransactionId | TransactionId |
| Invoices | IX_Invoices_InvoiceCode | InvoiceCode |
| CartReservations | IX_CartReservations_UserId_ProductId_IsActive | UserId, ProductId, IsActive |

---

## 4. Flujo de Migraciones

### 4.1 Comandos de Migración

```powershell
# Agregar una nueva migración
dotnet ef migrations add <NombreMigration> -p Pastisserie.Infrastructure -s Pastisserie.API

# Aplicar migraciones pendientes
dotnet ef database update -p Pastisserie.Infrastructure -s Pastisserie.API

# Aplicar una migración específica
dotnet ef database update <NombreMigration> -p Pastisserie.Infrastructure -s Pastisserie.API

# Ver estado de migraciones
dotnet ef migrations list -p Pastisserie.Infrastructure -s Pastisserie.API

# Revertir última migración
dotnet ef migrations remove -p Pastisserie.Infrastructure -s Pastisserie.API

# Generar script SQL
dotnet ef migrations script -p Pastisserie.Infrastructure -s Pastisserie.API -o ./migration.sql
```

### 4.2 Historial de Migraciones

| Versión | Fecha | Descripción |
|---------|-------|-------------|
| 20260223022219 | 2026-02-23 | InitialCreate - Creación de todas las tablas |

### 4.3 Tabla de Historial

EF Core mantiene el historial de migraciones en la tabla `__EFMigrationsHistory`:

```sql
SELECT * FROM __EFMigrationsHistory;
```

---

## 5. Rollback de Migraciones

### 5.1 Revertir la última migración

```powershell
# Si la migración ya fue aplicada y quieres revertir
dotnet ef database update <MigrationAnterior> -p Pastisserie.Infrastructure -s Pastisserie.API

# Por ejemplo, para revertir a "sin migraciones":
dotnet ef database update 0 -p Pastisserie.Infrastructure -s Pastisserie.API
```

### 5.2 Consideraciones de Pérdida de Datos

⚠️ **ADVERTENCIA**: 
- Revertir migraciones puede causar **pérdida de datos**
- Las migraciones que eliminan tablas o columnas no se pueden revertir si hay datos
- Siempre hacer backup antes de revertir en producción

### 5.3 Estrategia de Recuperación

1. **No modificar migraciones aplicadas**: En producción, nunca modifiques una migración que ya fue aplicada
2. **Crear nueva migración para revertir**: En lugar de revertir, crea una nueva migración con los cambios deseados
3. **Usar backup**: Siempre tener backup de la base de datos antes de hacer rollback

---

## 6. Seed Data

### 6.1 Datos Iniciales Insertados

Después de aplicar la migración, se deben insertar los siguientes datos:

#### Categorías (10 registros)
1. Tortas
2. Cupcakes
3. Galletas
4. Browns
5. Pasteles
6. Cheesecakes
7. Bebidas
8. Postres
9. Panadería
10. Especiales

#### Barrios (10 registros)
- Laureles, Estadio, La Castellana, Calasanz (Comuna 11)
- La América, San Javier, El Poblado, Llanaditas (Comuna 12)
- Centro (Comuna 1), Belén (Comuna 10)

#### Usuario Administrador
- Email: admin@pastisserie.com
- Contraseña: Admin123!@# (hasheada con BCrypt)
- Rol: Administrador

### 6.2 Ejecutar Seed

El seed se puede ejecutar de varias formas:

1. **Automático**: Agregar en Program.cs
2. **Manual**: INSERT SQL directo
3. **Herramienta**: dotnet ef seed

---

## 7. Configuración por Entorno

### 7.1 Cadenas de Conexión

```json
// Development (appsettings.Development.json)
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=PastisserieDB;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}

// Staging (appsettings.Staging.json)
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=STAGING_SERVER;Database=PastisserieStaging;User Id=staging_user;Password=***;TrustServerCertificate=true;"
  }
}

// Production (appsettings.Production.json)
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=PROD_SERVER;Database=PastisserieDB;User Id=prod_user;Password=***;Encrypt=true;TrustServerCertificate=false;"
  }
}
```

### 7.2 Variables de Entorno

```bash
# Sobrescribir conexión
export ConnectionStrings__DefaultConnection="Server=myserver;Database=mydb;..."

# Entorno
export ASPNETCORE_ENVIRONMENT=Development
```

---

## 8. Buenas Prácticas

### 8.1 Migraciones en Equipo

1. **No modificar migraciones compartidas**: Una vez comprometida (commiteada), no modificar
2. **Pull antes de crear**: Siempre hacer pull antes de crear nueva migración
3. **Code review**: Revisar migraciones en PR
4. **Testing**: Probar migraciones en ambiente de testing antes de producción

### 8.2 Nomenclatura

- Usar nombres descriptivos: `AddUserRolesTable`, `CreateProductsIndex`
- Formato: `<Fecha>_<Nombre>.cs`
- Ejemplo: `20260223022219_InitialCreate.cs`

### 8.3 Producción

1. **Nunca ejecutar `dotnet ef database update` directamente en producción**
2. **Generar script SQL**: `dotnet ef migrations script`
3. **Revisar script**: Verificar que no hay operaciones peligrosas
4. **Backup**: Siempre hacer backup antes de aplicar
5. **Ventana de mantenimiento**: Aplicar en horario de baja carga

---

## 9. Archivos Generados

```
Pastisserie.Infrastructure/
├── Migrations/
│   ├── 20260223022219_InitialCreate.cs           # Migración principal
│   ├── 20260223022219_InitialCreate.Designer.cs  # Metadatos
│   ├── PastisserieDbContextModelSnapshot.cs      # Snapshot del modelo
│   ├── MIGRATIONS_PLACEMENT.md                   # Justificación técnica
│   └── DBCONTEXT_CONFIGURATION.md                # Configuración de BD
├── Seeding/
│   └── DataSeeder.cs                             # Sistema de Seed
├── DesignTimePastisserieDbContextFactory.cs      # Factory para diseño
└── Persistence/
    └── PastisserieDbContext.cs                   # DbContext
```

---

## 10. Troubleshooting

### Error: "Unable to resolve service"
- Verificar que `Microsoft.EntityFrameworkCore.Design` esté instalado en el proyecto API

### Error: "Cannot insert duplicate key"
- Ya existe el dato, el seed es idempotente (verificar antes de insertar)

### Error: "The database cannot be found"
- Crear la base de datos primero: `dotnet ef database update`

### Migration aplicada pero tabla no existe
- Verificar que la migración esté en `__EFMigrationsHistory`
- Si no está, insertar manualmente el registro de la migración
