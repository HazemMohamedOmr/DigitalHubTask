# DigitalHubTask API

A .NET 10 RESTful API built with Clean Architecture, featuring course enrollment management, JWT authentication, and a fully automated audit trail.

> **Live Demo:** [Click here](https://digitalhubtask.runasp.net/swagger/index.html)

---

## Table of Contents

- [Project Structure](#project-structure)
- [How the Audit System Works](#how-the-audit-system-works)
- [Running Locally](#running-locally)

---

## Project Structure

The solution follows **Clean Architecture** with six projects, each with a distinct responsibility:

```
DigitalHubTask/
├── DigitalHubTask.API/                  # Presentation layer
│   ├── Controllers/                     #   AuthController, CoursesController, AuditLogsController
│   └── Extensions/                      #   Service registration (Swagger, Rate limiting)
│
├── DigitalHubTask.Application/          # Business logic layer
│   ├── UseCases/                        #   MediatR command & query handlers (CQRS)
│   ├── Abstractions/                    #   Service contracts (ICurrentUserService, IJwtService, etc.)
│   └── DTOs/                            #   Request/response & dtos models
│
├── DigitalHubTask.Domian/               # Domain layer
│   └── Models/                          #   Course, Enrollment, AuditLog, ApplicationUser entities
│
├── DigitalHubTask.Infrastructure/       # Infrastructure layer
│   └── BackgroundJobs/                  #   Hangfire wrappers, AuditLogJobService
│
├── DigitalHubTask.Persistence/          # Data access layer
│   ├── Data/                            #   ApplicationDbContext (EF Core + ASP.NET Identity)
│   ├── Configurations/                  #   EF Core fluent configurations per entity
│   ├── Interceptors/                    #   EntitySaveChangesInterceptor (audit stamps + domain events)
│   └── Repository/                      #   UnitOfWork + typed repositories
│
└── DigitalHubTask.SharedKernel/         # Shared abstractions
    │                                    #   BaseEntity<T>, IAuditable, IHasDomainEvent
    └──                                  #   Result pattern, IDomainEvent
```

**Dependency flow:** `API → Application → Domain ← Persistence ← Infrastructure`  
`SharedKernel` is referenced by all layers.

---

## How the Audit System Works

Every data-mutating operation is automatically stamped and logged without any extra code in business logic handlers.

### Audit Stamping (Who created/modified + when)

All domain entities extend `BaseEntity<T>` which implements `IAuditable`:

```
CreatedAt  |  CreatedBy  |  ModifiedAt  |  ModifiedBy
```

These fields are populated automatically by `EntitySaveChangesInterceptor` — an EF Core `SaveChangesInterceptor` registered in the persistence layer. It fires on every `SaveChangesAsync` call and:

- **Added entities** → writes `CreatedAt = UtcNow`, `CreatedBy = <current user ID>`, and auto-generates a GUID ID if the entity has an empty one.
- **Modified entities** → writes `ModifiedAt = UtcNow`, `ModifiedBy = <current user ID>`.

The current user is resolved via `ICurrentUserService`, which reads the user ID from the active `HttpContext` JWT claims.

### Audit Log Records (Full action history)

After `SaveChangesAsync` completes, the interceptor collects and publishes any `IDomainEvent`s raised by the entities. MediatR routes each event to its handler, which enqueues a **Hangfire background job**.

`AuditLogJobService` processes the job and writes an `AuditLog` record:

| Field | Description |
|-------|-------------|
| `UserId` | ID of the user who triggered the action |
| `Action` | Category (e.g. `CREATE`, `UPDATE`, `DELETE`) |
| `ActionName` | Descriptive label (e.g. `CourseEnrolled`) |
| `EntityName` | The entity type affected (e.g. `Course`) |
| `EntityId` | The ID of the changed record |
| `MetaData` | JSON snapshot of the change |

### Full flow

```
HTTP Request
    │
    ▼
MediatR Command Handler
    │  calls IUnitOfWork.SaveAsync()
    ▼
EntitySaveChangesInterceptor
    ├── stamps CreatedAt/By or ModifiedAt/By on IAuditable entities
    ├── SaveChangesAsync() commits to DB
    └── publishes IDomainEvents via MediatR
    │
    ▼
Domain Event Handler
    │  enqueues Hangfire job
    ▼
AuditLogJobService (background)
    │  persists AuditLog record
    ▼
Database (AuditLogs table)
```

Audit logs can be queried via `GET /api/auditlogs/GetAuditLogs` with cursor-based pagination and filters.

### Key files

| File | Role |
|------|------|
| `DigitalHubTask.Persistence/Interceptors/SaveChangesInterceptor.cs` | Stamps audit fields, publishes domain events |
| `DigitalHubTask.SharedKernel/IAuditable.cs` | Auditable interface |
| `DigitalHubTask.Domian/Models/AuditLogs/AuditLog.cs` | Audit log entity |
| `DigitalHubTask.Infrastructure/BackgroundJobs/AuditLogJobService.cs` | Hangfire job processor |
| `DigitalHubTask.Persistence/Repository/Repositories/AuditLogRepository.cs` | Cursor-paginated audit log queries |

---

## Running Locally

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local instance or SQL Express)

### Steps

**1. Clone the repository**

```bash
git clone <repo-url>
cd DigitalHubTask
```

**2. Configure the connection string**

Open `DigitalHubTask.API/appsettings.Development.json` and set your SQL Server connection:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=DigitalHubTaskDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

The default value above works out of the box for a local SQL Server instance.

**3. Run the API**

```bash
cd DigitalHubTask.API
dotnet run
```

Or with hot reload:

```bash
dotnet watch run
```

**4. Database initialization**

On first startup the app automatically:
- Runs all EF Core migrations (creates the database and schema)
- Seeds default roles: `Student`
- Seeds some `Courses`
- Creates a default user account:

| Field | Value |
|-------|-------|
| Email | `Student@DigitalHubTask.com` |
| Password | `P@ssw0rd123` |
| Role | Student |

**5. Explore the API**

| URL | Description |
|-----|-------------|
| `https://localhost:7125/swagger` | Swagger UI |
| `https://localhost:7125/hangfire` | Hangfire dashboard |
| `https://localhost:7125/health` | Health check |

> **Swagger authorization:** After logging in, click **Authorize** and paste the JWT token directly — no `Bearer ` prefix required.

### Available Endpoints

| Group | Method | Endpoint | Auth |
|-------|--------|----------|------|
| Auth | POST | `/api/auth/Register` | Public |
| Auth | POST | `/api/auth/Login` | Public |
| Auth | POST | `/api/auth/RefreshToken` | Public |
| Auth | POST | `/api/auth/Logout` | Required |
| Courses | POST | `/api/courses/CreateCourse` | Required |
| Courses | GET | `/api/courses/GetCourses` | Required |
| Courses | POST | `/api/courses/EntrollCourse` | Student role |
| Courses | GET | `/api/courses/MyEnrollments` | Student role |
| Audit Logs | GET | `/api/auditlogs/GetAuditLogs` | Required |

> Auth endpoints are rate-limited to **5 requests/minute**. All endpoints share a global limit of **100 requests/minute**.
