<!-- SPECKIT START -->
For additional context about technologies to be used, project structure,
shell commands, and other important information, read the current plan:

**Plan vigente**: `specs/004-columns-crud/plan.md`
(HU-003 Gestión de Columnas - CRUD API)

Artefactos de apoyo del mismo directorio:
- `spec.md` — requisitos, historias de usuario (5 user stories P1), criterios de aceptación, clarificaciones
- `research.md` — decisiones tecnológicas (FluentValidation, IMemoryCache 24h, repositorio ports, validación async)
- `data-model.md` — entidad Columna, validaciones, relaciones con Proyecto/Tarea, mapeo Fluent API (Database First)
- `contracts/column-crud-api.md` — especificación OpenAPI de los 4 endpoints REST (POST, GET, PUT, DELETE) con ejemplos
- `quickstart.md` — 11 escenarios de validación ejecutables (happy path, idempotencia, edge cases, error handling)
- `checklists/requirements.md` — validación de calidad de especificación (35/35 items PASS)

**Reglas vinculantes**: `.specify/memory/constitution.md` v3.0.0. Prevalece sobre cualquier otra
convencion. Recordatorio de tres articulos que condicionan cada tarea: TDD obligatorio con nombres
Gherkin y bloques AAA (Principio II), autenticacion JWT reincorporada solo como validacion —
sin endpoint de login (Principio V, enmienda v3.0.0), y prohibicion absoluta de ejecutar comandos
git — los mensajes de commit se entregan redactados para que la persona los ejecute (Principio VIII).
<!-- SPECKIT END -->
