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

---

## 🐳 Быстрый старт (Docker)

```bash
git clone https://github.com/ArturSizov/DeviceLog.git
cd DeviceLog
docker compose up -d

dotnet test

Результат: 23 теста, все пройдены

✅ LoginUserCommandValidatorTests           (4 теста)
✅ IpAddressValidatorTests                  (5 тестов)
✅ GetDevicesQueryHandlerTests              (2 теста)
✅ CreateMyDeviceCommandHandlerTests        (2 теста)
✅ UpdateMyDeviceCommandHandlerTests        (3 теста)
✅ DeleteMyDeviceCommandHandlerTests        (3 теста)
✅ CreateDeviceCommandHandlerTests (Admin)  (2 теста)
✅ DeleteDeviceCommandHandlerTests (Admin)  (2 теста)

