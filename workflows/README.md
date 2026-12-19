# 🩸 Blood Donation Event Management - System Workflows

This directory provides the complete technical architecture, data flows, operational workflows, and automation scripts for the **Blood Donation Event Management System**.

---

## 📑 Workflow Index

| Document | Focus Area | Description |
| :--- | :--- | :--- |
| **[Frontend Workflow](./frontend-workflow.md)** | Blazor WebAssembly Client | Component hierarchy, authentication state provider, HTTP message handler, routing, and donor/admin UI workflows. |
| **[Backend Workflow](./backend-workflow.md)** | ASP.NET Core 9 Web API | Request-response lifecycle, JWT authentication & authorization middleware, controller actions, and service architecture. |
| **[Database Workflow](./database-workflow.md)** | EF Core 9 & Relational Schema | Entity-relationship (ER) diagrams, constraints, schema definitions, SQLite / SQL Server configuration, and migrations. |
| **[System Integration Workflow](./system-integration-workflow.md)** | End-to-End Integration | Sequence diagrams for User Signup, JWT Authentication, Event Registration, and Admin Analytics/Reporting. |
| **[CI/CD Workflow](./ci-cd-pipeline.yml)** | Automation & DevOps | GitHub Actions workflow for building, linting, packaging, and verifying the application. |

---

## 🚀 Automation Scripts

Pre-configured PowerShell scripts are included for operations:

- **`run-app.ps1`**: Starts both the backend API (`http://localhost:5234`) and Blazor WebAssembly frontend (`http://localhost:5063`) in separate background jobs.
- **`stop-app.ps1`**: Gracefully terminates running background server instances.
- **`build-test.ps1`**: Cleans, restores NuGet packages, and compiles the entire solution.

---

## 🏛️ High-Level System Architecture

```mermaid
flowchart TB
    subgraph ClientLayer ["Frontend Client (Blazor WebAssembly .NET 9)"]
        UI["Bootstrap 5 + Blazorise UI Pages"]
        State["ApiAuthenticationStateProvider & LocalStorage"]
        AuthHandler["AuthorizationMessageHandler (Bearer Token Injection)"]
        Http["HttpClient Factory"]
        UI --> State
        State --> AuthHandler
        AuthHandler --> Http
    end

    subgraph ApiLayer ["Backend Web API (ASP.NET Core 9)"]
        MW["Middleware (CORS, JWT Bearer Auth, Routing)"]
        subgraph Controllers
            AuthCtrl["AuthController"]
            EventCtrl["EventsController"]
            RegCtrl["RegistrationsController"]
            ReportCtrl["EventReportsController"]
            AdminCtrl["AdminController"]
            ProfileCtrl["ProfileController"]
        end
        EmailSvc["EmailService (SMTP / Mailtrap)"]
        MW --> Controllers
        AuthCtrl --> EmailSvc
        EventCtrl --> EmailSvc
        RegCtrl --> EmailSvc
    end

    subgraph DataLayer ["Data Access & Storage (EF Core 9)"]
        Context["ApplicationDbContext"]
        Seed["DbInitializer"]
        DB[("Database Engine<br/>SQLite / SQL Server")]
        Controllers --> Context
        Seed --> Context
        Context --> DB
    end

    Http -->|"HTTP / REST / JSON<br/>(Ports 5063 -> 5234)"| MW
```

---

## 📌 Ports and Endpoints

- **Frontend Client:** `http://localhost:5063`
- **Backend API (Swagger UI):** `http://localhost:5234`
- **Backend API Base:** `http://localhost:5234/api/`
