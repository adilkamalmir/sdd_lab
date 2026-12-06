# Implementation Plan: Taskify Kanban Platform

**Branch**: `001-taskify-kanban` | **Date**: 2026-12-05 | **Spec**: [spec.md](file:///Users/adilmir/sdd_lab/sdd_lab/specs/001-taskify-kanban/spec.md)

**Input**: Feature specification from `/specs/001-taskify-kanban/spec.md`

## Summary

Build Taskify as a .NET Aspire-orchestrated microservices platform with PostgreSQL persistence, exposing REST APIs for projects/tasks/comments (`Taskify.ProjectsService`) and notifications/real-time events (`Taskify.NotificationsService`), and a Blazor Server frontend (`Taskify.Web`) featuring HTML5 drag-and-drop Kanban boards and SignalR-powered real-time updates.

## Technical Context

**Language/Version**: C# / .NET 9
**Primary Dependencies**: .NET Aspire, ASP.NET Core Minimal APIs / Controllers, Blazor Server (`InteractiveServer`), SignalR, Entity Framework Core + Npgsql, FluentValidation
**Storage**: PostgreSQL (via `Aspire.Npgsql.EntityFrameworkCore.PostgreSQL`), isolated databases per service (`taskify_projects`, `taskify_notifications`)
**Testing**: xUnit, `Aspire.Hosting.Testing`, `Microsoft.AspNetCore.Mvc.Testing`, bUnit (Blazor components)
**Target Platform**: Linux/macOS containers via .NET Aspire
**Project Type**: Distributed web application (microservices + Blazor Server frontend)
**Performance Goals**: Board load < 3s (SC-001), end-to-end task workflow < 60s (SC-002), real-time SignalR propagation < 500ms
**Constraints**: No login in Phase 1 (predefined user selector via `X-Taskify-User-Id` header), server-side role/ownership enforcement, strict input validation with non-leaking `ProblemDetails`
**Scale/Scope**: 5 predefined users (1 PM, 4 Engineers), 3 seeded sample projects, 4 fixed Kanban columns

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **I. Security-First Architecture (NON-NEGOTIABLE)**: PASS — Server-side validation of `X-Taskify-User-Id` against the 5 predefined users; role and ownership checks enforced at API boundaries (PM-only backward column moves, author/PM comment edit/delete, PM/assignee task reassignment).
- **II. Mandatory Input Validation**: PASS — All API endpoints validate and sanitize inputs via FluentValidation + DataAnnotations, returning RFC 7807 `ProblemDetails` without internal details.
- **III. Microservices Architecture**: PASS — `Taskify.ProjectsService` and `Taskify.NotificationsService` are independently deployable services with separate Postgres databases and HTTP/SignalR contracts.
- **IV. Comprehensive Documentation**: PASS — OpenAPI specs in `contracts/`, XML doc comments on public APIs, and `quickstart.md` validation guide.

*Post-Design Re-Check*: All Phase 1 artifacts (`data-model.md`, `contracts/projects-api.yaml`, `contracts/notifications-api.yaml`, `quickstart.md`) preserve service isolation, input validation, and role-based authorization.

## Project Structure

### Documentation (this feature)

```text
specs/001-taskify-kanban/
├── plan.md              # This file (/speckit-plan command output)
├── research.md          # Phase 0 output
├── data-model.md        # Phase 1 output
├── quickstart.md        # Phase 1 output
├── contracts/           # Phase 1 output
│   ├── projects-api.yaml
│   └── notifications-api.yaml
└── tasks.md             # Phase 2 output (/speckit-tasks command)
```

### Source Code (repository root)

```text
src/
├── Taskify.AppHost/               # .NET Aspire orchestrator (Postgres + services + Web)
├── Taskify.ServiceDefaults/       # Shared OpenTelemetry, health checks, resilience
├── Taskify.Shared/                # Shared DTOs, enums, validation constants
├── Taskify.ProjectsService/       # REST API + EF Core (taskify_projects DB)
├── Taskify.NotificationsService/  # REST API + SignalR hub + EF Core (taskify_notifications DB)
└── Taskify.Web/                   # Blazor Server UI (drag-and-drop Kanban + SignalR client)

tests/
├── Taskify.ProjectsService.Tests/
├── Taskify.NotificationsService.Tests/
└── Taskify.Integration.Tests/
```

**Structure Decision**: Multi-project .NET Aspire solution under `src/` and `tests/` to cleanly separate the orchestrator, shared defaults/contracts, two domain microservices, and the Blazor Server frontend.

## Complexity Tracking

No Constitution Check violations.
