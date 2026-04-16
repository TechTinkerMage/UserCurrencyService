# UserCurrencyService

Микросервисное приложение для отслеживания курсов валют ЦБ РФ с персональным списком избранных.

## Стек

- **.NET 8**, ASP.NET Core, Entity Framework Core
- **PostgreSQL 16**
- **Clean Architecture + CQRS** (MediatR) - UserService, FinanceService
- **JWT**-авторизация с отзывом токенов
- **API Gateway** (YARP) с агрегированным Swagger
- **WPF**-клиент (CommunityToolkit.Mvvm, Refit)
- **Docker / docker-compose**

---

## Быстрый старт (Docker)

### 1. Клонировать и перейти в папку

```bash
git clone <repo-url>
cd UserCurrencyService
```

### 2. Создать `.env` из шаблона

```bash
cp .env.example .env
```

Открыть `.env` и заполнить:

```env
POSTGRES_USER=postgres
POSTGRES_PASSWORD=postgres
POSTGRES_DB=usercurrencydb

# Любая строка от 32 символов
JWT_SECRET=test-test-test-test-test-test-test
```

> Для быстрой проверки можно оставить именно эти значения как есть.

### 3. Запустить

```bash
docker-compose up --build
```

Docker поднимет сервисы в правильном порядке:
1. PostgreSQL
2. MigrationService - создаст схему БД (завершается сам)
3. CurrencyUpdater - загрузит курсы валют с cbr.ru
4. UserService, FinanceService
5. API Gateway

### 4. Открыть Swagger

**http://localhost:5000/swagger** - агрегированный UI со всеми эндпоинтами.

---

## Локальный запуск (без Docker)

Требуется PostgreSQL на `localhost:5432`. Создать базу `usercurrencydb`.

Запустить миграции:

```bash
ConnectionStrings__DefaultConnection="Host=localhost;Database=usercurrencydb;Username=postgres;Password=postgres" \
  dotnet run --project src/MigrationService
```

Запустить сервисы (три отдельных терминала):

```bash
dotnet run --project src/UserService/UserService.API
dotnet run --project src/FinanceService/FinanceService.API
dotnet run --project src/ApiGateway
```

Swagger каждого сервиса по отдельности:

| Сервис | URL |
|--------|-----|
| API Gateway (все вместе) | http://localhost:5000/swagger |
| UserService | http://localhost:5001/swagger |
| FinanceService | http://localhost:5002/swagger |

---

## WPF-клиент

Клиент работает только на Windows и не входит в Docker.

```bash
dotnet run --project src/WpfClient
```

По умолчанию подключается к `http://localhost:5000` (API Gateway).
Также, нужо убедиться что сервисы запущены перед открытием клиента.

---

## Тесты

### Локально

```bash
dotnet test
```

### В Docker

```bash
docker-compose --profile test run tests
```

---

## Сценарий проверки через Swagger

1. **Регистрация** - `POST /api/auth/register`

```json
{ "name": "testuser", "password": "test1234" }
```

2. **Скопировать `token`** из ответа -> нажать **Authorize** (замочек) -> вставить токен.

3. **Все курсы валют** - `GET /api/currencies`

4. **Добавить в избранное** - `POST /api/favorites/{currencyId}` (например, `id=1`)

5. **Мои валюты** - `GET /api/currencies/my`

6. **Логаут** - `POST /api/auth/logout`