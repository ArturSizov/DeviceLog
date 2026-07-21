# DeviceLog — Мониторинг сетевых устройств на ASP.NET Core 10

**DeviceLog** — это backend-платформа для мониторинга доступности сетевых устройств в реальном времени. Проект демонстрирует владение современным стеком .NET, чистой архитектурой и промышленными практиками разработки.

---

## 🚀 Основной функционал

### Управление пользователями
- Регистрация и JWT-аутентификация с ролями (User / Admin)
- Сброс пароля через токен без раскрытия админу
- Блокировка и мягкое удаление аккаунтов
- Администратор управляет пользователями, ролями и чужими профилями
- Индивидуальный интервал опроса устройств для каждого пользователя

### Управление устройствами
- CRUD устройств с привязкой к владельцу
- Защита на уровне Handler'а — пользователь не может изменить или удалить чужое устройство
- Администратор имеет полный доступ ко всем устройствам
- Поиск по IP и ID
- Включение/отключение мониторинга

### Фоновый мониторинг
- `BackgroundService` с `PeriodicTimer` для ICMP-пингования
- Индивидуальный интервал опроса для каждого пользователя
- Массовое обновление статусов через `ExecuteUpdateAsync` (без загрузки в память)
- Health Check для контроля самого сервиса мониторинга

### Диагностика
- Ad-hoc пинг устройства по IP без регистрации в системе
- Возвращает доступность и latency в миллисекундах

### API
- Единый стиль ответов: `BaseResponse`, `BaseResponse<T>`, `BaseIdResponse`
- Машиночитаемые коды ошибок для фронтенда (`AUTH-001`, `DEV-003`, ...)
- Глобальный Exception Handler с разделением на 400 / 401 / 404 / 503
- OpenAPI документация через Scalar

---

## 🛠️ Технологический стек

| Слой | Технологии |
|------|------------|
| **Backend** | ASP.NET Core 10, .NET 10 |
| **Архитектура** | Clean Architecture, CQRS, MediatR |
| **Валидация** | FluentValidation + Pipeline Behavior |
| **База данных** | PostgreSQL 16, Entity Framework Core 10 |
| **Аутентификация** | ASP.NET Core Identity, JWT Bearer |
| **Мониторинг** | BackgroundService, ICMP Ping, Health Checks |
| **Тестирование** | xUnit, Moq, FluentValidation.TestHelper (23 теста) |
| **Документация** | OpenAPI, Scalar |
| **Контейнеризация** | Docker, Docker Compose |

---

## 📁 Структура проекта

- **DeviceLog.Api** — Контроллеры, middleware, Program.cs
- **DeviceLog.Application** — CQRS (Commands/Queries/Handlers), валидаторы, интерфейсы
- **DeviceLog.Application.Tests** — Юнит-тесты (23 теста)
- **DeviceLog.Contracts** — Response/Request DTO, коды ошибок
- **DeviceLog.Domain** — Доменные модели (DeviceModel, UserModel)
- **DeviceLog.Infrastructure** — EF Core, Identity, репозитории, фоновые сервисы

---

## 🐳 Быстрый старт (Docker)

```bash
git clone https://github.com/your-username/DeviceLog.git
cd DeviceLog
docker compose up -d
```

API: `http://localhost:8080` | Docs: `http://localhost:8080/scalar/v1`

При первом запуске автоматически создаётся тестовая учётная запись администратора:

- Email: `admin@mail.ru`
- Пароль: `123654789!`

---

## 🔒 Безопасность

- Все пользовательские операции проверяют владельца устройства
- Ошибка "Device not found" возвращается и для несуществующего, и для чужого устройства — предотвращает enumeration
- Пароли хешируются (ASP.NET Core Identity), сброс через одноразовый токен
- Админские эндпоинты защищены `[Authorize(Roles = "Admin")]`

---

## 🧪 Тестирование

```bash
dotnet test
```

23 теста, все пройдены:

| Класс | Тестов |
|-------|--------|
| LoginUserCommandValidatorTests | 4 |
| IpAddressValidatorTests | 5 |
| GetDevicesQueryHandlerTests | 2 |
| CreateMyDeviceCommandHandlerTests | 2 |
| UpdateMyDeviceCommandHandlerTests | 3 |
| DeleteMyDeviceCommandHandlerTests | 3 |
| CreateDeviceCommandHandlerTests (Admin) | 2 |
| DeleteDeviceCommandHandlerTests (Admin) | 2 |

Покрыты сценарии: успешный путь, not found, чужие устройства, дубликаты IP, невалидные данные.
