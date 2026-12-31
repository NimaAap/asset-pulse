# AssetPulse — Backend Architecture

**Status:** Initial backend milestone implemented and verified locally by the project owner. This document describes the established architecture and its current limitations; it is not a production-readiness or performance claim.

## 1. Overview

AssetPulse is an industrial asset monitoring platform. The backend is an ASP.NET Core 10 application with a modular, layered foundation. The first implemented business capability is Organization management: create, rename, retrieve by ID, and retrieve a paginated list.

The initial design uses a modular monolith, Onion Architecture and selected Domain-Driven Design and CQRS patterns. This keeps domain decisions independent of persistence and presentation while allowing the application to evolve incrementally.

## 2. Technology baseline

| Concern | Implementation |
| --- | --- |
| Runtime and API | .NET 10, ASP.NET Core Web API, controllers |
| Domain modeling | Entities, aggregate roots, value objects, domain events |
| Application use cases | Custom CQRS dispatcher, command and query handlers |
| Validation | FluentValidation and domain invariants |
| Persistence | EF Core, Npgsql, PostgreSQL 17 |
| Transactions | Unit of Work with tracked entities and domain event dispatch |
| Dependency injection | Microsoft.Extensions.DependencyInjection |
| Error handling | IExceptionHandler, Problem Details |
| Logging | ILogger<T>, structured message templates, default host providers |
| API documentation | Native OpenAPI generation, Swagger UI in Development |
| Local infrastructure | Docker Compose, persistent PostgreSQL volume |
| Automated testing | NUnit, NSubstitute, WebApplicationFactory, Testcontainers.PostgreSql |
| Source control | GitHub, Azure Boards traceability, task branches and pull requests |

## 3. Solution structure

The solution is located under `backend/AssetPulse/`. The following tree highlights the implemented projects and key files; generated files and less relevant items are omitted. The feature folders grow as new capabilities are implemented.

```text
backend/
└── AssetPulse/
    ├── AssetPulse.slnx
    ├── AssetPulse.Domain/
    │   ├── Common/
    │   │   ├── Entity.cs
    │   │   ├── AggregateRoot.cs
    │   │   ├── ValueObject.cs
    │   │   └── IDomainEvent.cs
    │   └── Organizations/
    │       ├── Organization.cs
    │       └── Events/
    │           ├── OrganizationCreatedDomainEvent.cs
    │           └── OrganizationRenamedDomainEvent.cs
    ├── AssetPulse.Application/
    │   ├── Common/
    │   │   ├── CQRS/
    │   │   ├── Exceptions/
    │   │   │   └── NotFoundException.cs
    │   │   └── Interfaces/
    │   │       ├── Events/
    │   │       └── Persistence/
    │   ├── Organizations/
    │   │   ├── Commands/
    │   │   │   ├── CreateOrganization/
    │   │   │   └── UpdateOrganization/
    │   │   ├── Queries/
    │   │   │   ├── GetOrganizationById/
    │   │   │   └── GetOrganizations/
    │   │   ├── Dtos/
    │   │   │   └── OrganizationDto.cs
    │   │   └── Interfaces/
    │   │       └── IOrganizationRepository.cs
    │   └── DependencyInjection.cs
    ├── AssetPulse.Infrastructure/
    │   ├── Events/
    │   │   └── DomainEventDispatcher.cs
    │   ├── Persistence/
    │   │   ├── AssetPulseDbContext.cs
    │   │   ├── UnitOfWork.cs
    │   │   ├── Configurations/
    │   │   │   └── OrganizationConfiguration.cs
    │   │   ├── Migrations/
    │   │   └── Repositories/
    │   │       ├── Repository.cs
    │   │       └── OrganizationRepository.cs
    │   └── DependencyInjection.cs
    ├── AssetPulse.Api/
    │   ├── Contracts/
    │   │   └── Organizations/
    │   ├── Controllers/
    │   │   └── OrganizationsController.cs
    │   ├── ExceptionHandling/
    │   │   └── GlobalExceptionHandler.cs
    │   ├── Properties/
    │   │   └── launchSettings.json
    │   ├── appsettings.json
    │   ├── appsettings.Development.json
    │   ├── AssetPulse.Api.http
    │   └── Program.cs
    ├── AssetPulse.UnitTests/
    │   ├── Domain/
    │   │   ├── Common/
    │   │   └── Organizations/
    │   └── Application/
    │       ├── CQRS/
    │       └── Organizations/
    │           ├── Commands/
    │           └── Queries/
    └── AssetPulse.IntegrationTests/
        ├── Infrastructure/
        │   ├── CustomWebApplicationFactory.cs
        │   └── IntegrationTestBase.cs
        └── Api/
            └── Organizations/
                └── OrganizationEndpointsTests.cs
```

## 4. Onion Architecture and dependency direction

Compile-time dependencies point toward the application core. The diagram shows project references, not the direction of runtime HTTP requests.

```mermaid
flowchart TD
    API[AssetPulse.Api] --> APP[AssetPulse.Application]
    API --> INFRA[AssetPulse.Infrastructure]
    INFRA --> APP
    INFRA --> DOMAIN[AssetPulse.Domain]
    APP --> DOMAIN
```

| Project | Responsibility | Dependencies |
| --- | --- | --- |
| Domain | Business entities, behavior, invariants, domain events and value objects | No dependency on other solution layers |
| Application | Use cases, CQRS contracts/handlers, validation, DTOs and persistence abstractions | Domain |
| Infrastructure | Database access, EF Core mappings, migrations, repository and Unit of Work implementations and event dispatching | Application and Domain |
| API | HTTP contracts, endpoint routing, status codes, OpenAPI and composition root | Application and Infrastructure |

The Application layer defines interfaces such as `IRepository<T>`, `IOrganizationRepository` and `IUnitOfWork`. Infrastructure implements those interfaces. At runtime, dependency injection supplies implementations to Application handlers. This is dependency inversion: Application is not coupled to EF Core or PostgreSQL.

## 5. Domain model

### Shared abstractions

- `Entity`: GUID identity and identity-based equality, including entity type.
- `AggregateRoot`: encapsulated domain behavior and collection of pending domain events.
- `ValueObject`: equality based on value components rather than an entity identifier.
- `IDomainEvent`: domain occurrence contract with a UTC timestamp.

### Organization aggregate

`Organization` is the first implemented aggregate root. A static factory method (`Create`) controls construction. `Rename` is the public operation for changing the name; direct property mutation is not exposed.

Current invariants:

- A non-empty GUID identifies each organization.
- The organization name is required and trimmed; the current maximum length is 200 characters.
- Renaming to the same normalized name produces no new rename event.
- Creation and actual rename operations record `OrganizationCreatedDomainEvent` and `OrganizationRenamedDomainEvent` respectively.

Name uniqueness, deletion rules, branch relationships and tenant-level authorization are not part of this initial implementation. They must be defined as business requirements before being enforced.

## 6. Application layer and CQRS

The application separates commands that change state from queries that retrieve state. This is logical CQRS: commands and queries use the same PostgreSQL database; separate read/write stores are not implemented.

| Use case | Type | Result |
| --- | --- | --- |
| CreateOrganization | Command | New organization ID |
| UpdateOrganization | Command | No content on successful update |
| GetOrganizationById | Query | Organization DTO or not-found exception |
| GetOrganizations | Query | Sorted, paginated list of organization DTOs |

`ICqrsDispatcher` is the entry point used by controllers. It resolves the matching handler through dependency injection and executes applicable FluentValidation validators before handler execution. The dispatcher currently requires exactly one handler for a command or query and detects missing or duplicate handler registrations. Assembly scanning registers handlers and validators.

The custom dispatcher avoids an external mediator dependency. This is a deliberate engineering choice; the implementation has a smaller feature scope than a mature general-purpose mediator library. Cross-cutting behaviors should be added only when justified and covered by tests.

### Validation and error boundaries

HTTP requests are mapped into application commands and queries. FluentValidation checks request parameters, while the domain model independently enforces its own invariants. Domain entities are not returned directly from API endpoints: read results use application DTOs and incoming requests use separate HTTP contracts.

## 7. Persistence and transactions

`AssetPulseDbContext` uses EF Core Code First with the Npgsql PostgreSQL provider. Entity configuration and migrations belong to Infrastructure.

- `Repository<T>` is an abstract generic persistence implementation for aggregate roots.
- `IOrganizationRepository` and `OrganizationRepository` provide an explicit aggregate-specific persistence boundary and a place for dedicated queries when needed.
- Generic queries support filters, includes, ordering and bounded pagination. The initial Organization list is sorted by name and uses an offset/limit contract (`skip`, `take`); the maximum requested page size is 100.
- Tracked entities allow `Rename` to be persisted through the Unit of Work without a separate repository `Update` operation.
- Repositories do not independently commit changes; the Unit of Work owns the save boundary.

The initial EF Core migration creates the `organizations` table and the EF migration history table. Organization mapping uses the domain-generated identifier and enforces the name length in the schema. No database-level name uniqueness constraint has been introduced.

### Domain event lifecycle

```mermaid
sequenceDiagram
    participant H as Command Handler
    participant A as Aggregate Root
    participant U as Unit of Work
    participant D as Domain Event Dispatcher
    participant DB as PostgreSQL
    H->>A: Create or rename
    A-->>H: Record pending domain event
    H->>U: SaveChangesAsync
    U->>D: Dispatch pending domain events
    D-->>U: Complete in-process handlers
    U->>DB: EF Core SaveChangesAsync
    DB-->>U: Save succeeds
    U->>A: Clear dispatched domain events
    U-->>H: Return result
```

The current event mechanism dispatches in-process domain events before EF Core saves changes, using the current scope. It must not be used to publish irreversible external side effects before the database commit. Durable cross-process delivery, transactional outbox, retries, idempotency and message-broker integration are future work items, not features of this baseline. The existence of domain event records does not imply that business-specific subscriber behavior has been implemented.

## 8. HTTP API and request flow

```mermaid
flowchart TD
    CLIENT[HTTP Client] --> CONTROLLER[OrganizationsController]
    CONTROLLER --> DISPATCHER[CQRS Dispatcher]
    DISPATCHER --> VALIDATION[FluentValidation]
    VALIDATION --> HANDLER[Command or Query Handler]
    HANDLER --> DOMAIN[Organization Aggregate]
    HANDLER --> REPO[IOrganizationRepository]
    REPO --> EF[EF Core DbContext]
    HANDLER --> UOW[IUnitOfWork - commands only]
    UOW --> EF
    EF --> DB[(PostgreSQL)]
```

| Method | Endpoint | Success response |
| --- | --- | --- |
| POST | `/api/organizations` | 201 Created, new organization ID and Location header |
| PUT | `/api/organizations/{id}` | 204 No Content |
| GET | `/api/organizations/{id}` | 200 OK, organization DTO |
| GET | `/api/organizations?skip=0&take=100` | 200 OK, paginated DTO list |
| GET | `/health` | 200 OK when the configured liveness check is healthy |

Swagger UI (`/swagger`) consumes the native OpenAPI document (`/openapi/v1.json`) in the Development environment. Sample requests are maintained in `AssetPulse.Api.http` for manual API verification.

### Error handling and logging

| Scenario | HTTP response |
| --- | --- |
| Invalid request | 400, validation problem details |
| Unknown organization ID | 404, problem details |
| Unexpected exception | 500, generic problem details without internal stack trace |

`GlobalExceptionHandler` centralizes exception mapping and correlates responses and diagnostic messages using the request trace identifier. Expected validation/not-found conditions are distinguished from unexpected system failures. `ILogger<T>` with structured message templates is the logging abstraction; no direct Elasticsearch dependency is embedded in business logic.

Centralized log storage, log retention, distributed tracing and richer health/readiness checks are future improvements. The `/health` endpoint is currently a liveness check, not proof of database readiness.

## 9. Local development infrastructure

```mermaid
flowchart LR
    A[ASP.NET Core API on local host] -->|Npgsql - localhost:5432| P[PostgreSQL 17 container]
    P --> V[(Named persistent volume)]
```

The repository-level `compose.yaml` defines the PostgreSQL service, a persistent volume, a bounded health check and a host port binding on loopback. A local `.env` supplies the database password and is excluded from Git. The committed `.env.example` contains a placeholder, not a real credential. ASP.NET Core uses User Secrets for the local connection string.

Run the PostgreSQL service from the repository root with `docker compose up -d postgres`. Apply migrations as an explicit development or release step; do not silently provision or migrate production databases at application startup. Containerized backend/frontend deployment and reverse proxy configuration are separate engineering tasks.

## 10. Testing strategy and current evidence

| Test level | Project | Dependencies and scope |
| --- | --- | --- |
| Unit | AssetPulse.UnitTests | NUnit and NSubstitute; domain rules, CQRS dispatch, handler interactions and validators; no real database |
| Integration | AssetPulse.IntegrationTests | NUnit, WebApplicationFactory, Testcontainers.PostgreSql and real EF Core migrations; API request-to-database scenarios |

The test projects are separate to isolate dependencies, allow fast feedback from unit tests, and permit separate CI execution. Integration tests use a temporary PostgreSQL container with a test-only database and generated credentials. The factory supplies the connection string before the host initializes. The test code verifies the expected connection, applies migrations and resets organization data between test cases. The temporary server and container are disposed when the fixture completes.

Project-owner-reported local milestone results:

| Category | Passed |
| --- | ---: |
| Foundation unit tests | 17 |
| Organization domain unit tests | 11 |
| Organization application unit tests | 24 |
| Organization API integration tests | 9 |
| **Total** | **61** |

Coverage metrics, load-test results and automated CI evidence have not been established by this milestone. Integration tests verify creation/retrieval, update, validation errors, not-found responses, sorting and pagination using actual PostgreSQL persistence. They do not establish all concurrency, transaction failure, security or production deployment properties.

## 11. Architectural decisions and trade-offs

| Decision | Rationale | Trade-off / revisit trigger |
| --- | --- | --- |
| Modular monolith first | Reduce deployment and operational complexity while preserving logical separation | Extract services only when clear independent scaling, ownership or reliability needs arise |
| Onion Architecture | Keep business rules independent of frameworks and adapters | More interfaces and files; avoid speculative abstractions |
| Domain behavior on aggregates | Centralize invariants and prevent uncontrolled mutation | Define aggregate boundaries as business workflows evolve |
| Custom CQRS dispatcher | Explicit handler contracts and validation with minimal mediator dependency | Requires ongoing maintenance and tests for new pipeline behavior |
| Repository and Unit of Work | Encapsulate persistence access and commit boundaries | EF Core already offers related abstractions; retain only where they simplify actual use cases |
| PostgreSQL with EF Core | Reproducible, relational persistence and code-first migrations | Assess indexes, projections and query performance using measured workloads |
| Real PostgreSQL integration tests | Detect provider and migration behavior that mocks cannot exercise | Slower tests and Docker dependency; execute separately when appropriate |
| Separate HTTP contracts and DTOs | Avoid coupling API transport directly to command internals or domain entities | Mapping and contract maintenance required |

## 12. Known limitations and next steps

- Authentication, authorization, organizational/branch isolation and public deployment hardening are not yet implemented. The current API is intended for local development only.
- The Organization aggregate is the initial vertical slice; branches, devices, sensors, telemetry, alarms and notifications are planned capabilities.
- Query pagination is offset-based and currently returns a list rather than a total-count envelope. A richer pagination contract should follow actual UI requirements.
- No production concurrency strategy, idempotency mechanism, outbox, Kafka or Redis integration has been verified.
- Elasticsearch-backed centralized logging, distributed tracing and metrics are planned separately.
- A backend/frontend CI/CD pipeline, containerized application deployment and reproducible release process are separate work items. Azure cloud deployment remains subject to a zero-personal-spend cost gate.
- The dependency boundaries and architecture should be revisited as business features grow. The documentation and tests must evolve with the implementation.

## 13. Source control and traceability

GitHub is the source-code authority; Azure Boards tracks work. Development uses task branches named `{task-id}_NA_shortdescription`, linked commits and pull requests containing `AB#<task-id>`. Task branches are merged into `develop`; verified milestones are merged into protected `main` while preserving meaningful commit history.

Relevant work items: AB#8 (backend foundation), AB#20 (Organization domain), AB#21 (persistence), AB#22 (CQRS and REST API), AB#23 (integration tests), AB#24 (Swagger and OpenAPI).
