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

### PaginatedResult<T> (ответ с пагинацией)

|Поле| Тип | Описание |
|---|---|---|
|`items`|`T[]`|Элементы текущей страницы
|`currentPage`|`int`|Номер текущей страницы
|`pageSize`|`int`|Размер страницы
|`totalPages`|`int`|Общее количество страниц
|`totalItems`|`int`|Общее количество элементов (после фильтрации)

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
Ошибки возвращаются в формате ProblemDetails (RFC 7807)
- 400 Bad Request — ValidationProblemDetails с полем errors (ошибки валидации по полям);
- 404 Not Found / 500 Internal Server Error — ProblemDetails с полем detail.

Для всех ошибок Content-Type: application/problem+json.
Поле traceId — расширение (для отладки, ссылка на запись в логах).

**Пример `400 Bad Request` (валидация модели)**:

```json
{
  "title": "Bad Request",
  "status": 400,
  "detail": "Ошибка валидации запроса",
  "instance": "/events",
  "errors": {
    "Title": [
      "Название обязательно для заполнения"
    ]
  },
  "traceId": "0HNR35PT56DEN:00000011"
}
```

**Пример `404 Not Found`**:
```json
{
  "title": "Not Found",
  "status": 404,
  "detail": "Событие с Id 45 не найдено",
  "instance": "/events/45",
  "traceId": "0HNR35TPRK565:00000011"
}
```


### GET /events

Получить список всех событий с фильтрацией и пагинацией.

**Query-параметры**

| Имя | Тип | Обязательный | По умолчанию | Описание |
|---|---|---|---|---|
| `title`	| `string`	| нет	| —	| Поиск по названию: частичное совпадение, без учёта регистра
| `from`	| `DateTime (ISO 8601)`	| нет	| —	| Вернуть события, которые начинаются не раньше указанной даты (startAt >= from)
| `to`	| `DateTime (ISO 8601)`	| нет	| —	| Вернуть события, которые заканчиваются не позже указанной даты (endAt <= to)
| `page`	| `int`	| нет	| 1	| Номер страницы (>= 1)
| `pageSize`	| `int`	| нет	| 10	| Количество событий на странице (1..100)

**Правила**

- Фильтры применяются только тогда, когда соответствующие параметры переданы
- Если передано несколько фильтров, они работают совместно
- Если фильтры не переданы — возвращаются все события (с учётом пагинации)
- from/to принимаются в формате ISO 8601 (например, 2026-12-10T10:00:00Z)
- Результат сортируется по startAt по убыванию, чтобы пагинация была детерминированной
- pageSize ограничен сверху значением 100

**Запрос с фильтром по title**

```bash
curl https://localhost:7295/events?title=ХАКАТОН
```

**Ответ `200 OK`**

```json
{
  "data": {
    "items": [
      {
        "id": 2,
        "title": "Хакатон по микросервисам",
        "description": null,
        "startAt": "2026-12-21T07:56:53.1592191Z",
        "endAt": "2026-12-22T07:56:53.1592196Z"
      }
    ],
    "currentPage": 1,
    "pageSize": 10,
    "totalPages": 1,
    "totalItems": 1
  },
  "success": true,
  "dateTime": "2026-12-26T07:56:53.2228502Z",
  "message": "OK"
}
```

**Запрос с пагинацией**

```bash
curl https://localhost:7295/events?page=1&pageSize=1 
```

**Ответ `200 OK`**

```json
{
  "data": {
    "items": [
      {
        "id": 1,
        "title": "Ежегодная конференция .NET",
        "description": "Продвинутая разработка на C# и .NET",
        "startAt": "2026-12-23T07:56:53.1588588Z",
        "endAt": "2026-12-24T07:56:53.1589885Z"
      }
    ],
    "currentPage": 1,
    "pageSize": 1,
    "totalPages": 2,
    "totalItems": 2
  },
  "success": true,
  "dateTime": "2026-12-26T07:57:19.3637479Z",
  "message": "OK"
}
```

**Ответ `400 Bad Request` — некорректный формат from/to или page/pageSize вне допустимого диапазона**

```json
{
  "title": "Bad Request",
  "status": 400,
  "detail": "Ошибка валидации запроса",
  "instance": "/events",
  "errors": {
    "from": [
      "The value '500' is not valid for from."
    ]
  },
  "traceId": "0HNR35TPRK565:00000017"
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
| `400 Bad Request` | Ошибка валидации тела запроса, некорректный JSON или некорректные query-параметры (ValidationProblemDetails, errors) |
| `404 Not Found` | Событие с указанным `id` не найдено  (ProblemDetails)|
| `500 Internal Server Error` | Необработанное исключение  (ProblemDetails)|

---

## Валидация

Валидация выполняется на двух уровнях:

1. **Формат (ASP.NET Core)** — [ApiController] + DataAnnotations на EventDto + InvalidModelStateResponseFactory.
Ошибки возвращаются как 400 Bad Request в формате ValidationProblemDetails (errors по полям).

2. **Бизнес-правила (сервис)** — EventService.ValidateDateRange бросает ValidationException с указанием поля;
глобальный middleware (GlobalExceptionHandlingMiddleware) превращает его в 400 Bad Request
в том же формате ValidationProblemDetails (errors по полю).

Проверяемые правила:

1. `title` — обязательное, не пустая строка (`[Required]`).
2. `startAt` — обязательное (`[Required]`), в формате ISO 8601 с указанием смещения от UTC. Если смещение не указано, подставляется смещение сервера.
3. `endAt` — обязательное (`[Required]`), в формате ISO 8601 с указанием смещения от UTC. Если смещение не указано, подставляется смещение сервера.
4. `endAt` > `startAt` — кросс-полевая проверка в `EventService.ValidateDateRange`.
5. `from` / `to` (query, GET /events) — при передаче должны быть корректными датами ISO 8601.
6. `page` (query, GET /events) — целое >= 1; по умолчанию 1.
7. `pageSize` (query, GET /events) — целое в диапазоне 1..100; по умолчанию 10.

Ошибки валидации и бизнес-правил возвращаются в одинаковом формате **ValidationProblemDetails**.

---

## Тесты

Проект **EventManagementApiTests** (xUnit) покрывает основную бизнес-логику EventService:
- создание/получение/обновление/удаление событий, фильтрацию по title/from/to,
- совместную работу фильтров, пагинацию и обработку несуществующих идентификаторов.

Структура тестов — по функциональности:

- EventServiceCrudTests.cs — создание, обновление, удаление;
- EventServiceGetAllTests.cs — список, фильтры, пагинация;
- EventServiceGetByIdTests.cs — получение по id.

**Запуск**

```
# все тесты
dotnet test

# только тесты категории Filter (Trait)
dotnet test --filter "Category=Filter"
```

## Структура проекта

Слои:

- **Controllers** — HTTP-слой: маршрутизация, коды ответов, единый формат ответа `ApiResult`.
- **Application.Services** — бизнес-логика, работа с хранилищем.
- **Models** — доменные модели и DTO.

---
