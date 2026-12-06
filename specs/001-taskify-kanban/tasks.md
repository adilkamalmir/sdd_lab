---

description: "Task list for Taskify Kanban Platform"
---

# Tasks: Taskify Kanban Platform

**Input**: Design documents from `/specs/001-taskify-kanban/`
**Prerequisites**: plan.md (required), spec.md (required for user stories), research.md, data-model.md, contracts/, quickstart.md

**Tests**: Optional — not explicitly requested in spec.md; core validation and build checks are included in Polish.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Initialize .NET Aspire solution, service defaults, and shared contracts

- [X] T001 Create .NET solution `Taskify.sln` and project structure under `src/` and `tests/` per `plan.md`
- [X] T002 Initialize `Taskify.AppHost` with PostgreSQL resource (`taskify_projects`, `taskify_notifications`) and service wiring in `src/Taskify.AppHost/Program.cs`
- [X] T003 [P] Initialize `Taskify.ServiceDefaults` with OpenTelemetry, health checks, and HTTP resilience in `src/Taskify.ServiceDefaults/Extensions.cs`
- [X] T004 [P] Create `Taskify.Shared` with `UserRole` and `KanbanStatus` enums, DTOs, and `X-Taskify-User-Id` header constant in `src/Taskify.Shared/Contracts.cs`

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core database contexts, active-user validation, and error handling required before any user story

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

- [X] T005 Setup `ProjectsDbContext` with Npgsql/EF Core in `src/Taskify.ProjectsService/Data/ProjectsDbContext.cs`
- [X] T006 [P] Setup `NotificationsDbContext` with Npgsql/EF Core in `src/Taskify.NotificationsService/Data/NotificationsDbContext.cs`
- [X] T007 [P] Implement `X-Taskify-User-Id` active-user validation middleware and `ProblemDetails` exception handler in `src/Taskify.ProjectsService/Middleware/ActiveUserMiddleware.cs`
- [X] T008 [P] Implement `NotificationHub` SignalR hub and `POST /api/notifications` + `GET /api/notifications` + `PATCH /api/notifications/{notificationId}/read` endpoints in `src/Taskify.NotificationsService/Program.cs` (citing `data-model.md`: `Notification.Id`, `Notification.RecipientUserId`, `Notification.ActorUserId`, `Notification.EventType`, `Notification.Message`, `Notification.ProjectId`, `Notification.TaskId`, `Notification.IsRead`, `Notification.CreatedAt`)
- [X] T009 [P] Configure Blazor Server (`InteractiveServer`), HttpClient service discovery, and SignalR client in `src/Taskify.Web/Program.cs`

**Checkpoint**: Foundation ready — user story implementation can now begin.

---

## Phase 3: User Story 1 - Select Predefined User & Browse Sample Projects (Priority: P1) 🎯 MVP

**Goal**: Allow switching between the 5 predefined users without login and browsing the 3 seeded sample projects with 4-column Kanban boards.

**Independent Test**: Open `Taskify.Web`, switch between the 5 predefined users, and verify all 3 sample projects and their seeded tasks render across `To Do`, `In Progress`, `In Review`, and `Done`.

- [X] T010 [P] [US1] Create `User` and `Project` EF Core entities in `src/Taskify.ProjectsService/Models/ProjectEntities.cs` (citing `data-model.md`: `User.Id`, `User.DisplayName`, `User.Role`, `Project.Id`, `Project.Name`, `Project.Description`, `Project.CreatedAt`)
- [X] T011 [P] [US1] Create `SeedData` for 5 predefined users (1 Product Manager, 4 Engineers) and 3 sample projects with initial tasks in `src/Taskify.ProjectsService/Data/SeedData.cs`
- [X] T012 [US1] Implement `GET /api/users` and `GET /api/projects` endpoints in `src/Taskify.ProjectsService/Endpoints/ProjectEndpoints.cs`
- [X] T013 [P] [US1] Create `ActiveUserState` service for selecting/switching the active predefined user in `src/Taskify.Web/Services/ActiveUserState.cs`
- [X] T014 [US1] Build `UserSelector` component and `Projects` list page in `src/Taskify.Web/Components/Pages/Projects.razor`

**Checkpoint**: User Story 1 is functional and independently testable.

---

## Phase 4: User Story 2 - Create Projects & Manage Tasks on Kanban Board (Priority: P1)

**Goal**: Enable creating projects, creating tasks, assigning/reassigning tasks (PM or current assignee), and dragging tasks across Kanban columns (forward freely, backward PM-only) with real-time SignalR updates.

**Independent Test**: Create a project, add a task, assign it, drag it forward as an Engineer, verify backward drag is blocked for Engineer and allowed for PM, and verify another browser tab updates in real time.

- [X] T015 [P] [US2] Create `TaskItem` EF Core entity in `src/Taskify.ProjectsService/Models/TaskItem.cs` (citing `data-model.md`: `TaskItem.Id`, `TaskItem.ProjectId`, `TaskItem.Title`, `TaskItem.Description`, `TaskItem.Status`, `TaskItem.AssigneeId`, `TaskItem.CreatedAt`, `TaskItem.UpdatedAt`)
- [X] T016 [P] [US2] Add FluentValidation validators for `CreateProjectRequest`, `CreateTaskRequest`, `UpdateTaskStatusRequest`, and `UpdateTaskAssigneeRequest` in `src/Taskify.ProjectsService/Validators/TaskValidators.cs`
- [X] T017 [US2] Implement `POST /api/projects`, `GET /api/projects/{projectId}/tasks`, `POST /api/projects/{projectId}/tasks`, `PATCH /api/tasks/{taskId}/status` (enforcing PM-only backward moves), and `PATCH /api/tasks/{taskId}/assignee` (enforcing PM or current assignee) in `src/Taskify.ProjectsService/Endpoints/TaskEndpoints.cs`
- [X] T018 [US2] Publish `TaskMoved` and `TaskAssigned` events from `Taskify.ProjectsService` to `Taskify.NotificationsService` in `src/Taskify.ProjectsService/Services/NotificationPublisher.cs`
- [X] T019 [US2] Build `KanbanBoard.razor` and `TaskCard.razor` with HTML5 drag-and-drop, assignee selector, validation error display, and SignalR real-time refresh in `src/Taskify.Web/Components/Pages/KanbanBoard.razor`

**Checkpoint**: User Stories 1 and 2 are both functional and independently testable.

---

## Phase 5: User Story 3 - Comment on Tasks (Priority: P2)

**Goal**: Enable adding comments to any task, and editing/deleting comments restricted to the comment's author or the Product Manager.

**Independent Test**: Post a comment as Engineer 1, verify Engineer 2 cannot edit/delete it, and verify Engineer 1 or the Product Manager can edit/delete it.

- [X] T020 [P] [US3] Create `Comment` EF Core entity in `src/Taskify.ProjectsService/Models/Comment.cs` (citing `data-model.md`: `Comment.Id`, `Comment.TaskId`, `Comment.AuthorId`, `Comment.Body`, `Comment.CreatedAt`, `Comment.UpdatedAt`)
- [X] T021 [P] [US3] Add FluentValidation validator for comment body (non-empty, non-whitespace, max 2000 chars) in `src/Taskify.ProjectsService/Validators/CommentValidators.cs`
- [X] T022 [US3] Implement `GET /api/tasks/{taskId}/comments`, `POST /api/tasks/{taskId}/comments`, `PUT /api/comments/{commentId}`, and `DELETE /api/comments/{commentId}` (enforcing author or PM) in `src/Taskify.ProjectsService/Endpoints/CommentEndpoints.cs`
- [X] T023 [US3] Build `TaskComments.razor` modal/drawer component with add, edit, and delete controls and SignalR updates in `src/Taskify.Web/Components/TaskComments.razor`

**Checkpoint**: All user stories (US1, US2, US3) are independently functional.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Documentation, validation, and end-to-end verification

- [X] T024 [P] Add XML doc comments to all public API endpoints and DTOs per Constitution Principle IV
- [X] T025 [P] Verify `dotnet build` and `dotnet test` pass across `Taskify.sln`
- [X] T026 Run `quickstart.md` end-to-end validation scenarios against running Aspire AppHost

---

## Dependencies & Execution Order

- **Phase 1 (Setup)** → **Phase 2 (Foundational)** → **Phase 3 (US1)** → **Phase 4 (US2)** → **Phase 5 (US3)** → **Phase 6 (Polish)**
- Within each phase, tasks marked `[P]` can run in parallel.
- US2 and US3 both depend on Phase 2 and can be developed in parallel after US1's `User`/`Project` models are in place.

## Parallel Example: User Story 2

```bash
# Run entity and validator creation in parallel:
Task: "T015 [P] [US2] Create TaskItem EF Core entity in src/Taskify.ProjectsService/Models/TaskItem.cs"
Task: "T016 [P] [US2] Add FluentValidation validators in src/Taskify.ProjectsService/Validators/TaskValidators.cs"
```

## Implementation Strategy

- **MVP First**: Complete Phases 1–3 (Setup, Foundational, US1) to validate Aspire orchestration, Postgres seeding, user switching, and 4-column board rendering.
- **Incremental Delivery**: Add US2 (drag-and-drop, role-guarded transitions/reassignment, real-time SignalR) and then US3 (comments with author/PM edit/delete).

## Phase 7: Convergence

- [X] T027 Add missing `@using Microsoft.AspNetCore.Components.Web` and `@using static Microsoft.AspNetCore.Components.Web.RenderMode` directives in `src/Taskify.Web/Components/App.razor` to fix `HeadOutlet` and `InteractiveServer` compile errors per US1/US2 (partial)
- [X] T028 Update `Aspire.Hosting.AppHost` and `Aspire.Hosting.PostgreSQL` package versions in `src/Taskify.AppHost/Taskify.AppHost.csproj` to resolve `NU1903`/`NU1904` security advisories per Constitution I (partial)
- [X] T029 Initialize `_newTaskAssigneeId = null;` in `src/Taskify.Web/Components/Pages/KanbanBoard.razor` to clear `CS0649` compiler warning per T025 (partial)

## Phase 8: Convergence

- [X] T030 Add `<RollForward>Major</RollForward>` to all executable `.csproj` files (`Taskify.AppHost`, `Taskify.ProjectsService`, `Taskify.NotificationsService`, `Taskify.Web`) so the solution runs on the installed .NET 11 runtime per US1/T026 (partial)
- [X] T031 Update `OpenTelemetry.Exporter.OpenTelemetryProtocol` in `src/Taskify.ServiceDefaults/Taskify.ServiceDefaults.csproj` to a patched version to resolve `NU1902` advisory per Constitution I (partial)

## Phase 9: Convergence

- [X] T032 Rename Aspire Postgres database resource names from `taskify_projects`/`taskify_notifications` to `taskify-projects`/`taskify-notifications` in `src/Taskify.AppHost/Program.cs`, `src/Taskify.ProjectsService/Program.cs`, and `src/Taskify.NotificationsService/Program.cs` per US1/T002 (contradicts)

## Phase 10: Convergence

- [X] T033 Create `src/Taskify.AppHost/Properties/launchSettings.json` with `ASPNETCORE_URLS`, `DOTNET_DASHBOARD_OTLP_ENDPOINT_URL`, and `DOTNET_RESOURCE_SERVICE_ENDPOINT_URL` so `dotnet run --project src/Taskify.AppHost` launches the Aspire Dashboard per US1/T002 (missing)

## Phase 11: Convergence

- [X] T034 Set `"ASPIRE_ALLOW_UNSECURED_TRANSPORT": "true"` in `environmentVariables` of the `http` profile (or configure `https` `applicationUrl`) in `src/Taskify.AppHost/Properties/launchSettings.json` so `Taskify.AppHost` starts without `OptionsValidationException` per US1/T002 (partial)

## Phase 12: Convergence

- [X] T035 Wrap `CreateProjectAsync` (and API calls) in `src/Taskify.Web/Components/Pages/Projects.razor` with `try/catch` error handling and ensure `src/Taskify.Web/wwwroot` exists so project creation failures surface clear UI errors instead of crashing the Blazor circuit per FR-003/FR-007/US2 (partial)
- [X] T036 Create xUnit test projects `tests/Taskify.ProjectsService.Tests` and `tests/Taskify.NotificationsService.Tests` (and add to `Taskify.sln`) with API and validation tests covering project creation, task creation/moves/reassignment, comments, and `ActiveUserResolver` per plan: Project Structure / T001 / T025 (missing)
- [X] T037 Create bUnit UI tests in `tests/Taskify.Web.Tests` (and add to `Taskify.sln`) covering `Projects.razor` project creation and user selection per US1/US2/T025 (missing)

## Phase 13: Convergence

- [X] T038 Add `try/catch` error handling and ensure HTML5 drag-and-drop (`ondragover`/`ondrop`) plus accessible column-move controls work reliably in `src/Taskify.Web/Components/Pages/KanbanBoard.razor` per FR-005/US2 (partial)
- [X] T039 Create Robot Framework + SeleniumLibrary UI test suite in `tests/robot/taskify_ui.robot` (with `tests/robot/requirements.txt`) covering predefined user switching, project creation, task creation, forward/backward column moves (Engineer vs PM), task reassignment, and comments, and run it against the running app per US1/US2/US3/T026 (missing)

## Phase 14: Convergence

- [X] T040 Add `app.MapStaticAssets();` in `src/Taskify.Web/Program.cs` (and verify `http://localhost:5100/_framework/blazor.web.js` returns 200 OK) so Blazor InteractiveServer circuits connect and all UI buttons/drag-and-drop work per US1/US2/US3/T009 (partial)

## Phase 15: Convergence

- [X] T041 Retarget `src/Taskify.Web/Taskify.Web.csproj` and `tests/Taskify.Web.Tests/Taskify.Web.Tests.csproj` to `net11.0` (matching the installed .NET 11 SDK/runtime) and add `<ImportMap />` + `@Assets["_framework/blazor.web.js"]` in `src/Taskify.Web/Components/App.razor` so `_framework/blazor.web.js` is emitted in `staticwebassets.endpoints.json` and served with 200 OK, then run `dotnet test` and `robot` until all tests pass per US1/US2/US3/T009/T039 (contradicts)

## Phase 16: Convergence

- [X] T042 Run `Taskify.AppHost` and capture screenshots of the live UI (projects list, Kanban board with tasks, and expanded comments) into `docs/screenshots/` per Constitution IV (missing)
- [X] T043 Create root `README.md` with embedded screenshots, architecture overview, prerequisites, run instructions, user guide, API reference, and test instructions (.NET + Robot Selenium), and add `.venv-robot/` and `tests/robot/results/` to `.gitignore` per Constitution IV (missing)
