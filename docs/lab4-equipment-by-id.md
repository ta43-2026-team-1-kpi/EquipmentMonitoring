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

`dotnet test` — 380 пройдено, 0 провалено, 0 пропущено.
`EquipmentByIdOpenApiTests` перевіряє схеми через `$ref`: 200 — `EquipmentDto`,
400 — `ValidationProblemDetails` з властивістю `errors`, 404 — `ProblemDetails`
(400/404 — `application/problem+json`).
`git diff --check` — без зауважень.

## CI

Для PR виконуються build, тести, збірка й сканування образу без публікації.

Job `image` збирає образ, сканує його Trivy і передає саме цей образ артефактом
`scanned-api-image`. Job `publish` завантажує артефакт, виконує `docker load`,
теґує `latest` і SHA коміту та публікує цей самий образ без повторної збірки.
Job виконується лише для push у `master` після успішних `test`, `image`, `stack`
і має мінімальні права (`contents: read`, `packages: write`).

Результат після merge (PR #12, merge SHA `f4946b086b3a74970f95518c2eabee933d2c971d`):
- CI run 47128118458 завершився успішно, включно з `Publish image to GHCR`:
  https://github.com/ta43-2026-team-1-kpi/EquipmentMonitoring/actions/runs/47128118458
- Образ `ghcr.io/ta43-2026-team-1-kpi/equipmentmonitoring`, теги `latest` і SHA коміту.
- `docker pull` за тегом SHA виконано без авторизації; digest
  `sha256:30fde16ea27d0eb92bc7a8fa8c5ccffd8b1849c5231a3a66743b685dbfdbe619`
  (такий самий у `latest`). Образ не запускався.

Дія входу до GHCR та дії передавання scanned-api-image між jobs закріплені на commit SHA.

## Процес

- Jira та GitHub доступні через MCP-інтеграції IDE; токени й секрети в
  репозиторій, документацію чи PR не записуються.
- PR #12: https://github.com/ta43-2026-team-1-kpi/EquipmentMonitoring/pull/12
  (злитий вручну; Copilot Review читається на самому PR).

## Ручна перевірка (API запущено, `<port>` — порт API)

1. 200: `GET http://localhost:<port>/api/equipment/{id}` з ID існуючого обладнання
   (береться з `POST /api/equipment` або `GET /api/equipment`).
2. 404: `GET /api/equipment/{новий випадковий GUID}` — `ProblemDetails`, `status: 404`.
3. 400: `GET /api/equipment/not-a-guid` — `ValidationProblemDetails`.
4. `Guid.Empty`: `GET /api/equipment/00000000-0000-0000-0000-000000000000` — 404.
5. `GET /api/equipment` до і після кроків 1–4 повертає той самий список.
