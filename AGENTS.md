# AGENTS.md

## What this is

C# ASP.NET Core 10 backend for real-time network device monitoring. Clean Architecture with MediatR CQRS, EF Core + PostgreSQL, JWT auth with role-based access.

## Build & test

```
dotnet build
dotnet test
dotnet test --filter "FullyQualifiedName~CreateDevice"
dotnet run --project DeviceLog.Api
```

No `.editorconfig`, no linter config. `dotnet format` uses IDE defaults. No CI/CD workflows yet (`.github/workflows/` is empty). Solution uses `.slnx` format (not legacy `.sln`).

## Database

Migrations run **automatically on startup** (`Database.MigrateAsync()` + `IdentitySeed.SeedAsync()`). Do not manually run migrations at dev time.

New migration:
```
dotnet ef migrations add <Name> --project DeviceLog.Infrastructure --startup-project DeviceLog.Api
```

Seeded admin: `admin@mail.ru` / `123654789!`

## Project layout

| Project | Role |
|---------|------|
| `DeviceLog.Domain` | Pure POCO models (`DeviceModel`, `UserModel`), zero deps |
| `DeviceLog.Contracts` | Shared DTOs, request/response envelopes, `ErrorCodes` |
| `DeviceLog.Application` | CQRS handlers, FluentValidation, interfaces (ports) |
| `DeviceLog.Infrastructure` | EF Core, Identity, repositories, background services |
| `DeviceLog.Api` | ASP.NET Core host, controllers, middleware |
| `DeviceLog.Application.Tests` | xUnit + Moq + FluentAssertions unit tests |

Dependency flow: `Api -> Application -> Domain`, `Infrastructure -> Application`, `Application -> Contracts + Domain`

## Two "User" concepts (critical distinction)

- **AppUser** (Identity layer): auth, JWT, roles. Identified by `AppUserId` (Guid).
- **UserEntity** / `UserModel` (Domain layer): profile, name, polling interval, device ownership. Identified by `UserId` (Guid).
- Linked 1:1 via `AppUserId`. `SecurityService.GetCurrentUserIdAsync()` resolves JWT `AppUserId` -> domain `UserId`.

When adding new features, determine which user concept the feature operates on.

## Key patterns

- **Commands/queries are records** (not classes) implementing `IRequest<T>`.
- **Unified response envelope**: `BaseResponse`, `BaseResponse<T>`, `BaseIdResponse` with static factory methods `Success()`, `Failure()`, `ValidationError()`.
- **ProcessResponse** in controllers maps business error strings ("Unauthorized", "Not found", "Forbidden") to HTTP status codes. Do not set HTTP status codes directly in handlers.
- **IContainsPassword marker interface**: commands with passwords must implement this to suppress logging in `LoggingBehavior`.
- **Anti-enumeration security**: ownership violations return generic "not found" messages, never "access denied".
- **Manual mappers**: `ToEntity()`, `ToModel()`, `ToResponse()` extension methods. No AutoMapper.
- **AsNoTracking** on all read queries. **ExecuteUpdateAsync/ExecuteDeleteAsync** for bulk writes (no change tracking).
- **Repository methods take flat primitives** (`string name, string ip, Guid? userId`), not domain models.

## Validation runs twice

1. **MediatR pipeline** (`ValidationBehavior`) — validates commands/queries before handler.
2. **Action filter** (`ValidationFilter`) — validates request DTOs at controller level.

Add validators in `DeviceLog.Application/Validations/` following the existing per-feature structure.

## Localization

Error messages are in Russian (`IdentityErrors.resx`). `ErrorCodes` constants (e.g. `AUTH-001`, `DEV-003`) are language-agnostic — use these in validators and business logic.

## Docker

```
docker compose up -d
docker compose down
```

Dockerfile uses non-root `appuser`, installs `libgssapi-krb5-2` for PostgreSQL Kerberos auth. `.env` (secrets) is gitignored; `.env.example` is committed.

## Gotchas

- No `global.json` — does not pin .NET SDK version. Ensure .NET 10 SDK is installed.
- The Swagger namespace `ProSpace.Api.Infrastructure.Swagger` in `Program.cs` is a naming remnant, not an error.
- `DevicePollingHealthCheck` tracks last poll time via a static `DateTime?` field (no thread-safety mechanism).
- Rate limiting on ping: 10 req/min, `[AllowAnonymous]`.
- `ProcessResponse` overloads handle 403 differently: generic `ProcessResponse<T>` returns `Forbid()`, non-generic `ProcessResponse(BaseIdResponse)` returns `StatusCode(403, ...)`. Both are intentional.
- `ValidationFilter` does **not** call `next()` when validation fails — it short-circuits before the action executes. This is correct behavior but differs from typical `IAsyncActionFilter` patterns.
- `GlobalExceptionHandler` maps `NpgsqlException` (DB connection refused) to 503, `ValidationAppException` to 400, `UnauthorizedAccessException` to 401, `NotFoundException` to 404.
- `DevicePollingService` skips devices whose `LastSeen` is within the owner's `PollingIntervalSeconds` — even if `IsMonitoringEnabled` is true. The 30s default interval is the minimum effective poll rate.
- `.env` contains JWT secret and database password in plaintext. `.env.example` has example values only. Never commit `.env`.
- `PingService.PingAsync` catches all exceptions including `OperationCanceledException` and returns `false`. If `CancellationToken` is cancelled, the caller sees "device unreachable" instead of cancellation. `PingWithLatencyAsync` handles this correctly with explicit re-throw.
