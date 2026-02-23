# Explicación Conceptual: Add-Migration vs Update-Database

## 1. Diferencia Fundamental

### Add-Migration

**¿Qué hace?**
- Genera un archivo C# con código de migración
- Compara el modelo de EF Core (clases entities) con la instantánea actual
- Crea operaciones SQL (CREATE TABLE, ALTER COLUMN, etc.)
- **No modifica la base de datos**

**Cuándo usarlo:**
- Cuando modificas tus entidades (agregar/clases, propiedades, relaciones)
- Cuando necesitas versionar los cambios de esquema
- Antes de aplicar cambios a cualquier ambiente

**Ejemplo:**
```powershell
# Crear migración para agregar una nueva tabla
dotnet ef migrations add AddProductsTable -p Pastisserie.Infrastructure -s Pastisserie.API

# Resultado: Se crea un archivo .cs en la carpeta Migrations
```

**Archivos generados:**
1. `<Timestamp>_AddProductsTable.cs` - Código de migración (Up/Down)
2. `<Timestamp>_AddProductsTable.Designer.cs` - Metadatos

### Update-Database

**¿Qué hace?**
- Aplica las migraciones pendientes a la base de datos
- Ejecuta el código SQL generado por Add-Migration
- Actualiza la tabla `__EFMigrationsHistory`
- **Modifica la base de datos**

**Cuándo usarlo:**
- Para aplicar cambios de esquema a Desarrollo, Staging o Producción
- Para sincronizar la BD con el código
- Después de Add-Migration

**Ejemplo:**
```powershell
# Aplicar todas las migraciones pendientes
dotnet ef database update -p Pastisserie.Infrastructure -s Pastisserie.API

# Aplicar una migración específica
dotnet ef database update 20260223022219_InitialCreate -p Pastisserie.Infrastructure -s Pastisserie.API
```

---

## 2. Riesgos en Producción

### 2.1 Modificar Migraciones Ya Aplicadas

⚠️ **NUNCA HACER ESTO EN PRODUCCIÓN**

Si modificas una migración que ya está aplicada:
- La base de datos y el código quedan desincronizados
- `dotnet ef database update` puede fallar o corruptear datos
- El historial de migraciones pierde integridad

**Escenario de riesgo:**
```csharp
// Migrations/20260223022219_InitialCreate.cs (YA APLICADA)
migrationBuilder.CreateTable("Users", ...);

// ❌ NO HAGAS ESTO - Peligroso
migrationBuilder.DropTable("Users", ...);
```

**Solución correcta:**
```csharp
// Nueva migración
dotnet ef migrations add RemoveUsersTable -p Pastisserie.Infrastructure -s Pastisserie.API
```

### 2.2 Pérdida de Datos

**Operaciones peligrosas:**
- `DropTable` - Elimina tabla completa
- `DropColumn` - Elimina columna con datos
- `AlterColumn` (reducir tamaño) - Trunca datos
- `DropIndex` (único) - Permite duplicados

**Prevención:**
1. Siempre hacer backup antes de migraciones en producción
2. Generar script SQL y revisar: `dotnet ef migrations script`
3. Probar en ambiente de staging primero
4. Usar ventana de mantenimiento

### 2.3 Rollback en Producción

**Comando para revertir:**
```powershell
# Revertir a una migración específica
dotnet ef database update <MigrationAnterior> -p Pastisserie.Infrastructure -s Pastisserie.API
```

**Problemas comunes:**
- Datos insertados después de la migración se pierden
- FK constraints pueden fallar
- Restaurar backup puede ser necesario

**Estrategia segura:**
1. Backup de BD
2. Probar rollback en staging
3. Documentar el rollback
4. Comunicar al equipo

---

## 3. Buenas Prácticas en Equipo

### 3.1 Flujo de Trabajo

```
1. Desarrollador A: Modifica entidad (agrega campo)
2. Desarrollador A: dotnet ef migrations add AddField
3. Desarrollador A: Commit + Push
4. Desarrollador B: Pull
5. Desarrollador B: dotnet ef database update
6. Code Review: Revisa la migración
7. CI/CD: Aplica en testing -> staging -> producción
```

### 3.2 Code Review de Migraciones

**Revisar:**
- ¿El nombre es descriptivo?
- ¿Las operaciones son seguras?
- ¿Hay datos que se perderán?
- ¿Las FK están correctas?
- ¿Los índices son necesarios?

### 3.3 Branching Strategy

**Git Flow recomendado:**
```
main
  ├── develop
  │     ├── feature/nueva-tabla
  │     │     └── migrations/...
  │     └── hotfix/correccion
  │           └── migrations/...
  └── release/v1.0
```

**Reglas:**
1. Cada feature branch puede tener sus migraciones
2. Mergear a develop solo con migraciones listas
3. Nunca modificar migraciones de otros sin consenso

### 3.4 Deployment

**Pipeline recomendado:**
```
1. Build
2. Test (usa migrations en BD de test)
3. Generate Script (dotnet ef migrations script)
4. Code Review del script
5. Staging (apply script)
6. Production (apply script con aprobación)
```

**Producción - Script SQL:**
```powershell
# Generar script idempotente
dotnet ef migrations script -p Pastisserie.Infrastructure -s Pastisserie.API -o deploy.sql --idempotent

# El script incluye checks para no aplicar dos veces
```

---

## 4. Comandos Útiles

```powershell
# Ver estado
dotnet ef migrations list -p Pastisserie.Infrastructure -s Pastisserie.API

# Generar script
dotnet ef migrations script -p Pastisserie.Infrastructure -s Pastisserie.API -o script.sql

# Scaffold (generar entidades desde BD existente)
dotnet ef dbcontext scaffold "ConnectionString" Microsoft.EntityFrameworkCore.SqlServer -o Entities

# Eliminar última migración (si no aplicada)
dotnet ef migrations remove -p Pastisserie.Infrastructure -s Pastisserie.API

# Debug de migraciones
dotnet ef migrations list --verbose
```

---

## 5. Errores Comunes

| Error | Causa | Solución |
|-------|-------|----------|
| "Migration already applied" | La migración ya está en BD | No aplicar de nuevo |
| "Unable to resolve service" | Falta Microsoft.EntityFrameworkCore.Design | Instalar paquete |
| "Database already exists" | BD ya creada | Usar --force o verificar conexión |
| "FK constraint failed" | Datos huérfanos | Limpiar datos primero |
| "Column already exists" | Migración duplicada | Verificar historial |

---

## 6. Resumen

| Comando | Efecto en BD | Uso |
|---------|--------------|-----|
| Add-Migration | ❌ Ninguno | Generar código |
| Update-Database | ✅ Aplica cambios | Desarrollo |
| Update-Database <Migración> | ✅ Aplica/hace rollback | Rollback |
| Migrations Script | ❌ Ninguno | Produccción |

**Regla de oro:**
> Add-Migration = "Voy a cambiar el código"  
> Update-Database = "Voy a cambiar la base de datos"
