# Documentation Agent Guide

Scope: VitePress documentation under `docs/`.

## Structure

- Markdown pages live under `configuration/`, `get-started/`, `guides/`, `parts/`, `reference/`, and `public/`.
- `.vitepress/config.mts` contains navigation and site configuration.
- `.vitepress/theme/` contains theme overrides.
- `docs/index.md` is the documentation home page.

## Editing conventions

- Keep headings and navigation consistent with the surrounding page.
- Update route, configuration, and deployment documentation whenever behavior or defaults change.
- Use existing Markdown/VitePress patterns, including admonitions and internal links.
- Keep examples runnable and distinguish optional or environment-specific values.
- Do not add generated VitePress output or cache files.

## Validation

```bash
cd docs
npm install
npm run build
npm run preview
```

Do not commit `docs/node_modules/`, `docs/.vitepress/dist/`, or `docs/.vitepress/cache/`. Commit `package-lock.json` only for intentional dependency changes.
