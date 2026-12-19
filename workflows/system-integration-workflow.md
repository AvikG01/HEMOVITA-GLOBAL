# 🔄 System Integration Workflow - End-to-End Scenarios

This document charts the complete end-to-end interactions between the **Donor/Admin User**, the **Blazor Client**, the **Web API Controllers**, the **EF Core Context**, the **Database**, and the **Email Service**.

---

## 1. User Registration & JWT Authentication Sequence

```mermaid
sequenceDiagram
    autonumber
    actor User as New Donor
    participant Client as Blazor Client (/register)
    participant AuthCtrl as AuthController
    participant BCrypt as BCrypt Hasher
    participant DB as SQLite / SQL Server DB
    participant Email as EmailService (SMTP)
    participant LocalStore as Browser LocalStorage

    User->>Client: Fills registration form & submits
    Client->>AuthCtrl: POST /api/auth/register (RegisterDto)
    AuthCtrl->>DB: Check if Email exists
    alt Email already in use
        DB-->>AuthCtrl: User found
        AuthCtrl-->>Client: 400 Bad Request ("Email is already in use")
        Client-->>User: Display error notification
    else Email unique
        AuthCtrl->>BCrypt: Hash password
        BCrypt-->>AuthCtrl: Secure hash string
        AuthCtrl->>DB: INSERT into Users (Username, Email, Hash, BloodType, Role)
        DB-->>AuthCtrl: Created User ID
        AuthCtrl->>Email: SendEmailAsync(Welcome email)
        AuthCtrl-->>Client: 200 OK ("User registered successfully")
        Client-->>User: Show success & redirect to /login
    end

    User->>Client: Enters credentials on /login
    Client->>AuthCtrl: POST /api/auth/login (LoginDto)
    AuthCtrl->>DB: Query User by Email
    DB-->>AuthCtrl: User record with PasswordHash
    AuthCtrl->>BCrypt: Verify(password, hash)
    alt Invalid Password
        AuthCtrl-->>Client: 401 Unauthorized ("Invalid email or password")
        Client-->>User: Show error message
    else Valid Password
        AuthCtrl->>AuthCtrl: Sign JWT Token with Claims (Name, Email, Role, BloodType)
        AuthCtrl-->>Client: 200 OK { token: "ey..." }
        Client->>LocalStore: SetItemAsync("authToken", token)
        Client->>Client: Notify AuthenticationStateProvider
        Client-->>User: Redirect to / (Home) with authenticated state
    end
```

---

## 2. Event Booking & Donor Registration Sequence

```mermaid
sequenceDiagram
    autonumber
    actor Donor as Authenticated Donor
    participant UI as Blazor Client (/events)
    participant RegCtrl as RegistrationsController
    participant DB as Database
    participant Email as EmailService

    Donor->>UI: Clicks "Register" on Blood Drive Event
    UI->>UI: Navigates to /register-event/{id}
    Donor->>UI: Confirms attendance details
    UI->>RegCtrl: POST /api/registrations (CreateRegistrationDto + Bearer Token)
    Note over RegCtrl: JwtBearer validates token & extracts UserId from Claims
    RegCtrl->>DB: Check if (EventId, UserId) already exists
    alt Already Registered
        DB-->>RegCtrl: Existing record found
        RegCtrl-->>UI: 400 Bad Request ("You have already registered for this event.")
        UI-->>Donor: Warning notification displayed
    else First-time Registration
        RegCtrl->>DB: INSERT into EventRegistrations (EventId, UserId, RegisteredAt)
        DB-->>RegCtrl: Registration ID generated
        RegCtrl->>Email: SendEmailAsync(Registration confirmation)
        RegCtrl-->>UI: 200 OK (Registration object)
        UI-->>Donor: Success feedback & redirects to /my-registrations
    end
```

---

## 3. Post-Event Reporting & Blood Variant Analytics Sequence

```mermaid
sequenceDiagram
    autonumber
    actor Admin as System Administrator
    participant UI as Blazor Client (/admin/event-reports)
    participant ReportCtrl as EventReportsController
    participant DB as Database
    participant Chart as BloodVariantsChart (Chart.js)

    Admin->>UI: Opens Admin Event Reports
    UI->>ReportCtrl: GET /api/eventreports (with Bearer Token)
    Note over ReportCtrl: Validates role == 'admin'
    ReportCtrl->>DB: SELECT * FROM EventReports JOIN Events
    DB-->>ReportCtrl: List of EventReports
    ReportCtrl-->>UI: 200 OK (JSON Reports Array)
    UI->>Chart: Passes aggregated blood units (A+, B+, AB+, O+, etc.)
    Chart-->>Admin: Renders graphical breakdown of blood units collected

    opt Admin creates new report
        Admin->>UI: Clicks "Create Report" for an event
        Admin->>UI: Enters turnout, expenses, and units by blood type
        UI->>ReportCtrl: POST /api/eventreports (EventReportCreateDto)
        ReportCtrl->>DB: INSERT into EventReports
        DB-->>ReportCtrl: New Report Record
        ReportCtrl-->>UI: 201 Created
        UI-->>Admin: Updates dashboard and refreshes analytics
    end
```
