# 🚀 Web-Api · Person Management API

### A modern, production-grade **ASP.NET Core 10** Web API with **JWT Authentication**, **Role-Based Authorization**, **API Versioning**, and **Observability**.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-Auth-000000?style=for-the-badge&logo=jsonwebtokens&logoColor=white)
![FluentValidation](https://img.shields.io/badge/FluentValidation-11.3-1B6EC2?style=for-the-badge&logo=checkmarx&logoColor=white)
![Scalar](https://img.shields.io/badge/Scalar-2.16-1A1A1A?style=for-the-badge&logo=scalar&logoColor=white)
![Serilog](https://img.shields.io/badge/Serilog-10.0-1B1B1B?style=for-the-badge&logo=serilog&logoColor=white)
![License](https://img.shields.io/badge/license-MIT-green?style=for-the-badge)

---

![C# CommSchool image](public/CommSchool.jpg)

> [!IMPORTANT]
> Built on **.NET 10** with JWT Bearer authentication, role-based authorization, API versioning, fixed-window rate limiting, output & response caching, Serilog structured logging, `TreatWarningsAsErrors`, and `latest-recommended` analysis level.

---

## 📋 Table of Contents

- [✨ Features](#-features)
- [🛠️ Tech Stack](#️-tech-stack)
- [🚀 Getting Started](#-getting-started)
- [🔐 Authentication & Authorization](#-authentication--authorization)
- [🗂️ API Endpoints](#️-api-endpoints)
- [🔎 Querying & Pagination](#-querying--pagination)
- [📦 Data Models](#-data-models)
- [📨 Response Envelope](#-response-envelope)
- [🚨 Error Handling](#-error-handling)
- [⚡ Performance & Resiliency](#-performance--resiliency)
- [📊 Observability](#-observability)
- [🏗️ Architecture](#️-architecture)
- [⚙️ Configuration](#️-configuration)
- [📁 Project Structure](#-project-structure)
- [💬 License](#-license)

---

## ✨ Features

| Category          | Feature                   | Description                                                                |
| ----------------- | ------------------------- | -------------------------------------------------------------------------- |
| **Security**      | JWT Authentication        | Secure Bearer token authentication with HMAC-SHA256 signing                |
| **Security**      | Role-Based Authorization  | Granular access control via `Admin` / `User` roles                         |
| **Security**      | PBKDF2 Password Hashing   | Salted SHA256 · 10,000 iterations · constant-time comparison               |
| **Core**          | Full CRUD                 | Create, read, update, and delete person resources                          |
| **Querying**      | Pagination & Filtering    | Server-side paging with salary range and city filters                      |
| **Versioning**    | API Versioning            | URL segment, query string, and header versioning (`v1`)                    |
| **Validation**    | FluentValidation          | DRY, declarative validation via shared base validator                      |
| **Errors**        | RFC 7807 Problem Details  | Standardized `application/problem+json` error responses                    |
| **Resilience**    | Global Exception Handling | Centralized middleware with environment-aware details                      |
| **Resilience**    | Rate Limiting             | Fixed-window limiter — 100 requests/minute per client                      |
| **Performance**   | Caching                   | Response caching (60s) + output caching middleware                         |
| **Performance**   | Compiled Queries          | `EF.CompileAsyncQuery` for hot-path single-entity lookups                  |
| **Observability** | Serilog                   | Structured logging with console & rolling file sinks                       |
| **Observability** | Health Checks             | Built-in `/health` endpoint with UI-ready JSON response                    |
| **Docs**          | OpenAPI + Scalar          | Modern, themeable interactive API documentation (`DeepSpace` theme)        |
| **Quality**       | Zero-Warning Policy       | `TreatWarningsAsErrors` + `latest-recommended` + `EnforceCodeStyleInBuild` |

---

## 🛠️ Tech Stack

| Technology                | Purpose                           | Version |
| ------------------------- | --------------------------------- | ------- |
| **ASP.NET Core**          | Web framework                     | 10.0    |
| **Entity Framework Core** | ORM & data access                 | 10.0    |
| **SQL Server**            | Relational database               | —       |
| **JWT Bearer**            | Authentication                    | 10.0    |
| **FluentValidation**      | Request validation                | 11.3    |
| **Asp.Versioning**        | API versioning                    | 8.1     |
| **Scalar**                | Interactive OpenAPI documentation | 2.16    |
| **Serilog**               | Structured logging                | 10.0    |
| **Health Checks**         | Liveness & readiness probes       | 9.0     |

---

## 🚀 Getting Started

### Prerequisites

- [.NET SDK 10.0](https://dotnet.microsoft.com/download/dotnet/10.0)
- [SQL Server](https://www.microsoft.com/sql-server/) (or LocalDB for development)
- [EF Core Tools](https://learn.microsoft.com/ef/core/cli/dotnet)

### Setup & Run

```bash
# 1. Restore dependencies
dotnet restore

# 2. Build the solution (zero warnings enforced)
dotnet build

# 3. Apply database migrations
dotnet ef database update

# 4. Run the API
dotnet run
```

### Default Endpoints

| URL                                | Purpose                                |
| ---------------------------------- | -------------------------------------- |
| `http://localhost:5191`            | Redirects to interactive docs          |
| `http://localhost:5191/scalar/`    | Interactive API documentation (Scalar) |
| `http://localhost:5191/health`     | Health check endpoint                  |
| `http://localhost:5191/api/v1/...` | Versioned API endpoints                |

---

## 🔐 Authentication & Authorization

### Overview

- **`POST /api/v1/person`** — requires the **`Admin`** role
- **`PUT /api/v1/person/{id}`** — requires the **`Admin`** role
- **`DELETE /api/v1/person/{id}`** — requires the **`Admin`** role
- **`GET /api/v1/person`** — any authenticated user
- **`GET /api/v1/person/{id}`** — any authenticated user
- **`POST /api/v1/auth/login`** — publicly accessible

### Default Seeded Users

| Username | Password    | Role    | Permissions                                |
| -------- | ----------- | ------- | ------------------------------------------ |
| `admin`  | `Admin@123` | `Admin` | Full access (Create, Read, Update, Delete) |
| `user`   | `User@123`  | `User`  | Read-only access (GET only)                |

### Authentication Flow

1. **Login** — `POST /api/v1/auth/login` with credentials
2. **Receive JWT** — the response contains the Bearer token and expiry time
3. **Use Token** — add `Authorization: Bearer {token}` header to all Person API requests

### Example Login Request

```http
POST /api/v1/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "Admin@123"
}
```

### Example Login Response

```json
{
  "success": true,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "username": "admin",
    "role": "Admin",
    "expiresAt": "2026-08-06T12:00:00Z"
  },
  "message": "Login successful"
}
```

### Password Security

Passwords are hashed using **PBKDF2** with **SHA256**, **random 16-byte salt**, and **10,000 iterations**. Verification uses **constant-time comparison** (`CryptographicOperations.FixedTimeEquals`) to prevent timing attacks — all via built-in .NET APIs, no external packages required (KISS/YAGNI).

---

## 🗂️ API Endpoints

| Method   | Route                 | Auth Required | Role Required | Description                     |
| -------- | --------------------- | :-----------: | :-----------: | ------------------------------- |
| `POST`   | `/api/v1/auth/login`  |      ❌       |       —       | Authenticate and get JWT token  |
| `GET`    | `/api/v1/person`      |      ✅       |      Any      | Get paged, filtered people list |
| `GET`    | `/api/v1/person/{id}` |      ✅       |      Any      | Get a single person by ID       |
| `POST`   | `/api/v1/person`      |      ✅       |    `Admin`    | Create a new person             |
| `PUT`    | `/api/v1/person/{id}` |      ✅       |    `Admin`    | Update an existing person       |
| `DELETE` | `/api/v1/person/{id}` |      ✅       |    `Admin`    | Delete a person (idempotent)    |

> [!NOTE]
> The API is versioned as `v1`. The version can be supplied via the **URL segment** (`/api/v1/...`), the **query string** (`?api-version=1.0`), or the **`X-API-Version` header**.

---

## 🔎 Querying & Pagination

### `GET /api/v1/person` — Query Parameters

| Parameter   | Type      | Default | Constraints | Description                          |
| ----------- | --------- | ------- | ----------- | ------------------------------------ |
| `minSalary` | `decimal` | —       | —           | Filter by minimum salary (inclusive) |
| `maxSalary` | `decimal` | —       | —           | Filter by maximum salary (inclusive) |
| `city`      | `string`  | —       | —           | Filter by exact city (trimmed)       |
| `page`      | `int`     | `1`     | ≥ 1         | Page number (0 or negative → 1)      |
| `pageSize`  | `int`     | `20`    | 1 – 200     | Items per page (clamped)             |

### Example Request

```http
GET /api/v1/person?minSalary=5000&maxSalary=9000&city=Tbilisi&page=1&pageSize=10
Authorization: Bearer {token}
```

### Example Response

```json
{
  "success": true,
  "data": {
    "page": 1,
    "pageSize": 10,
    "totalCount": 42,
    "totalPages": 5,
    "data": [
      {
        "id": 1,
        "createDate": "2026-08-04T10:00:00Z",
        "firstname": "Nino",
        "lastname": "Tsereteli",
        "jobPosition": "Software Engineer",
        "salary": 8500,
        "workExperience": 5.5,
        "address": {
          "country": "Georgia",
          "city": "Tbilisi",
          "homeNumber": "12A"
        }
      }
    ]
  },
  "message": null
}
```

---

## 📦 Data Models

### Person — Create DTO

| Field            | Type            | Validation                       |
| ---------------- | --------------- | -------------------------------- |
| `CreateDate`     | `DateTime`      | Required, not greater than today |
| `Firstname`      | `string`        | Required, max 50 characters      |
| `Lastname`       | `string`        | Required, max 50 characters      |
| `JobPosition`    | `string`        | Required, max 50 characters      |
| `Salary`         | `decimal`       | Between 0 and 10,000             |
| `WorkExperience` | `double`        | Required, ≥ 0                    |
| `Address`        | `PersonAddress` | Required, all fields non-empty   |

> [!NOTE]
> In the database, `Salary` is stored with precision `(18, 2)`. Each person also carries a `UserId` to track the creating user.

### PersonAddress

| Field        | Type     | Validation       |
| ------------ | -------- | ---------------- |
| `Country`    | `string` | Required, max 50 |
| `City`       | `string` | Required, max 50 |
| `HomeNumber` | `string` | Required, max 50 |

### Example Create Request

```http
POST /api/v1/person
Authorization: Bearer {token}
Content-Type: application/json

{
  "createDate": "2026-08-04T10:00:00Z",
  "firstname": "Nino",
  "lastname": "Tsereteli",
  "jobPosition": "Software Engineer",
  "salary": 8500,
  "workExperience": 5.5,
  "address": {
    "country": "Georgia",
    "city": "Tbilisi",
    "homeNumber": "12A"
  }
}
```

### Example Create Response (`201 Created`)

```json
{
  "success": true,
  "data": {
    "id": 1,
    "createDate": "2026-08-04T10:00:00Z",
    "firstname": "Nino",
    "lastname": "Tsereteli",
    "jobPosition": "Software Engineer",
    "salary": 8500,
    "workExperience": 5.5,
    "address": {
      "country": "Georgia",
      "city": "Tbilisi",
      "homeNumber": "12A"
    }
  },
  "message": "Person created successfully"
}
```

---

## 📨 Response Envelope

All endpoints return a consistent envelope — `ApiResponse<T>`:

| Field     | Type               | Description                                        |
| --------- | ------------------ | -------------------------------------------------- |
| `success` | `boolean`          | Indicates whether the operation succeeded          |
| `data`    | `T \| null`        | Payload (omitted when `null`)                      |
| `message` | `string \| null`   | Human-readable message (omitted when `null`)       |
| `errors`  | `string[] \| null` | Validation / business errors (omitted when `null`) |

---

## 🚨 Error Handling

Errors are returned using **RFC 7807 Problem Details** (`application/problem+json`):

| Status | Scenario                                                 | Title                 |
| ------ | -------------------------------------------------------- | --------------------- |
| `400`  | Invalid argument (`ArgumentException`)                   | Bad Request           |
| `401`  | Unauthorized access (`UnauthorizedAccessException`)      | Unauthorized          |
| `404`  | Resource not found                                       | Not Found             |
| `429`  | Rate limit exceeded                                      | Too Many Requests     |
| `499`  | Client closed the request (`OperationCanceledException`) | Client Closed Request |
| `500`  | Unhandled exception                                      | Internal Server Error |

In **Development**, the `detail` field includes the full exception stack trace; in other environments, a generic safe message is returned.

Example error response:

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Bad Request",
  "status": 400,
  "detail": "An internal server error occurred.",
  "instance": "/api/v1/person"
}
```

---

## ⚡ Performance & Resiliency

| Concern              | Implementation                                                                 |
| -------------------- | ------------------------------------------------------------------------------ |
| **Caching**          | `GET /person` is response-cached for 60s, varied by all query keys             |
| **Rate Limit**       | Fixed-window: **100 requests / minute**, queue up to 10, oldest-first ordering |
| **Decompression**    | `UseRequestDecompression()` for compressed request bodies                      |
| **Compiled Queries** | `EF.CompileAsyncQuery` used for single-entity lookups                          |
| **No-Tracking**      | Read-only queries use `AsNoTracking()` for reduced overhead                    |
| **CORS**             | Default policy — open to any origin/method/header (configure as needed)        |

---

## 📊 Observability

### Structured Logging (Serilog)

- Enriched with **machine name**, **environment**, **process ID**, and **thread ID**
- `FromLogContext` for contextual correlation
- Sinks: **Console** (development) + **rolling file** (`logs/webapi-.log`)
- Request logging via `UseSerilogRequestLogging()`

### Health Checks

- **`GET /health`** — returns health-check UI-compatible JSON
- Bootstrap logging captures fatal startup failures cleanly

---

## 🏗️ Architecture

| Principle | Implementation                                                                 |
| --------- | ------------------------------------------------------------------------------ |
| **DRY**   | Shared `PersonDtoValidatorBase<T>` eliminates duplicate validation rules       |
| **KISS**  | PBKDF2 password hashing with built-in .NET APIs (no extra packages)            |
| **YAGNI** | Only essential features — no over-engineering                                  |
| **SOLID** | `IPersonService` & `IAuthService` interfaces enable dependency inversion       |
| **SOLID** | Single responsibility — separate controllers, services, validators, middleware |

### Request Pipeline

```text
Client
  │
  ▼
Serilog Request Logging ──► Exception Handling Middleware ──► Status Code Pages
  │
  ▼
HTTPS Redirection ──► CORS ──► Response Caching ──► Output Caching
  │
  ▼
Request Decompression ──► Rate Limiter ──► Authentication ──► Authorization
  │
  ▼
Controllers (Versioned Routes)
```

---

## ⚙️ Configuration

### `appsettings.json`

| Section             | Key                 | Default Value                          | Description                  |
| ------------------- | ------------------- | -------------------------------------- | ---------------------------- |
| `ConnectionStrings` | `DefaultConnection` | `Server=(localdb)\mssqllocaldb;...`    | SQL Server connection string |
| `Jwt`               | `Issuer`            | `WebApi`                               | JWT issuer                   |
| `Jwt`               | `Audience`          | `WebApiUsers`                          | JWT audience                 |
| `Jwt`               | `SigningKey`        | _(secret)_                             | HMAC-SHA256 signing key      |
| `Jwt`               | `ExpiryMinutes`     | `60`                                   | Token lifetime in minutes    |
| `Cors`              | `AllowedOrigins`    | `http://localhost:3000`, `https://...` | Allowed CORS origins         |
| `Logging`           | `LogLevel`          | `Information` / `Warning`              | Default log levels           |

> [!WARNING]
> The JWT signing key is stored in `appsettings.json` for development only. **Never commit production secrets** — use environment variables, user secrets, or a secret manager.

---

## 📁 Project Structure

```text
Web-Api/
├── Controllers/
│   ├── AuthController.cs          # Login endpoint
│   └── PersonController.cs        # Person CRUD endpoints
├── Data/
│   └── AppDbContext.cs            # EF Core DbContext + user seeding
├── DTOs/
│   ├── AuthDtos.cs                # Login & AuthResponse DTOs
│   ├── IPersonDto.cs              # Shared person DTO contract
│   ├── PagedResult.cs             # Generic pagination envelope
│   ├── PersonCreateDto.cs         # Create request DTO
│   ├── PersonDto.cs               # Response DTO
│   ├── PersonFilter.cs            # Query/filter parameters
│   └── PersonUpdateDto.cs         # Update request DTO
├── Extensions/
│   └── PersonExtensions.cs        # Entity ⇄ DTO mapping
├── Mappings/
│   └── ...                        # Additional mapping helpers
├── Middleware/
│   └── ExceptionHandlingMiddleware.cs   # Global exception handling
├── Migrations/
│   └── ...                        # EF Core migrations
├── Models/
│   ├── Person.cs                  # Person entity + owned PersonAddress
│   └── User.cs                    # User entity + roles
├── Options/
│   └── JwtOptions.cs              # Strongly-typed JWT options
├── Responses/
│   └── ApiResponse.cs             # Unified response envelope
├── Services/
│   ├── AuthService.cs             # JWT generation + PBKDF2 hashing
│   ├── PersonEfService.cs         # EF Core person repository/service
│   └── Interfaces/
│       ├── IAuthService.cs
│       └── IPersonService.cs
├── Validators/
│   ├── LoginDtoValidator.cs
│   ├── PersonDtoValidatorBase.cs  # Shared DRY validation rules
│   └── ...
├── Program.cs                     # Composition root & pipeline
├── appsettings.json               # Configuration
└── Web-Api.csproj                 # Project file
```

---

## 💬 License

Distributed under the **MIT License**.

---

### 🌟 Built with passion using .NET 10

**Web-Api** · Person Management API with JWT Auth · © 2026
