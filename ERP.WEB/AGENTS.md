# AT-SMS ERP — Agent Context Guide

This file gives AI agents (Claude Code, etc.) the context needed to work effectively on this project without repeated explanation.

---

## Project Overview

**AT-SMS ERP** is an enterprise resource planning system focused on:
- **Inventory Management** — Products, warehouses, stock tracking
- **Procurement** — Purchase orders, suppliers
- **Sales** — Sales orders, customers
- **FAS (Financial Accounting System)** — Accounts, vouchers, financial year management
- **Accounts Payable / Receivable** — Supplier payments, customer billing

The frontend is an Angular 20 SPA served independently from a .NET backend API.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | Angular 20 (standalone-first architecture) |
| Language | TypeScript 5.8 (strict mode) |
| Styling | Bootstrap 5 + custom SCSS |
| UI Components | `@ng-bootstrap/ng-bootstrap` |
| Icons | `@ng-icons/tabler-icons` (Tabler icon set) |
| Notifications | `ngx-toastr` via `AlertService` |
| Charts | `ng-apexcharts`, `ng2-charts` |
| Date/Time | `dayjs`, `moment`, `flatpickr`, `angularx-flatpickr` |
| Date Picker | `ngx-daterangepicker-bootstrap` + custom `UtcDatePickerComponent` |
| Rich Text | `ngx-quill` |
| File Upload | `filepond` |
| Maps | `@bluehalo/ngx-leaflet` |
| Reactive | RxJS 7.8 |
| Utilities | `lodash-es` |
| Testing | Karma + Jasmine |

---

## Directory Structure

```
src/app/
├── core/                        # Singleton services, auth, shared models
│   ├── auth/
│   │   ├── guards/              # AuthGuard
│   │   └── interceptors/        # auth.interceptor.ts (Bearer token + refresh)
│   ├── services/
│   │   ├── api.service.ts       # Centralized HTTP client — always use this
│   │   ├── alert.service.ts     # Toast notifications (ngx-toastr wrapper)
│   │   ├── auth.service.ts      # Auth state, login, logout, token refresh
│   │   ├── layout-store.service.ts  # UI layout state (sidebar, theme)
│   │   ├── table.service.ts     # Pagination/sorting helpers
│   │   ├── feature-subscription.service.ts  # Feature permission checks
│   │   └── entity-subscription.service.ts   # Entity-level permission checks
│   ├── models/
│   │   ├── baseEntity.model.ts  # BaseEntity { Id: string }
│   │   ├── base-search-option.ts # BaseSearchOption (pagination + sort)
│   │   ├── query-response.ts    # QueryRecordResponse<T>, QueryRecordsResponse<T>
│   │   ├── enums.ts             # ModuleTypeEnum, EntityType, ButtonPermissionType, etc.
│   │   ├── currentUser.ts       # CurrentUser model
│   │   ├── LoggedInUserResponse.ts
│   │   └── token.response.ts
│   └── directive/
│       ├── sortable.directive.ts
│       ├── counter.directive.ts
│       └── choices-select.directive.ts
│
├── components/                  # Reusable shared UI components
│   ├── dynamic-form/            # DynamicFormComponent — config-driven form builder
│   ├── dynamic-control/         # Field controls used inside DynamicFormComponent
│   ├── app-table/               # AppTableComponent — paginated data table
│   ├── breadcrumb/              # BreadcrumbComponent
│   ├── auto-complete/           # AutoCompleteComponent — searchable dropdown
│   ├── utc-date-picker/         # UtcDatePickerComponent
│   ├── file-upload/             # FileUploadComponent
│   └── image-uploader/          # ImageUploaderComponent
│
├── layouts/                     # Application shell layouts
│   ├── main-layout/             # MainLayout — wraps all authenticated views
│   ├── vertical-layout/
│   ├── horizontal-layout/
│   └── components/              # Navbar, sidenav, footer sub-components
│
├── views/                       # Feature modules (business logic lives here)
│   ├── auth/                    # Login, signup
│   ├── dashboards/              # dashboard-1, dashboard-2
│   ├── [feature-modules]/       # See "Feature Modules" section below
│   ├── reports/                 # Reporting
│   ├── apps/                    # UI demos / reference components (not business logic)
│   └── error/                   # 404, 500 error pages
│
├── utils/                       # Pure helper functions (no DI)
│   ├── string-utils.ts          # toTitleCase(), etc.
│   ├── color-utils.ts
│   ├── file-utils.ts
│   ├── calculate-time.ts
│   └── enum-to-string-pipe.ts
│
├── constants/                   # App-wide constants
├── types/                       # TypeScript type declarations
├── app.ts                       # Root standalone component
├── app.routes.ts                # Root routes (MainLayout + auth + error)
├── app.config.ts                # Application providers
└── app.route.ts / views.route.ts # Views route registry
```

---

## Path Aliases (tsconfig.json)

Always prefer aliases over relative paths:

```typescript
@core/*         → src/app/core/*
@app/components/* → src/app/components/*
@layouts/*      → src/app/layouts/*
@/*             → src/*
@common/*       → src/app/common/*
```

Example: `import { ApiService } from '@core/services/api.service';`

---

## Architecture Patterns

### Standalone Components Only
- **Never use NgModule.** Every component, pipe, and directive is standalone.
- Declare `imports: [...]` directly on `@Component`.

### Dependency Injection
- Always use the `inject()` function — **not** constructor injection.
```typescript
export class MyComponent {
  private service = inject(MyService);
  private router  = inject(Router);
  private route   = inject(ActivatedRoute);
  private fb      = inject(FormBuilder);
}
```

### Reactive Forms
- Always use `ReactiveFormsModule` + `FormBuilder`.
- Use `FormArray` for dynamic rows (e.g., order line items).
- Template-driven forms are not used in this project.

### State Management
- **No NgRx.** State lives in services via `BehaviorSubject`.
- `AuthService` exposes `authState$`, `currentUser$`, `userModules$`.
- Components subscribe to service observables directly.

### Lazy-Loaded Routes
- Every feature module is lazy-loaded via `loadChildren`.
- Route constants are named `FEATURENAME_ROUTES` (e.g., `PURCHASEORDER_ROUTES`).

---

## Feature Module Convention

Every business feature follows this folder structure:

```
views/feature-name/
├── feature-name.routes.ts          # Route definitions (FEATURENAME_ROUTES)
├── feature-name.ts                 # Model class (extends BaseEntity)
├── feature-name.service.ts         # HTTP service (uses ApiService)
├── feature-name-list/
│   ├── feature-name-list.ts        # List component (default route '')
│   ├── feature-name-list.html
│   └── feature-name-list.scss
└── feature-name-view/
    ├── feature-name-view.ts        # Create/Edit/View component (routes: new, :id, :id/edit)
    ├── feature-name-view.html
    └── feature-name-view.scss
```

**Route pattern (standard):**
```typescript
export const FEATURENAME_ROUTES: Routes = [
    { path: '',        component: FeatureNameList },
    { path: 'new',     component: FeatureNameView },
    { path: ':id',     component: FeatureNameView },
    { path: ':id/edit', component: FeatureNameView },
];
```

**To register a new feature**, add it to [src/app/views/views.route.ts](src/app/views/views.route.ts):
```typescript
{
    path: 'feature-name',
    loadChildren: () => import('./feature-name/feature-name.routes').then(m => m.FEATURENAME_ROUTES)
}
```

---

## API Layer

### ApiService (`src/app/core/services/api.service.ts`)

**Base URL:** `${environment.apiUrl}/api` (dev: `https://localhost:7088/api`)

**Always use `ApiService` — never inject `HttpClient` directly.**

```typescript
// GET list
this.apiService.get<QueryRecordsResponse<Product>>('product', searchParams)

// GET single
this.apiService.get<QueryRecordResponse<Product>>(`product/${id}`)

// POST create
this.apiService.post<QueryRecordResponse<Product>>('product', payload)

// PUT update
this.apiService.put<QueryRecordResponse<Product>>(`product/${id}`, payload)

// DELETE
this.apiService.delete<QueryRecordResponse<void>>(`product/${id}`)

// File download
this.apiService.getFile('report/export', params)
```

### Auth
- Bearer token stored in `localStorage` with key `${environment.gid}token`
- `gid` prefix: `34d74d86e19c412cb6d7599bc19dfb34`
- `auth.interceptor.ts` auto-attaches the token and handles 401 → refresh → logout

### Response Types (`src/app/core/models/query-response.ts`)

```typescript
class QueryRecordsResponse<T> {
  Records: T[];      // Array of results
  Count: number;     // Total count
  IsSuccess: boolean;
  Errors: ErrorResponse;
}

class QueryRecordResponse<T> {
  Result: T;         // Single result
  IsSuccess: boolean;
  Errors: ErrorResponse;
}
```

---

## Core Models

### BaseEntity (`src/app/core/models/baseEntity.model.ts`)
```typescript
class BaseEntity {
  Id: string = '';
}
```
All domain models extend `BaseEntity`.

### BaseSearchOption (`src/app/core/models/base-search-option.ts`)
```typescript
class BaseSearchOption {
  Id: string = '';
  SearchTerm?: string;
  PageNo: number = 1;
  PageSize: number = 10000;
  SortField: string;
  SortOrder: 'asc' | 'desc';
}
```
All search/filter DTOs extend `BaseSearchOption`.

---

## Naming Conventions

| Artifact | Convention | Example |
|---|---|---|
| Component class | PascalCase, **no** `-Component` suffix | `PurchaseOrderList` |
| Service class | PascalCase + `Service` | `PurchaseOrderService` |
| Model class | PascalCase | `PurchaseOrder` |
| File name | kebab-case | `purchase-order-list.ts` |
| Route path | kebab-case | `/purchase-order` |
| Route constant | SCREAMING_SNAKE | `PURCHASEORDER_ROUTES` |
| Property names on models | PascalCase | `ProductName`, `BuyingPrice` |
| Component selectors | `app-feature-name` | `app-purchase-order-list` |

---

## Notifications (AlertService)

Use `AlertService` for all user-facing messages — **never** use `console.log` for user feedback.

```typescript
private alert = inject(AlertService);

this.alert.showSuccessAlert('Title', 'Message');
this.alert.showErrorAlert('Title', 'Message');
this.alert.showWarningAlert('Title', 'Message');
```

---

## Environment & Config

`src/environments/environment.ts`:
```typescript
{
  production: false,
  apiUrl: 'https://localhost:7088',
  gid: '34d74d86e19c412cb6d7599bc19dfb34'
}
```

Build output base href: `/fascino-erp/`

---

## Active Feature Modules (views.route.ts)

| Route Path | Module | Domain |
|---|---|---|
| `/dashboard` | dashboards | Home dashboards |
| `/uam` | user-management | Users, roles, permissions |
| `/company` | company | Company master data |
| `/branch` | branch | Branch/location management |
| `/uom` | uom | Units of measurement |
| `/product-category` | product-category | Product categorization |
| `/product-brand` | product-brand | Product brands |
| `/product` | product | Product master |
| `/warehouse` | warehouse | Warehouse management |
| `/supplier` | supplier | Supplier master |
| `/purchase-order` | purchase-order | Procurement orders |
| `/sales-order` | sales-order | Sales orders |
| `/department` | department | Department master |
| `/designation` | designation | Job designations |
| `/employee` | employee | Employee management |
| `/customer-category` | customer-category | Customer categorization |
| `/customer` | customer | Customer master |
| `/reports` | reports | Reporting module |

The `apps/` path contains UI demos and reference components — not business logic.

---

## Do's and Don'ts for AI Agents

**DO:**
- Use `inject()` for all dependency injection
- Use `ApiService` for all HTTP calls
- Extend `BaseEntity` for all domain models
- Extend `BaseSearchOption` for all search DTOs
- Use `QueryRecordResponse<T>` / `QueryRecordsResponse<T>` as API response types
- Use `AlertService` for user notifications
- Use `@core/*`, `@app/components/*`, `@layouts/*` path aliases
- Create standalone components with `imports: [...]` in `@Component`
- Follow the list/view sub-component pattern for every feature
- Register new feature routes in `src/app/views/views.route.ts`
- Use `ReactiveFormsModule` + `FormBuilder` for all forms
- Use Tabler icons via `NgIcon` (`@ng-icons/tabler-icons`)

**DON'T:**
- Don't create or use NgModules
- Don't inject `HttpClient` directly — always go through `ApiService`
- Don't use constructor-based DI — use `inject()`
- Don't use template-driven forms
- Don't add NgRx or any global store — use service + BehaviorSubject
- Don't use relative imports when a path alias applies
- Don't skip the `-list` / `-view` sub-component pattern for new features
- Don't put business logic in `views/apps/` — that folder is for UI demos only
- Don't add `console.log` for user-facing feedback — use `AlertService`
