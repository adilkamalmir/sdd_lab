# Quickstart Validation Guide: Taskify Kanban Platform

**Feature**: `001-taskify-kanban` | **Date**: 2026-12-05

## Prerequisites

- .NET 9 SDK
- .NET Aspire workload (`dotnet workload install aspire` or Aspire SDK)
- Docker / Podman (for PostgreSQL container managed by .NET Aspire)

## Run Locally

From the repository root:

```bash
dotnet run --project src/Taskify.AppHost
```

The Aspire Dashboard will open, showing:
- `postgres` (with `taskify_projects` and `taskify_notifications` databases)
- `projects-service` (REST API for projects, tasks, comments)
- `notifications-service` (REST API + SignalR hub for real-time updates)
- `taskify-web` (Blazor Server UI)

## End-to-End Validation Scenarios

1. **Predefined Users & Sample Projects (US1)**:
   - Open `taskify-web` URL from Aspire Dashboard.
   - Verify 5 predefined users (1 Product Manager, 4 Engineers) appear in the user selector without a login screen.
   - Verify 3 sample projects are listed and each opens a 4-column Kanban board (`To Do`, `In Progress`, `In Review`, `Done`).

2. **Task Creation, Assignment & Column Transitions (US2 + Clarifications)**:
   - Select an Engineer profile, create a task in `To Do`, and drag it forward to `In Progress` → succeeds.
   - As an Engineer, attempt to drag the task backward from `In Progress` to `To Do` → rejected with a clear role-restriction message.
   - Switch to the Product Manager profile and drag the task backward to `To Do` → succeeds.
   - Attempt to reassign a task assigned to another Engineer while active as an Engineer → rejected; switch to the assignee or Product Manager → succeeds.

3. **Comments & Permissions (US3 + Clarifications)**:
   - Post a comment on a task as Engineer 1 → appears with author name and timestamp.
   - Switch to Engineer 2 and attempt to edit/delete Engineer 1's comment → rejected/hidden.
   - Switch to Product Manager and edit/delete the comment → succeeds.

4. **Real-Time Updates**:
   - Open `taskify-web` in two browser tabs. Move a task or post a comment in Tab 1 → Tab 2 updates automatically via SignalR without manual refresh.

## Automated Tests

```bash
dotnet test
```
