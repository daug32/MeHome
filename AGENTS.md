# AGENTS.md

> This file is auto-maintained by AI agents. Update it whenever repo structure or conventions change.

## Repository Overview

**What this project is:** `MeHome` is a starting point (foundation/blank slate) for a future **smart-home** project. It is not the smart home itself yet — only the base scaffold that the rest will be built on.

**Current scope:** purchases (shopping) and personal notes, both available through the Telegram bot.

The purchases module has two parts:
- **Telegram bot** — the user interface.
- **Backend** — business logic and data storage.

The bot supports GUID-link verification (`/start <hidden GUID>`), shopping sessions (`/products-start`), adding/removing products, and confirming or cancelling a session. See `docs/BUSINESS/products.md` for the full specification.

**Technical baseline:** a .NET 10 (`net10.0`) multi-project solution, `MeHome.sln`, organized into solution folders:

- **Executables** — `MeHome.Console` (CLI on `System.CommandLine`: `Program.cs` builds configuration + DI, resolves `CliBuilder`, builds `RootCommand` and invokes it; commands are backed by use cases from `UseCases/`), `MeHome.Migrations` (EF Core migrations project: applies pending migrations and prints all migrations, `[new]` prefix marks pending ones; also the project where `dotnet ef` commands are run) and `MeHome.TelegramBot` (long-polling Telegram Bot API worker: `TelegramPollingService` fetches updates and dispatches them to `ITelegramUpdateHandler`).
- **Application** — `MeHome.Application` (abstractions: `IUnitOfWork`, generic `IRepository<TEntity>`, specific `IUserRepository` / `ITelegramUserRepository`).
- **Infrastructure** — `Common.Configuration` (loads `appsettings.json`, binds configuration models, exposes the `MeHome` connection string) and `MeHome.DataAccess.SQLite` (EF Core + SQLite: `MeHomeDbContext`, `Configurations/`, `Repository<TEntity>` plus `UserRepository` / `TelegramUserRepository`, `UnitOfWork`, DI registration).
- **Domain** — `MeHome.Entities` (domain entities such as `User`, `TelegramUser`).

Business behavior tests live in MeHome.Application.Tests.

## Agent Artifacts & Documentation

| Path | Description | When to Read |
|------|-------------|--------------|
| `docs/BUSINESS/notes.md` | Personal notes, ownership, editing and confirmation | Before changing Notes behavior |
| `MeHome.Application.Tests/` | xUnit tests for application behavior | When changing draft ownership rules |
| `AGENTS.md` | This map of agent-relevant files and repo conventions | At the start of any session |
| `.editorconfig` | Shared formatting and code style from TLCoreAccounts_1. Preserve existing constructor styles during cleanup. | Before formatting the solution |
| `MeHome.Resources/I18n/BotMessages.resx` | Russian default Telegram messages in the `MeHome.Resources` project (Application solution folder). Each `ITelegramBotResource` method takes an explicit `string locale` as its last argument. | Before adding or changing bot messages or button labels |
| `MeHome.sln` | Solution referencing all projects, grouped into `Application`, `Infrastructure`, `Domain`, `Executables` solution folders | When adding/removing projects or changing build config |
| `MeHome.Console/MeHome.Console.csproj` | Executable project: `net10.0`, references Application + Infrastructure projects, wires configuration and DI in `Program.cs` | Before changing startup, DI wiring, or package refs |
| `MeHome.InternalApi/MeHome.InternalApi.csproj` | ASP.NET Core host for `/hangfire`. The internal network controls dashboard access. Run with `dotnet run --project MeHome.InternalApi`. | Before changing the internal API or dashboard |
| `Scheduler.Interfaces/Scheduler.Interfaces.csproj` | Task, handler, scheduler and removal contracts used by the application. | Before adding or scheduling background tasks |
| `Scheduler.Hangfire/Scheduler.Hangfire.csproj` | Hangfire scheduler, executors, SQLite storage and retry settings. Register each task handler in the worker's DI container. `MeHome.TelegramBot` processes the default queue. | Before changing scheduling, storage or workers |
| `MeHome.Console/Cli/` | CLI core: `CliBuilder` (builds `RootCommand`), `CommandExtensions.SetUseCaseHandler<T>` (binds a command to a use case inside a DI scope), `ConfigureServices.AddCli` (registers `CliBuilder` + all use-case handlers) | Before adding/changing CLI commands |
| `MeHome.Console/UseCases/` | CLI use cases implementing `IUseCaseHandler` (`Task HandleAsync( CancellationToken )`); `TestQueryHandler` is the smoke-test command `test` | Before adding a new CLI command or use case |
| `MeHome.Migrations/MeHome.Migrations.csproj` | EF Core migrations executable: `Program.cs` (builds config + context, delegates to `MigrationRunner`), `MigrationRunner` (prints all migrations with `[new]` prefix, then applies pending ones), `DesignTimeDbContextFactory` / `DbContextOptionsFactory` (set `MigrationsAssembly("MeHome.Migrations")`), `MigrationConfiguration` (locates `appsettings*.json` for design-time), generated migrations in `Migrations/` | Before adding migrations, changing migrator output, or working with `dotnet ef` |
| `MeHome.TelegramBot/MeHome.TelegramBot.csproj` | Telegram Bot API worker executable: `Program.cs` (generic host + `AddTelegram`), `TelegramConfiguration` (`Telegram` section: `BotToken`, `PollingTimeoutSeconds`, `DropPendingUpdates`), `TelegramPollingOptions`, `AddTelegram` registration | Before changing bot startup, polling, or Telegram DI wiring |
| `MeHome.TelegramBot/Services/TelegramPollingService.cs` | `BackgroundService` long-polling loop: `GetUpdates` with offset, per-update DI scope, rate-limit/backoff handling, graceful shutdown | Before changing update receiving or error handling |
| `MeHome.TelegramBot/Handlers/` | `ITelegramUpdateHandler` + `LoggingTelegramUpdateHandler` (temporary: logs update id/type/chat); replaced when purchases command routing is implemented | Before adding Telegram command handling |
| `Common.Configuration/appsettings*.json` | Base `appsettings.json` (`Data Source=mehome.db`) + `appsettings.{ME_ENVIRONMENT}.json` overrides; local `appsettings.ivanov.json` sets an absolute DB path | Before changing the connection string or DB file location |
| `.config/dotnet-tools.json` | Local `dotnet-ef` tool manifest (10.0.14, matches EF packages) — run `dotnet tool restore` once | Before running `dotnet ef` commands |
| `.gitignore` | Ignores SQLite files (`*.db`, `*.db-shm`, `*.db-wal`, `*.db-journal`) | When adding generated artifacts |
| `MeHome.Application/MeHome.Application.csproj` | Application abstractions: `IUnitOfWork`, `IRepository<TEntity>`, `IUserRepository`, `ITelegramUserRepository` | Before adding use cases or changing repository contracts |
| `MeHome.DataAccess.SQLite/MeHome.DataAccess.SQLite.csproj` | EF Core SQLite implementation: context, EF configurations, repositories, unit of work, `AddDataAccess` registration | Before changing persistence, entity mappings, or DB provider |
| `MeHome.DataAccess.SQLite/Configurations/` | `IEntityTypeConfiguration` classes for `User` and `TelegramUser` (tables, keys, indexes, FK) | Before changing table/column mapping or indexes |
| `Common.Configuration/Common.Configuration.csproj` | Shared configuration project: `AddCommonConfiguration`, `AddConfigurations`, `IConfigurationModel`, `appsettings.json` | Before adding config sections/models or changing appsettings loading |
| `MeHome.Entities/MeHome.Entities.csproj` | Domain entities | Before changing entity shapes or persistence mappings |
| `docs/BUSINESS/products.md` | Business specification of the purchases module (Telegram bot + backend: verification, sessions, product add/remove/confirm/cancel) | Before implementing or changing purchase-module behavior |

> No skills or agent config (`opencode.json`, `.opencode/`) exist yet. Add rows here as they appear.

Shopping reminders are opt-in per Telegram user. `IBotSettingsRepository` selects chats by their reminder settings and records delivery attempts. See `docs/BUSINESS/products.md` before changing reminder settings, scheduling or stock selection.

## Product stock

A product stores one ProductUnit for its required stock and all active batches. See `docs/BUSINESS/products.md` before changing the unit selection or stock replacement flow.

## Conventions

- Declare constructors inside the type body. The build rejects primary constructors on classes, structs and records through the rule in `BannedSyntaxes.txt`.
- C# style: file-scoped namespaces, braces on their own lines, spaces inside parentheses (e.g. `Console.WriteLine( "Hello, World!" );`); `Program.cs` is an explicit `internal static class Program` with `static async Task<int> Main( string[] args )` — no top-level statements.
- CLI: `System.CommandLine`; new command = use case class (implementing `IUseCaseHandler`) + one line in `CliBuilder.Build()`: `new Command( ... ).SetUseCaseHandler<T>( _serviceProvider )`. Handler registration is automatic via `AddCli()` assembly scan. Command actions are `Task`-based — do not return manual `int` status codes (exit codes come from `ParseResult.InvokeAsync()`). Inside the `MeHome.Console` project `Console` resolves to the `MeHome.Console` namespace, so use `System.Console` explicitly.
- Project layout: solution folder per layer (`Application`, `Infrastructure`, `Domain`, `Executables`); one folder per project; project name matches folder name.
- `ImplicitUsings` and `Nullable` are enabled — do not disable them without reason.
- Async repository/unit-of-work methods require an explicit `CancellationToken` (no default values).
- Specific repository interfaces live in `MeHome.Application/DataAccess/Repositories`, implementations derive from `Repository<TEntity>` in `MeHome.DataAccess.SQLite/Repositories`; register them explicitly in `AddDataAccess`.
- Entity mappings live in `MeHome.DataAccess.SQLite/Configurations` and are applied via `ApplyConfigurationsFromAssembly`.
- EF migrations live in `MeHome.Migrations/Migrations` while the context lives in `MeHome.DataAccess.SQLite`. `MigrationsAssembly("MeHome.Migrations")` is configured only in `MeHome.Migrations/DbContextOptionsFactory` — `AddDataAccess` stays unaware of the migrations project. `MeHome.Console` never applies migrations.
- Migrations workflow (run inside `MeHome.Migrations`, or from the repo root with `-p MeHome.Migrations -s MeHome.Migrations`): `dotnet ef migrations add <Name>`, `dotnet ef migrations list`, `dotnet ef database update`. `Microsoft.EntityFrameworkCore.Design` is referenced by `MeHome.Migrations`; the local `dotnet-ef` tool requires a one-time `dotnet tool restore`.
- Apply pending migrations and print the list: `dotnet run --project MeHome.Migrations` (pending migrations are prefixed with `[new]`, applied ones are indented).
- Build/run from repo root: `dotnet build MeHome.sln`, `dotnet run --project MeHome.Console`, `dotnet run --project MeHome.Migrations`, `dotnet run --project MeHome.TelegramBot`.
- Configuration is loaded from `appsettings.json` copied to the output by `Common.Configuration`; the SQLite connection string is `ConnectionStrings:MeHome`. `appsettings.{ME_ENVIRONMENT}.json` overrides it — the local `ivanov` env points to an absolute DB path (`D:\Projects\MeHome\mehome.db`), so every entry point uses the same database file. Environment variables are applied last by `AddCommonConfiguration`, so secrets override JSON (e.g. `Telegram__BotToken`; never commit a real bot token).
- Run application behavior tests with `dotnet test MeHome.Application.Tests`.
- Both Hangfire hosts read `ConnectionStrings:Hangfire`. The default `Data Source=MeHome/hangfire.db` resolves relative to the account's local application data directory. When running under different accounts, set `ConnectionStrings__Hangfire` to the same connection string with an absolute file path and grant both accounts write access.

## Maintenance Rules

- Update this file when: adding/removing artifacts, changing conventions, discovering new patterns.
- Only include agent-relevant files (skills, docs, configs) — skip source code and build outputs (`bin/`, `obj/`, `.idea/`).
- Keep descriptions concise. This file is a map, not a tutorial.
