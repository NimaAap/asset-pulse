# AssetPulse — Frontend Architecture

**Status:** Proposed target structure for the Angular application. The initial Angular application exists; the folders and features below are introduced incrementally as their work items are implemented.

## Technology baseline

- Angular 22, TypeScript, standalone components, strict mode and zoneless rendering.
- Feature-based organization, lazy-loaded routes, Signals for local/feature state and RxJS for asynchronous workflows.
- SCSS for styling, Vitest for unit tests, npm with a committed lockfile.
- Single Git repository shared with the ASP.NET Core backend; no nested Git repository.

## Target directory structure

```text
frontend/
├── public/
│   └── favicon.ico
├── src/
│   ├── app/
│   │   ├── core/
│   │   │   ├── config/
│   │   │   │   └── api-config.ts
│   │   │   ├── http/
│   │   │   │   ├── http-error-interceptor.ts
│   │   │   │   └── http-error-interceptor.spec.ts
│   │   │   ├── authentication/
│   │   │   └── notifications/
│   │   ├── shared/
│   │   │   ├── ui/
│   │   │   ├── forms/
│   │   │   └── utilities/
│   │   ├── layout/
│   │   │   ├── shell/
│   │   │   │   ├── shell.ts
│   │   │   │   ├── shell.html
│   │   │   │   ├── shell.scss
│   │   │   │   └── shell.spec.ts
│   │   │   ├── sidebar/
│   │   │   └── header/
│   │   ├── features/
│   │   │   ├── dashboard/
│   │   │   ├── organizations/
│   │   │   │   ├── data-access/
│   │   │   │   │   ├── organization-api.ts
│   │   │   │   │   └── organization-api.spec.ts
│   │   │   │   ├── models/
│   │   │   │   │   └── organization.ts
│   │   │   │   ├── pages/
│   │   │   │   │   └── organization-list/
│   │   │   │   │       ├── organization-list.ts
│   │   │   │   │       ├── organization-list.html
│   │   │   │   │       ├── organization-list.scss
│   │   │   │   │       └── organization-list.spec.ts
│   │   │   │   ├── ui/
│   │   │   │   │   └── organization-form/
│   │   │   │   └── organizations.routes.ts
│   │   │   ├── branches/
│   │   │   ├── devices/
│   │   │   ├── telemetry/
│   │   │   └── alarms/
│   │   ├── app.config.ts
│   │   ├── app.routes.ts
│   │   ├── app.ts
│   │   ├── app.html
│   │   ├── app.scss
│   │   └── app.spec.ts
│   ├── environments/
│   │   ├── environment.ts
│   │   └── environment.development.ts
│   ├── styles/
│   ├── index.html
│   ├── main.ts
│   └── styles.scss
├── .editorconfig
├── .gitignore
├── .prettierrc
├── angular.json
├── package.json
├── package-lock.json
├── proxy.conf.json
├── tsconfig.json
├── tsconfig.app.json
├── tsconfig.spec.json
└── README.md
```

## Responsibilities and dependency rules

| Area | Responsibility |
| --- | --- |
| `core` | Application-wide configuration, HTTP infrastructure, authentication and notifications introduced when required. Must not import feature implementations. |
| `shared` | Reusable, business-agnostic UI, form helpers and utilities. Must not depend on feature implementations. |
| `layout` | Application shell, navigation, header and responsive layout. |
| `features` | Business capabilities with their own routes, domain-facing models, pages, UI and data access. |
| `data-access` | Typed HTTP clients and feature-scoped state when needed. Keeps transport and UI concerns separated. |
| `pages` | Route entry components, view orchestration and user interaction. |
| `ui` | Reusable presentation components belonging to the feature. |
| `environments` | Build-time, non-secret environment configuration. |
| `styles` | Shared design tokens, global theme and layout styles. |

- Prefer feature-local code; promote it into `shared` only when a genuine reuse case exists.
- Keep components, templates, styles and their `.spec.ts` files together; use consistent kebab-case filenames.
- Keep HTTP request/response contracts typed. Avoid exposing transport details directly to presentation components.
- Use dependency injection for API configuration and services. Keep local state in Signals and asynchronous request/event workflows in RxJS. Introduce a global state library only if complexity justifies it.
- Load feature routes lazily. Use OnPush where appropriate and preserve zoneless compatibility.
- Do not create empty folders or speculative abstractions just to satisfy the target tree.

## API connectivity

The proposed development setup uses `API_BASE_URL` as an injectable configuration token and `/api` as a relative API base URL. Angular CLI's development proxy forwards `/api/**` to the local ASP.NET Core HTTPS endpoint. The actual port is set in `proxy.conf.json` and may be adjusted to match the backend launch profile.

The local proxy is a development convenience, not production infrastructure. Production routing, TLS, authentication and CORS are addressed in their own deployment and security work items. Never place secrets in frontend environment files because they are part of the client build.

## Testing and verification

- Unit tests are colocated with the implementation and executed with Vitest.
- Test HTTP adapters with Angular's HTTP testing utilities, validators and state logic independently, and UI controls through the component test environment.
- Add end-to-end coverage when the first full authenticated workflow is implemented.
- Commit `package-lock.json`; exclude `node_modules/`, `.angular/`, `dist/` and local secrets.
- Verify local build and tests before merging each meaningful change.

## Implementation sequence

1. Initialize the Angular application and verify its build/test workflow.
2. Configure environments, injectable API configuration, HttpClient and development proxy.
3. Add HTTP error handling, application shell, navigation and lazy routes.
4. Establish coding conventions, formatting, linting and frontend test coverage.
5. Implement the initial organization feature through typed data access, pages and forms.
6. Add additional features only through their linked work items.

## References

- Angular coding style guide: https://angular.dev/style-guide
- Build environments: https://angular.dev/tools/cli/environments
- Development server and proxy: https://angular.dev/tools/cli/serve
