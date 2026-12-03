# ЛР4: перегляд обладнання за ідентифікатором (EPC-35)

Story: https://ta43-2026-team-1-kpi.atlassian.net/browse/EPC-35

## Реалізація

`GET /api/equipment/{id}`:

| Запит | Відповідь |
|-------|-----------|
| існуючий GUID | 200 + `EquipmentDto` |
| відсутній GUID | 404 + `ProblemDetails` (`status: 404`) |
| `Guid.Empty` | 404 + `ProblemDetails` (`status: 404`) |
| некоректний GUID | 400 (model binding) |

Зміни: `IEquipmentRepository.GetByIdAsync`, реалізація в `EquipmentRepository`
(`AsNoTracking`), дія в `EquipmentController`, опис в OpenAPI
(`EquipmentOpenApiDocumentTransformer`), приклади в `EquipmentMonitoring.API.http`.
Список та фільтрація за статусом не змінювалися.

## Тести

- Unit: `EquipmentControllerTests` (200, 404, `Guid.Empty`).
- Репозиторій (SQLite): `EquipmentRepositoryTests`.
- HTTP + PostgreSQL через Testcontainers: `PostgresHttpTests` (200, 404, `Guid.Empty`, 400).

Фактичний результат локального запуску: `dotnet test` — 379 пройдено, 0 провалено,
0 пропущено. `dotnet build` (Release) — 0 помилок. `docker build` — успішно.
`git diff --check` — без зауважень.

## CI

Для PR виконуються build, тести та Docker build без публікації. Job `publish`
(образ `ghcr.io/ta43-2026-team-1-kpi/equipmentmonitoring`, теги `latest` і SHA)
налаштований лише для push у `master` після успішних `test`, `image`, `stack`.
Публікація ще не виконувалась: вона можлива лише після merge.
