# Сервис для управления мероприятиями - EventManagementApi

REST API для управления событиями (создание, чтение, обновление, удаление).
Реализован на **ASP.NET Core 10** с in-memory хранилищем (имитация БД), Swagger/OpenAPI
и валидацией входных моделей.

## Запуск

Из корня репозитория:

```bash

# собрать
dotnet build

# запустить
dotnet run --project EventManagementApi --launch-profile http
```

Или из IDE: открыть `EventManagementApi.slnx`, выбрать профиль `https` и нажать **F5**.

---

## Swagger UI

В режиме `Development` доступен Swagger:

- Swagger UI: **http://localhost:5295/swagger**
- OpenAPI JSON: **http://localhost:5295/swagger/v1/swagger.json**

---

## Модели

### `Event` (ответ)

| Поле | Тип | Обязательное | Описание |
|---|---|---|---|
| `id` | `int` | да | Идентификатор события |
| `title` | `string` | да | Название события |
| `description` | `string?` | нет | Описание |
| `startAt` | `DateTime` (UTC) | да | Дата и время начала |
| `endAt` | `DateTime` (UTC) | да | Дата и время окончания |


### `EventDto` (запрос, POST/PUT)

| Поле | Тип | Обязательное | Ограничения |
|---|---|---|---|
| `title` | `string` | да | не пустая строка |
| `description` | `string?` | нет | — |
| `startAt` | `DateTimeOffset` | да | в формате ISO 8601 с указанием смещения от UTC. Если смещение не указано, подставляется смещение сервера |
| `endAt` | `DateTimeOffset` | да | в формате ISO 8601 с указанием смещения от UTC, **позже** `startAt`. Если смещение не указано, подставляется смещение сервера |

---

## API

Базовый путь: `/events`. Все ответы API возвращаются в едином формате.
В ответах с ошибкой (`success: false`) поле `data` отсуствует.

Успешный ответ:

```json
{
  "success": true,
  "dateTime": "2026-11-30T12:00:00Z",
  "message": "OK",
  "data": { ... }
}
```
Ответ с ошибкой:
```json
{
  "success": false,
  "dateTime": "2026-11-30T12:00:00Z",
  "message": "Текст ошибки"
}
```


### GET /events

Получить список всех событий.

**Запрос**

```bash
curl http://localhost:5295/events
```

**Ответ `200 OK`**

```json
{
  "success": true,
  "dateTime": "2026-11-30T12:00:00Z",
  "message": "OK",
  "data": [
    {
      "id": 1,
      "title": "Ежегодная конференция .NET",
      "description": "Продвинутая разработка на C# и .NET",
      "startAt": "2026-11-25T10:00:00Z",
      "endAt": "2026-11-26T18:00:00Z"
    },
    {
      "id": 2,
      "title": "Хакатон по микросервисам",
      "description": null,
      "startAt": "2026-11-25T10:00:00Z",
      "endAt": "2026-11-26T18:00:00Z"
    }
  ]
}
```

---

### GET /events/{id}

Получить событие по идентификатору.

**Параметры пути**

| Имя | Тип | Описание |
|---|---|---|
| `id` | `int` | Идентификатор события |

**Запрос**

```bash
curl http://localhost:5295/events/1
```

**Ответ `200 OK`** — объект `Event`.

**Ответ `404 Not Found`** — событие с таким `id` не найдено.

---

### POST /events

Создать новое событие. `id` генерируется сервером.

**Тело запроса** — `EventDto`.

**Запрос**

```bash
curl -X POST http://localhost:5295/events \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Митинг по C# 13",
    "description": "Новинки языка",
    "startAt": "2026-12-10T10:00:00Z",
    "endAt": "2026-12-10T12:00:00Z"
  }'
```

**Ответ `201 Created`**

Заголовок `Location: /events/{newId}`, тело — созданный `Event` в поле data.

**Ответ `400 Bad Request`** — ошибка валидации. Поле success: false, в message перечислены ошибки.

---

### PUT /events/{id}

Полностью обновить существующее событие. Все поля `EventDto` обязательны.

**Параметры пути**

| Имя | Тип | Описание |
|---|---|---|
| `id` | `int` | Идентификатор события |

**Тело запроса** — `EventDto`.

**Запрос**

```bash
curl -X PUT http://localhost:5295/events/1 \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Ежегодная конференция .NET (обновлено)",
    "description": "Новое описание",
    "startAt": "2026-11-25T10:00:00Z",
    "endAt": "2026-11-27T18:00:00Z"
  }'
```

**Ответ `200 OK`** — обновлённый `Event` в поле data.

**Ответ `400 Bad Request`** — ошибка валидации.

**Ответ `404 Not Found`** — событие с таким `id` не найдено.

---

### DELETE /events/{id}

Удалить событие.

**Параметры пути**

| Имя | Тип | Описание |
|---|---|---|
| `id` | `int` | Идентификатор события |

**Запрос**

```bash
curl -X DELETE http://localhost:5295/events/1
```

**Ответ `204 No Content`** — событие удалено, тело пустое.

**Ответ `404 Not Found`** — событие с таким `id` не найдено.

---

## Коды ответов

| Код | Когда возвращается |
|---|---|
| `200 OK` | Успешный `GET`, `PUT` |
| `201 Created` | Успешный `POST` (с заголовком `Location`) |
| `204 No Content` | Успешный `DELETE` |
| `400 Bad Request` | Ошибка валидации тела запроса или некорректный JSON (формат `ApiResult`, без поля `data`) |
| `404 Not Found` | Событие с указанным `id` не найдено |
| `500 Internal Server Error` | Необработанное исключение |

---

## Валидация

Валидация выполняется автоматически благодаря [ApiController] + DataAnnotations + IValidatableObject на EventDto. 
При ошибке возвращается `400 Bad Request` в едином формате `ApiResult`:`success: false`, описание ошибок в `message`, поле `data` отсутствует.

Проверяемые правила:

1. `title` — обязательное, не пустая строка (`[Required]`).
2. `startAt` — обязательное (`[Required]`), в формате ISO 8601 с указанием смещения от UTC. Если смещение не указано, подставляется смещение сервера.
3. `endAt` — обязательное (`[Required]`), в формате ISO 8601 с указанием смещения от UTC. Если смещение не указано, подставляется смещение сервера.
4. `endAt` > `startAt` — кросс-полевая проверка в `EventDto.Validate`.

---

## Структура проекта

Слои:

- **Controllers** — HTTP-слой: маршрутизация, коды ответов, единый формат ответа `ApiResult`.
- **Application.Services** — бизнес-логика, работа с хранилищем.
- **Models** — доменные модели и DTO.

---
