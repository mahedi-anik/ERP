# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

> See also: [AGENTS.md](AGENTS.md) — comprehensive agent context guide with full architecture details, API layer docs, naming conventions, and Do's/Don'ts.

---

## Commands

```bash
# Development server (localhost:4200)
npm start

# Production build → dist/
npm run build

# UAT build (base-href: /fascino-erp/)
npm run build:uat

# Run tests (Karma + Jasmine)
npm test

# Watch mode build
npm run watch
```

Angular CLI commands (if preferred):
```bash
ng serve
ng build
ng test
ng generate component views/feature-name/feature-name-list --standalone
```

---

## Architecture Overview

**AT-SMS ERP** is an Angular 20 SPA (standalone-first) backed by a .NET API. It covers Inventory, Procurement, Sales, FAS, and A/P/A/R.

### Routing
- Hash-based routing (`withHashLocation()`)
- `app.routes.ts`: root splits into `MainLayout` (authenticated), `auth/`, and `error/`
- `views/views.route.ts`: all business features lazy-loaded here
- Feature routes: `''` → list, `new` → create, `:id` → view, `:id/edit` → edit

### HTTP / API
- **Never inject `HttpClient` directly.** Always use `ApiService` from `@core/services/api.service`.
- Base URL: `${environment.apiUrl}/api` (dev: `https://localhost:7088/api`)
- Auth interceptor at `core/auth/auth.interceptor.ts` auto-attaches Bearer token; handles 401 → refresh → logout
- All responses typed as `QueryRecordResponse<T>` (single) or `QueryRecordsResponse<T>` (list) from `@core/models/query-response`

### State
- No NgRx. Services hold state via `BehaviorSubject`; components subscribe directly.
- `AuthService` owns auth state (`authState$`, `currentUser$`, `userModules$`)
- `LayoutStoreService` owns UI layout state

### Feature Module Pattern
Every business feature under `src/app/views/` follows:
```
views/feature-name/
├── feature-name.routes.ts     # exports FEATURENAME_ROUTES
├── feature-name.ts            # model (extends BaseEntity)
├── feature-name.service.ts    # HTTP service (uses ApiService)
├── feature-name-list/         # list component (default route '')
└── feature-name-view/         # create/edit/view component
```
Register new features in `src/app/views/views.route.ts` using `loadChildren`.

### Key Rules
- **DI:** always `inject()`, never constructor injection
- **Components:** always standalone; never NgModule
- **Forms:** always `ReactiveFormsModule` + `FormBuilder`; no template-driven forms
- **Imports:** prefer path aliases (`@core/*`, `@app/components/*`, `@layouts/*`, `@/*`) over relative paths
- **Notifications:** use `AlertService` (`showSuccessAlert`, `showErrorAlert`, `showWarningAlert`); not `console.log`
- **Icons:** Tabler icons via `<ng-icon name="..." />` (`@ng-icons/tabler-icons`)
- **Models:** extend `BaseEntity`; search DTOs extend `BaseSearchOption`

### Environments
- Dev: `apiUrl: 'https://localhost:7088'`
- Prod/UAT: `apiUrl: 'http://104.234.134.200/FascinoERPApi'`
- `angular.json` swaps `environment.ts` → `environment.prod.ts` on production build
