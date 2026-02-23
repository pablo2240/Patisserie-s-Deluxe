# Migrations en Arquitectura Limpia - Justificación Técnica

## Ubicación de las Migraciones: Capa Infrastructure

### ¿Por qué las migraciones deben vivir exclusivamente en Infrastructure?

Las migraciones de Entity Framework Core **deben ubicarse en la capa Infrastructure** y nunca en Domain o Application por las siguientes razones técnicas fundamentales:

---

## 1. Separation of Concerns (Separación de Responsabilidades)

### Capa Domain (Núcleo del negocio)
- **Responsabilidad**: Define entidades, reglas de negocio y value objects puros
- **Principio**: No debe tener dependencias externas ( Frameworks, BD, etc.)
- **¿Por qué NO aquí?**: 
  - Las migraciones son código de infraestructura, no reglas de negocio
  - Domain debe ser independiente de cómo se persiste la información
  - Introducir migraciones en Domain crea acoplamiento con EF Core

### Capa Application (Casos de uso)
- **Responsabilidad**: Orquestar casos de uso, usar servicios del dominio
- **Principio**: Coordina pero no implementa detalles técnicos
- **¿Por qué NO aquí?**
  - Las migraciones no son casos de uso
  - Application no debe conocer la implementación de persistencia

### Capa Infrastructure (Implementaciones técnicas)
- **Responsabilidad**: Acceso a datos, servicios externos, implementaciones concretas
- **Principio**: Todo lo que sea teknischem implementacíon va aquí
- **¿Por qué AQUÍ?**
  - Las migraciones son código de acceso a datos
  - EF Core es una herramienta de infraestructura
  - La base de datos es un detalle de implementación

---

## 2. Principio de Dependencia Unidireccional (Directed Acyclic Graph)

En arquitectura limpia, las dependencias fluyen en una sola dirección:

```
Presentation → Application → Domain ← Infrastructure
                         ↑__________|
```

### Dependencias del proyecto:
- **Domain** ← No depende de nadie (core puro)
- **Application** ← Depende de Domain
- **Infrastructure** ← Depende de Domain y Application
- **Presentation** ← Depende de Application

### Implicaciones para migraciones:
- Si las migraciones estuvieran en Domain, Domain dependería de EF Core (violación)
- Si las migraciones estuvieran en Application, se mezclarían casos de uso con infraestructura
- **Infrastructure** es el único proyecto que correctamente puede depender de EF Core

---

## 3. Mantenibilidad y Evolución

### Ventajas de tener migraciones en Infrastructure:

1. **Aislamiento de cambios de infraestructura**
   - Si cambia el ORM o la base de datos, solo se modifica Infrastructure
   - Domain y Application permanecen intactos

2. **Versionamiento independiente**
   - Las migraciones pueden versionarse junto con los cambios de BD
   - No afecta el versionamiento del dominio

3. **Facilidad de refactoring**
   - Migrar de EF Core a Dapper solo requiere cambios en Infrastructure
   - Las entidades del dominio no necesitan modificarse

4. **Testing separado**
   - Los tests de dominio no necesitan base de datos
   - Los tests de infraestructura pueden usar bases de datos de prueba

---

## 4. Consecuencias de放置 Migraciones en el Lugar Incorrecto

### Si se ponen en Domain:
- ❌ Domain依赖于EntityFrameworkCore
- ❌ No se puede usar Domain en aplicaciones sin EF Core
- ❌ Dificulta el testing unitario
- ❌ Viola el principio de inversión de dependencias

### Si seponen en Application:
- ❌ Mezcla lógica de aplicación con detalles de infraestructura
- ❌ Difícil mantener migraciones si cambia el ORM
- ❌ Acoplamiento innecesario

### En Infrastructure (Correcto):
- ✅ Cumplimiento estricto de arquitectura limpia
- ✅ Máxima flexibilidad y mantenibilidad
- ✅ Fácil reemplazo de tecnologías de acceso a datos
- ✅ Testing limpio y separado

---

## 5. Comando para Generar Migraciones

Para generar migraciones en el proyecto Infrastructure:

```powershell
# Desde la raíz del proyecto
dotnet ef migrations add InitialCreate --project Pastisserie.Infrastructure --startup-project Pastisserie.API

# O alternativamente desde el directorio raíz
dotnet ef migrations add InitialCreate -p Pastisserie.Infrastructure -s Pastisserie.API
```

Esto creará la carpeta `Pastisserie.Infrastructure/Migrations/` con los archivos de migración.

---

## 6. Estructura de Archivos Generados

```
Pastisserie.Infrastructure/
├── Migrations/
│   ├── 20240201000000_InitialCreate.cs      # Migration principal
│   ├── 20240201000000_InitialCreate.Design.cs  # Diseño (metadatos)
│   └── PastisserieDbContextModelSnapshot.cs # Snapshot del modelo
├── Persistence/
│   └── PastisserieDbContext.cs
├── Configurations/
│   └── [EntityConfigurations]
└── ...
```

---

## Conclusión

Las migraciones pertenecen exclusivamente a la capa **Infrastructure** porque:

1. Son **código de infraestructura**, no lógica de negocio
2. Mantienen el **principio de dependencia unidireccional**
3. Respetan **Separation of Concerns**
4. Facilitan el **mantenimiento y evolución** del sistema
5. Permiten **testing limpio** y separable

Esta separación es fundamental para una arquitectura limpia y profesional que soporte evolución a largo plazo.
