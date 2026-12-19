# 🗄️ Database Workflow - EF Core 9 & Relational Schema

The data tier is managed via **Entity Framework Core 9 (EF Core)**. It features a dual-engine architecture capable of running on **SQLite** for rapid local zero-dependency testing, and **Microsoft SQL Server** for production.

---

## 1. Entity-Relationship (ER) Diagram

```mermaid
erDiagram
    USERS ||--o{ EVENT_REGISTRATIONS : "places"
    EVENTS ||--o{ EVENT_REGISTRATIONS : "has"
    EVENTS ||--o| EVENT_REPORTS : "generates"

    USERS {
        int Id PK "Auto-increment"
        string Username "VARCHAR(50), Required"
        string Email "VARCHAR(256), Required, Unique"
        string PasswordHash "VARCHAR(256), BCrypt Hash"
        string BloodType "VARCHAR(3), Required (A+, O-, etc.)"
        datetime DateOfBirth "DATETIME, Required"
        string Gender "VARCHAR(10), Required"
        string PhoneNumber "VARCHAR(20), Required"
        string Address "VARCHAR(200), Optional"
        string Role "VARCHAR(20), Default: 'user'"
    }

    EVENTS {
        int Id PK "Auto-increment"
        string Title "VARCHAR(100), Required"
        string Description "VARCHAR(500), Required"
        datetime EventDate "DATETIME, Required"
        string Location "VARCHAR(200), Required"
        datetime CreatedAt "DATETIME, Default: UTC"
        datetime UpdatedAt "DATETIME, Default: UTC"
    }

    EVENT_REGISTRATIONS {
        int Id PK "Auto-increment"
        int EventId FK "References EVENTS(Id)"
        int UserId FK "References USERS(Id)"
        datetime RegisteredAt "DATETIME, Default: UTC"
    }

    EVENT_REPORTS {
        int Id PK "Auto-increment"
        int EventId FK "References EVENTS(Id), Unique"
        int ParticipatedPeopleCount "INT, >= 0"
        decimal Cost "DECIMAL(18,2), >= 0"
        int APositive "INT, >= 0"
        int BPositive "INT, >= 0"
        int ABPositive "INT, >= 0"
        int OPositive "INT, >= 0"
        int ANegative "INT, >= 0"
        int BNegative "INT, >= 0"
        int ABNegative "INT, >= 0"
        int ONegative "INT, >= 0"
    }
```

---

## 2. Integrity Constraints & Business Rules

1. **Duplicate Registration Prevention:**
   ```csharp
   modelBuilder.Entity<EventRegistration>()
       .HasIndex(er => new { er.EventId, er.UserId })
       .IsUnique();
   ```
   *Rule:* A user can only register once per event. Attempting to register again triggers a unique key conflict caught by the controller.

2. **Single Report per Event:**
   ```csharp
   modelBuilder.Entity<EventReport>()
       .HasIndex(er => er.EventId)
       .IsUnique();
   ```
   *Rule:* An event can have at most one comprehensive analytical outcome report.

3. **Financial Precision:**
   ```csharp
   modelBuilder.Entity<EventReport>()
       .Property(r => r.Cost)
       .HasColumnType("decimal(18,2)");
   ```
   *Rule:* All financial costs are stored with fixed 2-decimal precision.

---

## 3. Dual-Engine Configuration

The application dynamically detects the database engine from `appsettings.json`:

```mermaid
flowchart TD
    Config["Read ConnectionStrings:DefaultConnection"] --> Check{"Contains '.db' or 'Data Source='?"}
    Check -->|Yes| SQLiteConfig["options.UseSqlite(connectionString)"]
    Check -->|No| SQLServerConfig["options.UseSqlServer(connectionString)"]
    SQLiteConfig --> InitSQLite["context.Database.EnsureCreated()"]
    SQLServerConfig --> InitSQLServer["context.Database.Migrate()"]
    InitSQLite --> Seed["DbInitializer.Initialize(context)"]
    InitSQLServer --> Seed
```

### Engine Comparison:

| Feature | SQLite (Default Local) | SQL Server (Production) |
| :--- | :--- | :--- |
| **Connection String** | `Data Source=BloodDonationApp.db` | `Server=YOUR_SERVER;Database=BloodDonationDB;...` |
| **Dependencies** | Self-contained, single file | Requires SQL Server service / Azure SQL |
| **Setup Cost** | Zero configuration | Service installation & authentication |
| **Concurrency** | Optimized for development & single-tenant | High-throughput multi-user concurrent transactions |

---

## 4. Seeding & Initialization Flow (`DbInitializer.cs`)

On startup, `DbInitializer` verifies table contents:

```mermaid
flowchart TD
    Start(["API Startup"]) --> CheckUsers{"Are any Users in the DB?"}
    CheckUsers -->|No| SeedUsers["Seed Admin (admin@blooddonation.com) & Donor (john@example.com)"]
    CheckUsers -->|Yes| CheckEvents
    SeedUsers --> CheckEvents{"Are any Events in the DB?"}
    CheckEvents -->|No| SeedEvents["Seed Upcoming Community Drives & Past Emergency Drive"]
    CheckEvents -->|Yes| Finish
    SeedEvents --> SeedReports["Seed Sample Event Report (Participants, Units Collected, Cost)"]
    SeedReports --> Finish(["Database Ready"])
```
