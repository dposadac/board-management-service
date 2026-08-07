# FlowBoard — Backend

Backend del tablero Kanban FlowBoard. .NET 8, C#, PostgreSQL y EF Core sobre arquitectura
hexagonal (puertos y adaptadores).

Estado actual: **HU-000, línea base técnica**. El esqueleto está operativo y verificable, con
autenticación funcional. Proyectos, columnas y tareas llegan en historias posteriores.

## Arranque rápido

```bash
docker compose up
```

Eso levanta PostgreSQL y la API, aplica las migraciones y deja el servicio escuchando en
`http://localhost:8080`. No hay que editar ningún archivo antes.

- Swagger: <http://localhost:8080/swagger>
- Canal de tiempo real: `ws://localhost:8080/hubs/board`

## Credenciales de desarrollo

Son de demostración, no secretos de producción. Las siembra la migración `SeedInitialUsers`.

| Correo | Contraseña | Nombre |
|---|---|---|
| `admin@flowboard.com` | `Admin123!` | Administrador |
| `user@flowboard.com` | `User123!` | Usuario Demo |

Ninguno tiene rol asignado: esta historia no introduce autorización.

```bash
curl -X POST http://localhost:8080/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@flowboard.com","password":"Admin123!"}'
```

Devuelve un token válido durante 8 horas. No hay mecanismo de renovación: al expirar, se
vuelve a iniciar sesión.

## ⚠️ El pepper es inmutable una vez sembrado

La migración `SeedInitialUsers` embebe hashes **precomputados** con
`HASHING__PEPPER=pepper-de-desarrollo-flowboard`. Es lo que la hace reproducible en cualquier
máquina.

**Cambiar el pepper después de aplicar la migración impide autenticarse a ambos usuarios
precargados.** El síntoma engaña: credenciales correctas devolviendo 401 sistemáticamente.

Si necesitas rotarlo:

```bash
docker compose down -v   # borra el volumen
# recalcula los hashes con el nuevo pepper y crea una nueva migración de semilla
```

Es consecuencia directa de combinar «semilla reproducible» con «pepper configurable». Está
documentado, no es un defecto.

## Estructura

```text
src/
├── Kanban.Domain/          # Entidades, objetos de valor y puertos. Sin dependencias externas
├── Kanban.Application/     # Casos de uso y DTOs. Solo depende de Domain
├── Kanban.Infrastructure/  # Persistencia, autenticación y tiempo real
└── Kanban.Api/             # Controllers y raíz de composición

tests/
├── Kanban.Domain.Tests/
├── Kanban.Application.Tests/
└── Kanban.Infrastructure.Tests/
```

La dirección de referencias es **Api → Infrastructure → Application → Domain** y la protege
una prueba automatizada (`DependencyDirectionTests`), no la revisión manual. Si alguien
añade EF Core o ASP.NET a `Kanban.Domain`, la suite se pone en rojo.

## Desarrollo local sin contenedores

```bash
cp .env.example .env      # rellena los valores
dotnet build              # falla ante cualquier violación de estilo, no advierte
dotnet test               # 20 pruebas
dotnet run --project src/Kanban.Api
```

Migraciones:

```bash
dotnet ef migrations add NombreEnImperativo -p src/Kanban.Infrastructure -s src/Kanban.Api -o Persistence/Migrations
dotnet ef migrations script -p src/Kanban.Infrastructure -s src/Kanban.Api   # revisar SIEMPRE antes de aplicar
```

## Convenciones

Las reglas vinculantes están en `.specify/memory/constitution.md`. Las dos que más afectan al
día a día:

- **TDD obligatorio**: primero la prueba que falla, con nombre Given-When-Then en inglés y
  bloques `// Arrange`, `// Act`, `// Assert`.
- **El estilo rompe el build**: `TreatWarningsAsErrors` con StyleCop. No es una advertencia
  que se pueda ignorar.

Código en inglés, documentación en español.

## Documentación de la historia

`specs/001-backend-hexagonal-baseline/` contiene la especificación, el plan, las 13 decisiones
técnicas con sus alternativas descartadas, el modelo de datos, los contratos de API y la guía
de validación ejecutable.
