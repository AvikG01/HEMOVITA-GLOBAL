# ⚙️ Backend Workflow - ASP.NET Core 9 Web API

The backend is built with **ASP.NET Core 9 Web API**, **Entity Framework Core 9**, **Microsoft.AspNetCore.Authentication.JwtBearer**, and **BCrypt.Net-Next**. It provides secure RESTful APIs to the Blazor frontend client.

---

## 1. Request Processing Pipeline & Middleware Lifecycle

When an HTTP request reaches `http://localhost:5234`, it traverses ASP.NET Core's pipeline in sequence:

```mermaid
flowchart TD
    Req(["Inbound HTTP Request"]) --> Swagger["Swagger UI Middleware (if Development)"]
    Swagger --> StaticFiles["Static Files Middleware"]
    StaticFiles --> Cors["CORS Middleware ('AllowBlazorClient' - Origin/Headers/Methods)"]
    Cors --> AuthN["Authentication Middleware (JwtBearer token parsing & validation)"]
    AuthN --> AuthZ["Authorization Middleware ([Authorize], Roles = 'admin' / 'user')"]
    AuthZ --> Route["Endpoint Routing & Model Binding / DTO Validation"]
    Route --> Action["Controller Action Execution"]
    Action --> EF["EF Core Data Access / Database Transaction"]
    EF --> ResponseFormatter["Response Formatter (JSON serialization)"]
    ResponseFormatter --> Res(["Outbound HTTP Response (Status 200/400/401/403/500)"])
```

---

## 2. Authentication & Authorization Security Flow

The API uses **JWT (JSON Web Token)** Bearer tokens for stateless authentication:

```mermaid
flowchart TD
    subgraph TokenIssuance ["Token Generation (AuthController.Login)"]
        Credentials["User submits Email & Password"] --> FindUser["Query User from Database"]
        FindUser --> VerifyHash{"BCrypt.Verify(password, user.PasswordHash)?"}
        VerifyHash -->|No| Reject["Return 401 Unauthorized"]
        VerifyHash -->|Yes| BuildClaims["Build Claims: NameId, Email, Name, BloodType, Role"]
        BuildClaims --> SignJwt["Sign JWT with SymmetricSecurityKey (HmacSha256)"]
        SignJwt --> ReturnToken["Return { token: 'ey...' }"]
    end

    subgraph TokenVerification ["Token Validation (JwtBearer Middleware)"]
        Incoming["Incoming Request with Header 'Authorization: Bearer <token>'"]
        Incoming --> ValidateIssuer["Validate Issuer & Audience"]
        ValidateIssuer --> ValidateKey["Validate HMAC-SHA256 Signature"]
        ValidateKey --> ValidateExpiry["Validate Expiry (ClockSkew = Zero)"]
        ValidateExpiry --> SetClaims["Create ClaimsPrincipal (User.Identity)"]
        SetClaims --> CheckRole{"Action requires [Authorize(Roles = 'admin')]?"}
        CheckRole -->|Matches| Allow["Proceed to Action"]
        CheckRole -->|Missing/Mismatch| Deny["Return 403 Forbidden"]
    end
```

---

## 3. Controller Architecture & REST Endpoint Matrix

### 🔐 1. AuthController (`/api/auth`)
| Method | Endpoint | Auth | Purpose |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/register` | Anonymous | Register a new donor or admin (if valid `AdminCode` is supplied). Hashes password with BCrypt and sends welcome email. |
| `POST` | `/api/auth/login` | Anonymous | Authenticates credentials and returns signed JWT Bearer token with user claims. |

### 📅 2. EventsController (`/api/events`)
| Method | Endpoint | Auth | Purpose |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/events` | Anonymous | Retrieve all blood donation events ordered by date. |
| `GET` | `/api/events/{id}` | Anonymous | Retrieve a specific donation event by ID. |
| `POST` | `/api/events` | Admin | Create a new blood donation event. Broadcasts email notification to all registered donors. |
| `PUT` | `/api/events/{id}` | Admin | Update existing event title, description, location, and date. |
| `DELETE`| `/api/events/{id}` | Admin | Delete an event and cascading event registrations. |

### 📝 3. RegistrationsController (`/api/registrations`)
| Method | Endpoint | Auth | Purpose |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/registrations` | User / Admin | Register current authenticated user for an event. Validates against duplicate registration via unique index constraint. Sends confirmation email. |
| `GET` | `/api/registrations/my-registrations` | User / Admin | Get all event registrations for the logged-in user. |
| `DELETE`| `/api/registrations/{id}` | User / Admin | Cancel a donor registration. |
| `GET` | `/api/registrations/event/{eventId}` | Admin | Get all donor registrations for a specified event. |

### 📊 4. EventReportsController (`/api/eventreports`)
| Method | Endpoint | Auth | Purpose |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/eventreports` | Admin | Get all event reports including aggregated blood counts and costs. |
| `GET` | `/api/eventreports/{id}` | Admin | Get specific report details by report ID. |
| `GET` | `/api/eventreports/event/{eventId}` | Admin | Get report for a specific event. |
| `POST` | `/api/eventreports` | Admin | Create post-event report (units collected by blood type: A+, B+, AB+, O+, A-, B-, AB-, O-, participants, costs). |
| `PUT` | `/api/eventreports/{id}` | Admin | Update report metrics. |
| `DELETE`| `/api/eventreports/{id}` | Admin | Delete a report. |

### 👤 5. AdminController (`/api/admin`)
| Method | Endpoint | Auth | Purpose |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/admin/users` | Admin | List all registered users in the system. |
| `GET` | `/api/admin/users/{id}` | Admin | Get user profile details by ID. |
| `PUT` | `/api/admin/users/{id}` | Admin | Update user details or change user role (`user` <-> `admin`). |
| `DELETE`| `/api/admin/users/{id}` | Admin | Remove a user and associated registrations. |

### 🪪 6. ProfileController (`/api/profile`)
| Method | Endpoint | Auth | Purpose |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/profile` | User / Admin | Fetch current user's profile details using token claims. |
| `PUT` | `/api/profile` | User / Admin | Update username, phone, blood type, address, or email. |
| `DELETE`| `/api/profile` | User / Admin | Delete current account (requires password verification). |

---

## 4. Background Services & Notification Architecture

```mermaid
sequenceDiagram
    autonumber
    participant Controller as EventsController / AuthController
    participant Svc as EmailService (IEmailService)
    participant SMTP as SMTP Host (Mailtrap / Production Mailer)

    Controller->>Svc: SendEmailAsync(recipient, subject, htmlBody)
    Note over Svc: Constructs MailMessage & SmtpClient
    alt SMTP Server Online & Valid
        Svc->>SMTP: Connects, authenticates & delivers message
        SMTP-->>Svc: 250 OK: Message Accepted
        Svc-->>Controller: Task completed successfully
    else SMTP Server Offline or Invalid Credentials
        Svc->xSMTP: Connection fails or throws SmtpException
        Note over Svc: Catches exception gracefully & logs notice to console
        Svc-->>Controller: Returns non-blocking fallback (prevents 500 error)
    end
```
