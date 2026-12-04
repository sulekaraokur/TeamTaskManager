# TeamTaskManager

A team project and task management app built with **ASP.NET Core (.NET 10)**: a REST API with JWT authentication and real-time notifications, and a Razor Pages web client.

Teams create projects, invite members with roles, plan work on a board of tasks, assign tasks, comment on them and get notified as things change.

<!-- Add a screenshot here: save one as docs/dashboard.png and uncomment the next line -->
<!-- ![Dashboard](docs/dashboard.png) -->

## Features

- **Accounts:** registration and login, passwords hashed with BCrypt, JWT bearer tokens
- **Projects and members:** project-level roles (Admin, Manager, Member) with permission checks
- **Tasks:** status (To do, In progress, Review, Done), priority, due date and assignee, with pagination
- **Comments** on tasks
- **Real-time notifications** over SignalR
- **Web client:** dashboard, my tasks, calendar, project overview, task board, team and settings pages

## Architecture

```
TeamTaskManager.sln
├── TeamTaskManager.API      REST API
│   ├── Controllers          Auth, Project, Task, Comment, Notification, User
│   ├── Services             business logic (incl. TokenService, PermissionService)
│   ├── Repositories         data access over EF Core
│   ├── Interfaces           service and repository contracts
│   ├── Entities, DTOs       domain model and request/response models
│   ├── Hubs                 SignalR notification hub (/hubs/notifications)
│   ├── Middlewares          global exception handling
│   └── Migrations           EF Core code-first migrations
├── TeamTaskManager.Web      Razor Pages client that calls the API
└── TeamTaskManager.Tests    xUnit tests
```

Controllers stay thin: requests go Controller → Service → Repository → `AppDbContext`, with every dependency registered through dependency injection.

## Tech stack

| Area | Used |
| --- | --- |
| Backend | ASP.NET Core Web API, C# |
| Data | Entity Framework Core, SQL Server (PostgreSQL supported for hosted deployments) |
| Auth | JWT bearer authentication, BCrypt |
| Real time | SignalR |
| Validation and mapping | FluentValidation, AutoMapper |
| API docs | OpenAPI + Scalar |
| Frontend | Razor Pages |
| Testing | xUnit, Moq, EF Core InMemory |

## Running locally

Requirements: .NET 10 SDK and SQL Server (Express or LocalDB).

1. Provide a JWT signing key. It is not stored in the repository, so set it with user secrets (or the environment variable `Jwt__Key`). Use a random string of at least 32 characters.
   ```bash
   cd TeamTaskManager.API
   dotnet user-secrets init
   dotnet user-secrets set "Jwt:Key" "<your-random-key>"
   ```
   The default connection string points to a local SQL Server Express instance. Override `ConnectionStrings:DefaultConnection` the same way if needed.
2. Start the API. Migrations are applied automatically on startup.
   ```bash
   cd TeamTaskManager.API
   dotnet run
   ```
   API reference (Scalar): `http://localhost:5077/scalar`
3. Start the web client in a second terminal. It calls the API at `ApiSettings:BaseUrl`.
   ```bash
   cd TeamTaskManager.Web
   dotnet run
   ```
4. Run the tests:
   ```bash
   dotnet test
   ```
