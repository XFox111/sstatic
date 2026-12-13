# Admin App Agent Guide

Scope: the React admin PWA under `app/`.

## Structure

- `src/main.tsx` is the application entry point.
- `src/App.tsx` owns top-level routing and application composition.
- `src/api/` contains typed HTTP helpers and endpoint wrappers.
- `src/components/`, `src/dialogs/`, `src/pages/`, and `src/providers/` contain shared UI.
- `src/files/` and `src/shortener/` contain feature modules, including feature-local contexts, hooks, providers, and
  utilities.
- `src/hooks/`, `src/contexts/`, and `src/utils/` contain shared application logic.
- `public/` contains static PWA assets.

## TypeScript and React conventions

- Follow the surrounding tab-indented, double-quoted, semicolon-terminated style.
- Use React function components and existing context/provider patterns.
- Keep feature-specific logic under `src/files/` or `src/shortener/`; use shared directories only for genuinely shared
  behavior.
- Preserve the `ApiResponse<T>` tuple conventions exposed by `src/api/api.ts`.
- Use existing UI components and Fluent UI patterns rather than introducing a parallel design system.
- Prefer existing hooks and utilities before adding state or duplicate transformations.
- Avoid `any`; the current lint configuration warns on explicit `any` and unused variables.
- Preserve accessibility attributes, keyboard behavior, routing, and PWA behavior.

## API integration

- Add endpoint wrappers in `src/api/` and export them through `src/api/index.ts`.
- Preserve query serialization and HTTP problem-details handling in `src/api/api.ts`.
- The Vite development server proxies API traffic according to `app/vite.config.ts`.

## Validation

```bash
cd app
npm install
npm run build
npm run lint
npm run format
```

`npm run format` modifies files with ESLint fixes. Prefer to inspect the diff after formatting.

Do not commit `app/node_modules/` or `app/dist/`. Commit `package-lock.json` only for intentional dependency changes.
