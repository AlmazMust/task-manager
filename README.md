# Менеджер задач

Веб-приложение для создания, редактирования и отслеживания личных задач.

## Стек

- **Клиент:** HTML, CSS, Vanilla JavaScript
- **Сервер:** C# / ASP.NET Core 9 Web API
- **БД:** SQLite (`Microsoft.Data.Sqlite`)
- **API-документация:** Swagger (Swashbuckle.AspNetCore)

## Функциональность

- Список задач с фильтрацией по статусу и приоритету
- Поиск по названию (регистронезависимый)
- Создание задачи (название, описание, срок, приоритет, статус)
- Редактирование задачи
- Удаление с подтверждением
- Статусы: «Новая», «В работе», «Выполнена»
- Приоритеты: «Низкий», «Средний», «Высокий»
- Валидация обязательных полей и даты на клиенте и сервере
- Подсветка просроченных задач

## Установка и запуск

### Требования
- .NET 9 SDK
- SQLite (или встроенный в `Microsoft.Data.Sqlite`)

### Шаги

```bash
git clone <repo-url>
cd TaskManager

# Создать БД
sqlite3 tasks.db < schema.sql

# Запустить
dotnet run
```

Приложение: `http://localhost:5045/`
Swagger: `http://localhost:5045/swagger`

## Структура БД

Таблица `tasks`:
| Поле | Тип | Описание |
|---|---|---|
| id | INTEGER PK | идентификатор |
| title | TEXT NOT NULL | название (1–200) |
| description | TEXT | описание (до 1000) |
| due_date | TEXT NOT NULL | срок (ISO `YYYY-MM-DD`) |
| priority | TEXT NOT NULL | `Low` / `Medium` / `High` |
| status | TEXT NOT NULL | `New` / `InProgress` / `Done` |
| created_at | TEXT NOT NULL | ISO 8601 UTC |
| updated_at | TEXT NOT NULL | ISO 8601 UTC |

Скрипт: [`schema.sql`](schema.sql).

## API

Базовый URL: `http://localhost:5045/api/tasks`

### `GET /api/tasks`

Список задач с фильтрацией.

**Query-параметры** (все опциональны):
- `status` — `New` | `InProgress` | `Done`
- `priority` — `Low` | `Medium` | `High`
- `search` — подстрока названия (регистронезависимо)

**Пример:**
```
GET /api/tasks?status=InProgress&priority=High&search=отчёт
```

**Ответ `200`:**
```json
[
  {
    "id": 1,
    "title": "Написать отчёт",
    "description": "Скриншоты + вопросы",
    "dueDate": "2026-12-10",
    "priority": "High",
    "status": "InProgress",
    "createdAt": "2026-12-06T14:13:34",
    "updatedAt": "2026-12-06T14:13:34"
  }
]
```

**Ошибка `400`** — невалидный `status`/`priority`.

### `GET /api/tasks/{id}`

**Ответ `200`** — задача. **`404`** — не найдена.

### `POST /api/tasks`

**Тело:**
```json
{
  "title": "Купить продукты",
  "description": "Молоко, хлеб",
  "dueDate": "2026-12-07",
  "priority": "Medium",
  "status": "New"
}
```

**Ответ `201`** — созданная задача, заголовок `Location: /api/tasks/2`.

**Ошибка `400`** — невалидные поля (пустой `title`, отсутствует `dueDate`, неверный enum).

### `PUT /api/tasks/{id}`

**Тело** — то же, что у `POST`.

**Ответ `204`** — обновлено. **`404`** — не найдена. **`400`** — невалидные поля.

### `DELETE /api/tasks/{id}`

**Ответ `204`** — удалено. **`404`** — не найдена.

## Переменные окружения

Пароли и ключи не хранятся в репозитории. Строка подключения — через `appsettings.json` (относительный путь `Data Source=tasks.db`).