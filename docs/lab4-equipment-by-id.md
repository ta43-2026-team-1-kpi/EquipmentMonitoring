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

dotnet test` — 380 пройдено, 0 провалено,
0 пропущено (включно з `EquipmentByIdOpenApiTests`, що перевіряє типізовані
`application/problem+json` відповіді 400/404 в OpenAPI).
`git diff --check` — без зауважень.

## CI

Для PR виконуються build, тести та Docker build без публікації. Job `publish`
(образ `ghcr.io/ta43-2026-team-1-kpi/equipmentmonitoring`, теги `latest` і SHA)
налаштований лише для push у `master` після успішних `test`, `image`, `stack`.
Публікація ще не виконувалась: вона можлива лише після merge.

Docker-actions у job `publish` закріплені на commit SHA, отриманих з тегів
офіційних репозиторіїв `docker/*` (v3, v3, v5, v6).

## Інструкція перед і після merge

- Jira та GitHub доступні через MCP-інтеграції IDE; токени й секрети в
  репозиторій, документацію чи PR не записуються.
- PR: https://github.com/ta43-2026-team-1-kpi/EquipmentMonitoring/pull/12
  (Copilot Review читається на самому PR, вкладка Files changed / Conversation).
- Після ручного merge у `master` перевірити, що job `publish` завершився
  успішно, а у Packages репозиторію з'явився образ
  `ghcr.io/ta43-2026-team-1-kpi/equipmentmonitoring` з тегами `latest` і SHA.
  До цього публікацію виконаною вважати не можна.
