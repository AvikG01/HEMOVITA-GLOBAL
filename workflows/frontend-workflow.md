# 🖥️ Frontend Workflow - Blazor WebAssembly Client

The frontend client is built with **Blazor WebAssembly 9**, **Blazorise (Bootstrap 5)**, and **Blazored.LocalStorage**. It runs directly in the browser via WebAssembly (Wasm) and communicates with the backend via RESTful HTTP APIs.

---

## 1. Startup & Initialization Pipeline

When the user navigates to the application (`http://localhost:5063`), the browser downloads `index.html`, Wasm runtime assemblies, and executes `Program.cs`.

```mermaid
flowchart TD
    Start(["Browser loads index.html"]) --> Boot["Bootstraps WebAssembly Runtime"]
    Boot --> BuildHost["WebAssemblyHostBuilder builds DI Container"]
    BuildHost --> AddStorage["Register BlazoredLocalStorage"]
    AddStorage --> AddAuth["Register ApiAuthenticationStateProvider & Core Auth"]
    AddAuth --> AddHttp["Configure DelegatingHandler & Named HttpClient"]
    AddHttp --> InitAuth{"Check 'authToken' in LocalStorage?"}
    InitAuth -->|Token Found| Notify["Notify AuthenticationStateProvider & Set Default Bearer Header"]
    InitAuth -->|No Token| Anon["Maintain Anonymous Guest State"]
    Notify --> RenderApp["Render App.razor Root Component"]
    Anon --> RenderApp
```

### Key Services Registered:
- `AuthenticationStateProvider` -> `ApiAuthenticationStateProvider`
- `AuthorizationMessageHandler`: Automatically intercepts outbound requests to the backend and attaches the JWT Bearer token: `Authorization: Bearer <token>`.
- Client Services:
  - `AuthService`: Login, Register, Logout.
  - `EventService`: Fetch all events, event details, create/update/delete events.
  - `RegistrationService`: Register for events, cancel registration, get personal registrations.
  - `EventReportService`: Generate, update, view blood collection statistics and costs.
  - `AdminService`: Manage users, update roles, view donor profiles.

---

## 2. Component Hierarchy & Layout Tree

```mermaid
graph TD
    App["App.razor (CascadingAuthenticationState)"] --> Router["Router (Assembly = typeof(Program).Assembly)"]
    Router --> Found["Found: RouteView (DefaultLayout = typeof(MainLayout))"]
    Router --> NotFound["NotFound: LayoutView (MainLayout) -> 'Page not found'"]
    Found --> MainLayout["MainLayout.razor"]
    MainLayout --> Nav["NavMenu.razor (Top & Sidebar Navigation)"]
    MainLayout --> Body["@Body (Page Component Rendered Here)"]

    subgraph PublicPages ["Public Pages"]
        Home["Home.razor (/)"]
        Events["Events.razor (/events)"]
        EventDetails["EventDetails.razor (/events/{id})"]
        Login["Login.razor (/login)"]
        Register["Register.razor (/register)"]
    end

    subgraph DonorPages ["Authorized Donor Pages (role: user / admin)"]
        RegisterEvent["RegisterEvent.razor (/register-event/{id})"]
        MyRegistrations["MyRegistrations.razor (/my-registrations)"]
        Profile["Profile.razor (/profile)"]
    end

    subgraph AdminPages ["Admin Only Pages (AuthorizeView Roles='admin')"]
        ManageEvents["ManageEvents.razor (/admin/events)"]
        AddEvent["AddEvent.razor (/admin/events/add)"]
        EditEvent["EditEvent.razor (/admin/events/edit/{id})"]
        AdminRegistrations["AdminRegistrations.razor (/admin/registrations)"]
        AdminReports["AdminEventReports.razor (/admin/event-reports)"]
        AdminReportCreate["AdminEventReportCreate.razor (/admin/event-reports/create/{eventId})"]
        AdminReportEdit["AdminEventReportEdit.razor (/admin/event-reports/edit/{reportId})"]
        AdminReportDetail["AdminEventReportDetail.razor (/admin/event-reports/details/{reportId})"]
        AdminUsers["AdminUsers.razor (/admin/users)"]
        AdminUserEdit["AdminUserEdit.razor (/admin/users/edit/{userId})"]
        AdminUserDetails["AdminUserDetails.razor (/admin/users/{userId})"]
    end

    Body --> PublicPages
    Body --> DonorPages
    Body --> AdminPages
```

---

## 3. User Journey & Navigation Workflows

### A. Donor Workflow (Public & Authenticated)

```mermaid
flowchart TD
    A["User lands on Home.razor"] --> B{"Has Account?"}
    B -->|No| C["Register.razor (Username, Email, Blood Type, DOB, Phone, Password)"]
    B -->|Yes| D["Login.razor"]
    C -->|Success| D
    D -->|JWT Stored in LocalStorage| E["Navigates to Events.razor"]
    E --> F["Selects Upcoming Donation Event"]
    F --> G["EventDetails.razor"]
    G --> H["Clicks 'Register for Event'"]
    H --> I["RegisterEvent.razor (Confirm details & blood group)"]
    I --> J["RegistrationService.RegisterForEventAsync()"]
    J --> K["Success -> MyRegistrations.razor"]
    K --> L["Can view registration date or cancel registration"]
```

### B. Admin Workflow

```mermaid
flowchart TD
    LoginAdmin["Admin logs in with Admin Credentials"] --> AuthCheck{"Role == 'admin'?"}
    AuthCheck -->|Yes| AdminNav["Admin navigation unlocked in NavMenu"]
    AdminNav --> M1["Manage Events (/admin/events)"]
    AdminNav --> M2["Manage Registrations (/admin/registrations)"]
    AdminNav --> M3["Event Reports & Charts (/admin/event-reports)"]
    AdminNav --> M4["User Directory (/admin/users)"]

    M1 --> M1_Action["Create New Events, Edit Locations & Dates, Delete Event"]
    M2 --> M2_Action["View all attendees per event, filter by blood group"]
    M3 --> M3_Action["Input blood units collected (A+, B+, O+, AB+, etc.), record costs, render BloodVariantsChart"]
    M4 --> M4_Action["View donor database, upgrade roles, update profile details"]
```

---

## 4. State Management & Authentication Interception

```mermaid
sequenceDiagram
    autonumber
    actor User as Donor / Admin
    participant View as Blazor Razor Page
    participant Svc as Client Service (e.g. EventService)
    participant AuthHandler as AuthorizationMessageHandler
    participant LS as Blazored.LocalStorage
    participant API as BloodDonationAPI

    User->>View: Interacts with UI (e.g. Click 'Register')
    View->>Svc: Calls RegisterForEventAsync(dto)
    Svc->>AuthHandler: Sends HttpRequestMessage
    AuthHandler->>LS: GetItemAsync<string>("authToken")
    LS-->>AuthHandler: Returns JWT Bearer string
    AuthHandler->>AuthHandler: Injects Header: Authorization = "Bearer " + token
    AuthHandler->>API: Forwards HTTP POST /api/registrations with Bearer token
    API-->>AuthHandler: Returns HTTP 200 OK + payload
    AuthHandler-->>Svc: Deserializes JSON response
    Svc-->>View: Updates component state
    View-->>User: Re-renders UI with success feedback
```
