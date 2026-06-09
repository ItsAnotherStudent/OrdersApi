# OrdersApi

Учебный REST API проект "Заказы" на ASP.NET Core Web API с Controllers, Entity Framework Core и PostgreSQL.

## Что реализовано

- Сущности `Order` и `OrderItem`.
- Связь один-ко-многим: один заказ содержит много строк заказа.
- Таблицы `Orders` и `OrderItems` создаются через EF Core migration.
- Тестовые данные добавлены через `HasData`.
- Swagger UI для проверки API.
- Эндпоинты:
  - `GET /api/orders` - список заказов в кратком виде.
  - `GET /api/orders/{id}` - заказ вместе со строками.
  - `POST /api/orders` - создание заказа со строками.
  - `DELETE /api/orders/{id}` - удаление заказа.

## Запуск PostgreSQL

Самый простой вариант - Docker:

```powershell
docker compose up -d
```

Строка подключения по умолчанию находится в `appsettings.json`:

```json
"Host=127.0.0.1;Port=5433;Database=orders_db;Username=postgres;Password=postgres"
```

## Применение миграций

```powershell
dotnet restore --configfile NuGet.Config
dotnet tool restore
dotnet tool run dotnet-ef database update
```

Если нужно установить локальный инструмент заново:

```powershell
dotnet tool install dotnet-ef --version 9.0.3
dotnet tool run dotnet-ef database update
```

## Запуск API

```powershell
dotnet run
```

Swagger будет доступен по адресу из консоли, обычно:

```text
https://localhost:7081/swagger
http://localhost:5081/swagger
```

## Пример POST запроса

```json
{
  "orderDate": "2026-05-25",
  "department": "Цех №1",
  "items": [
    {
      "nomenclature": "Профиль алюминиевый",
      "quantity": 100,
      "unit": "шт"
    },
    {
      "nomenclature": "Крепежный комплект",
      "quantity": 50,
      "unit": "шт"
    }
  ]
}
```
