# Agent Guide

## Repository overview

SStatic is a self-hosted URL shortener and static file server.

- `api/`: ASP.NET Core backend, EF Core/SQLite, authentication, shortener, file serving, and analytics.
- `app/`: React 19 + TypeScript 6 admin PWA built with Vite.
- `docs/`: VitePress documentation.
- `Dockerfile` and `docker-compose.yml`: production image and local container setup.
- `.github/workflows/`: pull request build and package workflows.

Read `CONTRIBUTING.md` before changing code. Follow the issue and pull request requirements there, including the AI
usage disclosure in the PR template.

## Working with this repository

- Make the smallest complete change that addresses the request.
- Inspect nearby code and follow existing naming, structure, and formatting.
- Keep changes scoped to the affected component. Do not rewrite generated or third-party content.
- Do not commit secrets, local configuration, or runtime data.
- Use existing APIs and helpers instead of duplicating shared behavior.
- Preserve public routes, configuration keys, database behavior, and user-visible behavior unless a change explicitly
  requires otherwise.
- Add or update documentation when configuration or behavior changes.

## Component instructions

Read the nearest nested guide before editing:

- [API agent guide](api/AGENTS.md)
- [Admin app agent guide](app/AGENTS.md)
- [Documentation agent guide](docs/AGENTS.md)

## Development commands

From the repository root:

```bash
# Restore and build the API
dotnet restore api/SStatic.slnx
dotnet build api/SStatic.slnx --configuration Release --no-restore

# Run the API
cd api && dotnet run

# Build and lint the admin app
cd app
npm install
npm run build
npm run lint

# Build the documentation
cd docs
npm install
npm run build

# Build the complete container image
docker build -t sstatic .
```

Run the narrowest relevant validation first, then broader builds when a change crosses component boundaries.

There is currently no automated test project in the repository. Do not claim tests passed unless a test command was
actually run. For API changes, at minimum restore and build the solution; for frontend and docs changes, run the
relevant build and lint commands.

## Generated and runtime files

Do not edit or include these unless they are the intentional deliverable:

- `api/bin/`, `api/obj/`, and publish output
- `app/dist/`, `app/node_modules/`, and `docs/.vitepress/dist/`
- `docs/.vitepress/cache/`
- SQLite files and WAL/SHM files under `api/data/`
- downloaded GeoIP data
- dependency lock files, except for intentional dependency updates

## Configuration and data safety

- Development configuration belongs in `api/appsettings.Development.json` or untracked local environment files.
- Use `api/appsettings.example.json` for documented configuration examples.
- Never log passwords, tokens, cookies, API keys, or database contents.
- Treat `api/data/` and `api/appsettings.Development.json` as local runtime state.

## Pull requests

Use Conventional Commits. Preserve the PR template structure and include issue resolution, a concise description, the
required checklist, and an accurate AI usage disclosure.
