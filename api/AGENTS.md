# API Agent Guide

Scope: the ASP.NET Core application under `api/`.

## Architecture

- `Program.cs` wires configuration, middleware, database, authentication, OpenAPI, and feature modules.
- Feature folders are organized by domain: `Auth/`, `Shortener/`, `StaticFiles/`, and `Analytics/`.
- `DatabaseContext.cs` contains EF Core entities and configuration.
- `Migrations/` contains database migrations; use `dotnet ef migrations add <Name>` only for an intentional schema
  change.
- Minimal API endpoints are grouped as static/partial endpoint classes.
- `OpenApi/` contains metadata and operation transformation behavior.
- `Middleware/` and feature middleware folders contain request pipeline behavior.

## C# conventions

- Follow `api/.editorconfig`: tabs for indentation, 4-width C#/JSON indentation, CRLF-neutral LF line endings.
- Target nullable reference types and implicit usings are enabled.
- Prefer explicit types for locals and parameters when the surrounding code does.
- Use file-scoped namespaces and domain-based folder namespaces.
- Keep endpoint mapping in endpoint classes and split each operation into a partial `.cs` file when following an
  existing feature pattern.
- Put request/response types near their endpoints or feature area.
- Preserve JSON snake-case enum serialization and existing HTTP problem/validation response conventions.
- Apply authorization and host constraints consistently with existing endpoint groups.
- Add XML documentation for public types and members when following the project convention.

## Database and migrations

- SQLite is the runtime database. `AppConfig.SqliteConnectionString` points to `{DataRoot}/db.sqlite`.
- The application applies EF Core migrations during startup.
- Do not edit existing migration files; create a new migration for schema changes.
- Keep migration changes paired with model and `DatabaseContextModelSnapshot.cs` updates.
- Do not commit live `api/data/*.sqlite`, `*-shm`, or `*-wal` files.

## Configuration

- Read typed configuration through `AppConfig` and feature configuration classes.
- Preserve defaults and environment variable bindings.
- Keep example values in `api/appsettings.example.json`; local secrets stay out of source control.
- The API serves the built PWA through `wwwroot/` and the SPA middleware.

## Validation

```bash
dotnet restore api/SStatic.slnx
dotnet build api/SStatic.slnx --configuration Release --no-restore
dotnet format api/SStatic.slnx --verify-no-changes
```

Use `dotnet format api/SStatic.slnx` to apply the repository formatter.

For endpoint behavior, start the API and use the development configuration or an intentional local request. Do not use
runtime data as test fixtures without isolating it.
