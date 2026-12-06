# Data Model: Taskify Kanban Platform

**Feature**: `001-taskify-kanban` | **Date**: 2026-12-05

## Service Boundary: `Taskify.ProjectsService` (Database: `taskify_projects`)

### User (Predefined Reference Data)
| Field | Type | Constraints | Notes |
|-------|------|-------------|-------|
| `Id` | `Guid` | PK | Fixed deterministic GUIDs for the 5 predefined users |
| `DisplayName` | `string` | Required, max 100 | e.g., "Alice (PM)", "Bob (Eng)" |
| `Role` | `UserRole` (enum) | Required | `ProductManager` (1), `Engineer` (2) |

### Project
| Field | Type | Constraints | Notes |
|-------|------|-------------|-------|
| `Id` | `Guid` | PK | |
| `Name` | `string` | Required, 1..120 chars, non-whitespace | Validated & trimmed |
| `Description` | `string?` | Optional, max 1000 chars | |
| `CreatedAt` | `DateTimeOffset` | Required | UTC timestamp |

### TaskItem
| Field | Type | Constraints | Notes |
|-------|------|-------------|-------|
| `Id` | `Guid` | PK | |
| `ProjectId` | `Guid` | FK → `Project.Id`, Required | |
| `Title` | `string` | Required, 1..200 chars, non-whitespace | Validated & trimmed |
| `Description` | `string?` | Optional, max 2000 chars | |
| `Status` | `KanbanStatus` (enum) | Required | `ToDo` (0), `InProgress` (1), `InReview` (2), `Done` (3) |
| `AssigneeId` | `Guid?` | FK → `User.Id`, Optional | |
| `CreatedAt` | `DateTimeOffset` | Required | UTC |
| `UpdatedAt` | `DateTimeOffset` | Required | UTC |

**State Transitions (`KanbanStatus`)**:
- Forward moves (`newStatus > currentStatus`): Allowed for any predefined user.
- Backward moves (`newStatus < currentStatus`): Allowed **only** if active user's role is `ProductManager`.

**Assignment Rules**:
- Initial assignment on creation: Optional, any of the 5 predefined users.
- Reassigning or unassigning an existing task: Allowed **only** if active user is `ProductManager` OR `activeUser.Id == TaskItem.AssigneeId`.

### Comment
| Field | Type | Constraints | Notes |
|-------|------|-------------|-------|
| `Id` | `Guid` | PK | |
| `TaskId` | `Guid` | FK → `TaskItem.Id`, Required | |
| `AuthorId` | `Guid` | FK → `User.Id`, Required | Active user at creation |
| `Body` | `string` | Required, 1..2000 chars, non-whitespace | Validated & trimmed |
| `CreatedAt` | `DateTimeOffset` | Required | UTC |
| `UpdatedAt` | `DateTimeOffset?` | Optional | Set on edit |

**Comment Permissions**:
- Create: Any of the 5 predefined users.
- Edit / Delete: Allowed **only** if `activeUser.Id == Comment.AuthorId` OR `activeUser.Role == ProductManager`.

---

## Service Boundary: `Taskify.NotificationsService` (Database: `taskify_notifications`)

### Notification
| Field | Type | Constraints | Notes |
|-------|------|-------------|-------|
| `Id` | `Guid` | PK | |
| `RecipientUserId` | `Guid` | Required | Target predefined user |
| `ActorUserId` | `Guid` | Required | User who triggered the event |
| `EventType` | `string` | Required, max 64 | e.g., `TaskMoved`, `TaskAssigned`, `CommentAdded` |
| `Message` | `string` | Required, max 500 | Human-readable summary |
| `ProjectId` | `Guid` | Required | |
| `TaskId` | `Guid` | Required | |
| `IsRead` | `bool` | Required, default `false` | |
| `CreatedAt` | `DateTimeOffset` | Required | UTC |
