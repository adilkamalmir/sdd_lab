# Research: Taskify Kanban Platform

**Feature**: `001-taskify-kanban` | **Date**: 2026-12-05

## 1. Orchestration & Microservices (.NET Aspire)

- **Decision**: Use .NET 9 with .NET Aspire (`Taskify.AppHost` and `Taskify.ServiceDefaults`) to orchestrate two domain microservices (`Taskify.ProjectsService`, `Taskify.NotificationsService`), a Blazor Server frontend (`Taskify.Web`), and PostgreSQL databases.
- **Rationale**: Satisfies Constitution Principle III (Microservices Architecture) with clean service discovery, health checks, OpenTelemetry observability, and isolated Postgres databases per service (`taskify_projects` and `taskify_notifications`).
- **Alternatives considered**:
  - *Single monolith API*: Rejected because it violates Constitution Principle III (independently deployable, loosely coupled microservices).
  - *Docker Compose only*: Rejected because .NET Aspire provides native local orchestration, service discovery, and telemetry out of the box.

## 2. Database & Persistence (PostgreSQL + EF Core)

- **Decision**: Use PostgreSQL via `Aspire.Npgsql.EntityFrameworkCore.PostgreSQL` with separate logical databases per microservice.
- **Rationale**: Enforces strict database-per-service isolation (no shared tables or cross-service joins) while using a single Postgres container in local development. EF Core provides strong typing, migrations, and parameterized queries against SQL injection.
- **Alternatives considered**:
  - *In-memory / SQLite*: Rejected because user requested Postgres and production parity requires relational constraints and migrations.

## 3. Real-Time Updates & Drag-and-Drop (Blazor Server + SignalR)

- **Decision**: Use Blazor Server (`InteractiveServer` render mode) with HTML5 drag-and-drop events (`ondragstart`, `ondrop`, `ondragover`) on Kanban column/card components, backed by SignalR in `Taskify.NotificationsService` for cross-client real-time board and notification updates.
- **Rationale**: Blazor Server maintains a persistent SignalR circuit for UI interactivity, and subscribing `Taskify.Web` to `Taskify.NotificationsService`'s SignalR hub ensures that when one user moves a task, reassigns it, or adds a comment, all other connected sessions update immediately without polling.
- **Alternatives considered**:
  - *Blazor WebAssembly*: Rejected because user explicitly specified Blazor Server.
  - *Polling REST endpoints*: Rejected because it adds latency and unnecessary load compared to SignalR push.

## 4. Input Validation & Security Posture (Phase 1 No-Login)

- **Decision**: Enforce server-side input validation using DataAnnotations + FluentValidation on all API endpoints, returning RFC 7807 `ProblemDetails` without internal stack traces. Pass the active predefined user ID via an `X-Taskify-User-Id` header from `Taskify.Web` to backend services, validated against the 5 predefined users on every request.
- **Rationale**: Satisfies Constitution Principles I (Security-First) and II (Mandatory Input Validation). Even without login in Phase 1, role-based rules (e.g., PM-only backward column moves, author/PM comment edit/delete, PM/assignee task reassignment) are enforced server-side.
- **Alternatives considered**:
  - *Client-side-only role checks*: Rejected because it violates Constitution Principle I (defense-in-depth).
