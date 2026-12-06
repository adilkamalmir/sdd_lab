# Taskify Kanban Platform

Taskify is a .NET Aspire-orchestrated team productivity platform where predefined team members create projects, create and assign tasks, collaborate via task comments, and move cards across a four-column Kanban board (`ToDo`, `InProgress`, `InReview`, `Done`) with real-time SignalR updates.

## Screenshots

### Projects & User Selector
![Projects List and User Selector](docs/screenshots/projects-list.png)

### Kanban Board
![Kanban Board](docs/screenshots/kanban-board.png)

### Task Comments
![Task Comments](docs/screenshots/task-comments.png)

---

## Features & Role Rules

- **No-login Profile Switching**: Switch freely between 5 predefined users (1 Product Manager: `Alice (PM)`, and 4 Engineers: `Bob`, `Charlie`, `Diana`, `Evan`).
- **Pre-seeded Workspace**: Starts with 3 sample projects (`Taskify Platform`, `Mobile Companion`, `Observability & SRE`) and initial tasks distributed across Kanban columns.
- **Project & Task Management**: Create new projects and tasks with server-side FluentValidation checks.
- **Forward-Only Rework Guardrails**:
  - Any user can move tasks **forward** (`ToDo` → `InProgress` → `InReview` → `Done`).
  - Moving a task **backward** to an earlier column requires the **Product Manager** role.
- **Assignment Controls**: Reassigning or unassigning an existing task is restricted to the **Product Manager** or the task's **current assignee**.
- **Comment Permissions**: Any user can post comments; editing or deleting a comment is restricted to the **comment author** or the **Product Manager**.
- **Real-Time Updates**: Changes propagate across clients via `Taskify.NotificationsService` SignalR hub (`/hubs/notifications`).

---

## Architecture & Repository Layout

```text
src/
├── Taskify.AppHost/               # .NET Aspire orchestrator (PostgreSQL + services + Web)
├── Taskify.ServiceDefaults/       # OpenTelemetry, health checks, service discovery, resilience
├── Taskify.Shared/                # Shared DTOs, enums (UserRole, KanbanStatus), header constants
├── Taskify.ProjectsService/       # Minimal API + EF Core (taskify-projects PostgreSQL DB)
├── Taskify.NotificationsService/  # Minimal API + SignalR hub + EF Core (taskify-notifications DB)
└── Taskify.Web/                   # Blazor InteractiveServer UI (drag-and-drop & move controls)

tests/
├── Taskify.ProjectsService.Tests/ # xUnit tests for seed data, validators, user resolver, EF persistence
├── Taskify.NotificationsService.Tests/ # xUnit tests for notification persistence
├── Taskify.Web.Tests/             # bUnit component tests for Projects.razor
└── robot/                         # Robot Framework + SeleniumLibrary end-to-end UI tests
```

---

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (`.NET 11` SDK installed; `Taskify.Web` targets `net11.0`, backend services target `net9.0` with `<RollForward>Major</RollForward>`)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) or Podman running (for Aspire-managed PostgreSQL)
- Optional (for UI end-to-end tests): Python 3.10+ and Google Chrome

---

## Running the Application

Start the entire distributed application from the repository root:

```bash
dotnet run --project src/Taskify.AppHost
```

### Default Local Endpoints

| Service | URL | Notes |
|---------|-----|-------|
| **Taskify Web UI** | `http://localhost:5100` | Main Blazor Kanban application |
| **Projects Service API** | `http://localhost:5101` | REST API for users, projects, tasks, comments |
| **Notifications Service** | `http://localhost:5102` | REST API + SignalR hub (`/hubs/notifications`) |
| **Aspire Dashboard** | `https://localhost:15001` | Login token URL is printed in the terminal |

*(Note: Ports `5100`–`5102` are configured in each service's `Properties/launchSettings.json` to avoid macOS AirPlay Receiver on port `5000`.)*

---

## How to Use Taskify

1. **Select a User Profile**: Open `http://localhost:5100` and pick any of the 5 predefined users from the **Active User** dropdown (`Alice (PM)` or an `Engineer`).
2. **Browse or Create a Project**: Click any sample project to open its board, or enter a project name and optional description and click **Create**.
3. **Create a Task**: On a project's Kanban board, enter a title, optionally choose an assignee, and click **Add Task**.
4. **Move Tasks Across Columns**:
   - Drag and drop a task card onto a target column, **or** use the **Move** dropdown on the card.
   - Moving backward (e.g., `InProgress` → `ToDo`) requires `Alice (PM)`; Engineers receive a validation error if they attempt a backward move.
5. **Reassign Tasks**: Use the **Assignee** dropdown on a task card (allowed for the Product Manager or current assignee).
6. **Comment on Tasks**: Click **Comments (N)** on any task card to expand comments, write a note, and click **Post** (authors and the PM can delete comments).

---

## API Overview

All mutating endpoints in `Taskify.ProjectsService` require the `X-Taskify-User-Id` header matching one of the 5 seeded user IDs (`11111111-1111-1111-1111-111111111111` for `Alice (PM)`, `22222222-...` through `55555555-...` for Engineers).

- `GET /api/users` — List predefined users
- `GET /api/projects` — List projects
- `POST /api/projects` — Create a project
- `GET /api/projects/{projectId}/tasks` — List tasks for a project
- `POST /api/projects/{projectId}/tasks` — Create a task
- `PATCH /api/tasks/{taskId}/status` — Move task to another Kanban column
- `PATCH /api/tasks/{taskId}/assignee` — Reassign or unassign a task
- `GET /api/tasks/{taskId}/comments` — List comments for a task
- `POST /api/tasks/{taskId}/comments` — Add a comment
- `PUT /api/comments/{commentId}` — Edit a comment
- `DELETE /api/comments/{commentId}` — Delete a comment

Full OpenAPI specs are in [specs/001-taskify-kanban/contracts/](specs/001-taskify-kanban/contracts/).

---

## Running Automated Tests

### 1. .NET Unit & Component Tests

```bash
dotnet test Taskify.sln --disable-build-servers
```

### 2. Selenium / Robot Framework UI End-to-End Tests

With `dotnet run --project src/Taskify.AppHost` running:

```bash
python3 -m venv .venv-robot
source .venv-robot/bin/activate
pip install -r tests/robot/requirements.txt
robot --outputdir tests/robot/results tests/robot/taskify_ui.robot
```

Test reports (`report.html`, `log.html`) are generated under `tests/robot/results/`.

---

## Specification & Design Artifacts

- [Feature Specification](specs/001-taskify-kanban/spec.md)
- [Implementation Plan](specs/001-taskify-kanban/plan.md)
- [Data Model](specs/001-taskify-kanban/data-model.md)
- [Quickstart Guide](specs/001-taskify-kanban/quickstart.md)
- [Tasks Checklist](specs/001-taskify-kanban/tasks.md)
