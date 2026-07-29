<div align="center">

# 🚀 Web-Api · Person Management API

### A modern, production-grade ASP.NET Core 10 Web API built with clean architecture and developer-first experience.

</div>

<table width="100%">
<tr>
<td align="center" width="16.66%"><a href="https://dotnet.microsoft.com/"><img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white"></a></td>
<td align="center" width="16.66%"><a href="https://learn.microsoft.com/ef/"><img src="https://img.shields.io/badge/EF%20Core-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white"></a></td>
<td align="center" width="16.66%"><a href="https://learn.microsoft.com/sql/"><img src="https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white"></a></td>
<td align="center" width="16.66%"><a href="https://fluentvalidation.net/"><img src="https://img.shields.io/badge/FluentValidation-11.3-1B6EC2?style=for-the-badge&logo=fluentvalidation&logoColor=white"></a></td>
<td align="center" width="16.66%"><a href="https://scalar.com/"><img src="https://img.shields.io/badge/Scalar-2.16-1A1A1A?style=for-the-badge&logo=scalar&logoColor=white"></a></td>
<td align="center" width="16.66%"><a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-green?style=for-the-badge"></a></td>
</tr>
</table>

---

![C# CommSchool image](public/CommSchool.jpg)

> [!IMPORTANT]
> Built on the **latest .NET 10** runtime with `TreatWarningsAsErrors`, `latest-recommended` analysis level, and enforced code style — this project represents **enterprise-grade engineering standards** from day one.

---

## 📑 Table of Contents

| Section                                     | Description                         |
| ------------------------------------------- | ----------------------------------- |
| [✨ Features](#-features)                   | Core capabilities and highlights    |
| [🧱 Tech Stack](#-tech-stack)               | Technologies and frameworks used    |
| [📁 Project Structure](#-project-structure) | Repository layout and organization  |
| [🚀 Getting Started](#-getting-started)     | Setup, build, and run instructions  |
| [📖 API Documentation](#-api-documentation) | Interactive docs via Scalar         |
| [🗂️ API Endpoints](#️-api-endpoints)         | Full REST API reference             |
| [📦 Data Models](#-data-models)             | Domain models and DTOs              |
| [⚙️ Configuration](#️-configuration)         | App settings and provider switching |
| [🛡️ Error Handling](#️-error-handling)       | RFC 7807 problem details            |
| [🧪 Development](#-development)             | Dev commands and workflows          |
| [🏗️ Architecture](#️-architecture-notes)     | Design principles and patterns      |
| [📄 License](#-license)                     | Legal information                   |

---

## ✨ Features

> [!TIP]
> Every feature is designed with **performance**, **maintainability**, and **developer experience** in mind.

| Category        | Feature                   | Description                                               |
| --------------- | ------------------------- | --------------------------------------------------------- |
| **Core**        | Full CRUD                 | Create, read, update, and delete person resources         |
| **Querying**    | Pagination & Filtering    | Server-side paging with salary range and city filters     |
| **Versioning**  | API Versioning            | URL segment, query string, or header-based versioning     |
| **Validation**  | FluentValidation          | Declarative, robust input validation with detailed errors |
| **Errors**      | RFC 7807 Problem Details  | Standardized error responses for HTTP APIs                |
| **Resilience**  | Global Exception Handling | Centralized middleware with environment-aware details     |
| **Docs**        | OpenAPI + Scalar          | Modern, themeable interactive API documentation           |
| **Monitoring**  | Health Checks             | Built-in `/health` endpoint for orchestration platforms   |
| **Performance** | Response Caching          | Built-in HTTP response caching support                    |
| **Security**    | CORS                      | Configurable cross-origin resource sharing policy         |
| **Flexibility** | EF Core Persistence       | SQL Server (LocalDB) storage via Entity Framework Core    |
| **Reliability** | Cancellation Tokens       | Cooperative cancellation propagated through the stack     |
| **Safety**      | Idempotent Delete         | Safe repeated deletes return consistent results           |
| **Quality**     | Zero-Warning Policy       | `TreatWarningsAsErrors` + `latest-recommended` analysis   |

---

## 🧱 Tech Stack

| Area               | Technology                               | Version   |
| :----------------- | :--------------------------------------- | :-------- |
| **Framework**      | ASP.NET Core                             | `net10.0` |
| **ORM**            | Entity Framework Core + SQL Server       | `10.0.9`  |
| **Validation**     | FluentValidation.AspNetCore              | `11.3.1`  |
| **API Versioning** | Asp.Versioning.Mvc + ApiExplorer         | `8.1.0`   |
| **API Docs**       | Microsoft.AspNetCore.OpenApi             | `10.0.9`  |
| **API UI**         | Scalar.AspNetCore (Deep Space theme)     | `2.16.16` |
| **OpenAPI**        | Microsoft.OpenApi                        | `2.7.5`   |
| **Serialization**  | System.Text.Json                         | Built-in  |
| **Logging**        | `ILogger` + `[LoggerMessage]` source gen | Built-in  |

---

## 📁 Project Structure

```
Web-Api/
├── Web-Api.slnx                        # XML-based solution (new .NET 10 format)
└── Web-Api/
    ├── Program.cs                      # Application composition root & middleware pipeline
    ├── Web-Api.csproj                  # Project file & package references
    ├── appsettings.json                # Default configuration (connection string, CORS)
    ├── appsettings.Development.json    # Development-specific overrides
    ├── Web-Api.http                    # HTTP request file for IDE testing
    ├── Properties/
    │   └── launchSettings.json         # Dev launch profiles (http/https)
    │
    ├── Controllers/
    │   └── PersonController.cs         # Versioned REST endpoints for Person
    │
    ├── Data/
    │   └── AppDbContext.cs             # EF Core DbContext & model configuration
    │
    ├── Models/
    │   └── Person.cs                   # Domain entities (Person, PersonAddress [Owned])
    │
    ├── DTOs/
    │   ├── PersonCreateDto.cs          # Create input DTO
    │   ├── PersonUpdateDto.cs          # Update input DTO
    │   ├── PersonFilter.cs             # Query/filter parameters
    │   ├── PagedResult.cs              # Generic paged result envelope
    │   ├── PersonAddressCreateDto.cs   # Address input DTO
    │   └── PersonAddressDto.cs         # Address output DTO
    │
    ├── Services/
    │   ├── Interfaces/
    │   │   └── IPersonService.cs       # Service contract
    │   └── PersonEfService.cs          # EF Core (SQL Server) implementation
    │
    ├── Extensions/
    │   ├── PersonExtensions.cs         # Entity ↔ DTO mapping helpers
    │   └── PersonAddressExtensions.cs  # Address mapping helpers
    │
    ├── Validators/
    │   ├── PersonCreateDtoValidator.cs
    │   ├── PersonUpdateDtoValidator.cs
    │   └── PersonAddressCreateDtoValidator.cs
    │
    ├── Middleware/
    │   └── ExceptionHandlingMiddleware.cs  # Global error handling
    │
    ├── Responses/
    │   └── ApiResponse.cs              # Uniform response envelope<T>
    │
    └── Migrations/                     # EF Core migrations
```

---

## 🚀 Getting Started

### Prerequisites

> [!NOTE]
> This project targets **.NET 10**. Ensure you have the latest SDK installed.

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB (included with Visual Studio / .NET SDK workload)

### Quick Start

```bash
# 1️⃣ Restore dependencies
dotnet restore

# 2️⃣ Build the solution
dotnet build

# 3️⃣ Apply database migrations (EF Core provider)
git clone https://github.com/GiorgiKavtaradze-prog/person-api.git
cd person-api
dotnet ef database update

# 4️⃣ Run the API
dotnet run
```

> [!TIP]
> If the `dotnet ef` tool is not installed, run:
>
> ```bash
> dotnet tool install --global dotnet-ef
> ```

### Default Endpoints

| Protocol      | URL                             | Purpose                       |
| ------------- | ------------------------------- | ----------------------------- |
| **HTTP**      | `http://localhost:5191`         | Primary development endpoint  |
| **HTTPS**     | `https://localhost:7241`        | Secure development endpoint   |
| **Scalar UI** | `http://localhost:5191/scalar/` | Interactive API documentation |
| **Health**    | `http://localhost:5191/health`  | Health check endpoint         |

> [!NOTE]
> The root path `/` automatically redirects to the **Scalar API reference UI** at `/scalar/`.

---

## 📖 API Documentation

Once running, open the interactive documentation in your browser:

```
http://localhost:5191/scalar/
```

<div align="center">

### 🎨 Scalar — Modern API Explorer

</div>

Scalar provides a **modern, themeable** (Deep Space) OpenAPI explorer for testing every endpoint directly from the browser. Features include:

- 🌌 **Deep Space theme** — Easy on the eyes during long API sessions
- 🔍 **Full endpoint exploration** — Browse all routes with examples
- 🧪 **In-browser testing** — Execute requests without external tools
- 📋 **Schema inspection** — View request/response models in detail
- 🎯 **Version-aware** — Automatically groups by API version

---

## 🗂️ API Endpoints

> [!IMPORTANT]
> All endpoints are prefixed with the API version, e.g. `/api/v1/person`.

### REST Endpoints

|                   Method                    | Route                 | Description                          | Success Response           |
| :-----------------------------------------: | :-------------------- | :----------------------------------- | :------------------------- |
|  <span style="color:#61AFFE">`GET`</span>   | `/api/v1/person`      | Get a paged, filtered list of people | `200 OK`                   |
|  <span style="color:#61AFFE">`GET`</span>   | `/api/v1/person/{id}` | Get a single person by ID            | `200 OK` / `404 Not Found` |
|  <span style="color:#49CC90">`POST`</span>  | `/api/v1/person`      | Create a new person                  | `201 Created`              |
|  <span style="color:#FCA130">`PUT`</span>   | `/api/v1/person/{id}` | Update an existing person            | `200 OK` / `404 Not Found` |
| <span style="color:#F93E3E">`DELETE`</span> | `/api/v1/person/{id}` | Delete a person (idempotent)         | `200 OK`                   |

### Query Parameters — `GET /api/v1/person`

| Parameter   | Type       | Default | Description                       |
| :---------- | :--------- | :------ | :-------------------------------- |
| `MinSalary` | `decimal?` | —       | Minimum salary filter (inclusive) |
| `MaxSalary` | `decimal?` | —       | Maximum salary filter (inclusive) |
| `City`      | `string?`  | —       | Exact city name filter            |
| `Page`      | `int`      | `1`     | Page number (1-based)             |
| `PageSize`  | `int`      | `20`    | Page size (clamped to **1–200**)  |

### API Versioning

The API supports **three** version readers (default: `1.0`):

|  #  | Method           | Example                       |
| :-: | :--------------- | :---------------------------- |
|  1  | **URL Segment**  | `/api/v1/person`              |
|  2  | **Query String** | `/api/person?api-version=1.0` |
|  3  | **Header**       | `X-API-Version: 1.0`          |

---

## 📦 Data Models

### Person — Domain Entity

| Field            | Type            | Constraints                   | Notes                       |
| :--------------- | :-------------- | :---------------------------- | :-------------------------- |
| `Id`             | `int`           | Primary Key                   | Auto-generated              |
| `CreateDate`     | `DateTime`      | —                             | Set to `UtcNow` on creation |
| `Firstname`      | `string`        | Required, max 50              | —                           |
| `Lastname`       | `string`        | Required, max 50              | —                           |
| `JobPosition`    | `string`        | Required, max 50              | —                           |
| `Salary`         | `decimal`       | `0–100,000`, precision `18,2` | —                           |
| `WorkExperience` | `double`        | `≥ 0`                         | Years of experience         |
| `Address`        | `PersonAddress` | Required                      | EF Core `[Owned]` type      |

### PersonAddress — Owned Type

| Field        | Type     | Notes    |
| :----------- | :------- | :------- |
| `Country`    | `string` | Required |
| `City`       | `string` | Required |
| `HomeNumber` | `string` | Required |

### Example Request — Create Person

```http
POST /api/v1/person
Content-Type: application/json

{
  "firstname": "Nino",
  "lastname": "Tsereteli",
  "jobPosition": "Software Engineer",
  "salary": 85000,
  "workExperience": 5.5,
  "address": {
    "country": "Georgia",
    "city": "Tbilisi",
    "homeNumber": "12A"
  }
}
```

### Example Response — Uniform Envelope

```json
{
  "success": true,
  "data": {
    "id": 1,
    "createDate": "2026-07-29T10:17:26Z",
    "firstname": "Nino",
    "lastname": "Tsereteli",
    "jobPosition": "Software Engineer",
    "salary": 85000,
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

### Example Response — Paged Result

```json
{
  "success": true,
  "data": {
    "page": 1,
    "pageSize": 20,
    "totalCount": 42,
    "totalPages": 3,
    "data": [
      /* PersonDto[] */
    ]
  }
}
```

### Example Response — Error (Validation)

```json
{
  "success": false,
  "message": "Validation failed",
  "errors": ["Firstname is required", "Salary must be between 0 and 100000"]
}
```

---

## ⚙️ Configuration

### `appsettings.json`

```jsonc
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=WebApp;Trusted_Connection=True;MultipleActiveResultSets=True;",
  },
  "Cors": {
    "AllowedOrigins": ["http://localhost:3000", "https://localhost:3000"],
  },
}
```

| Section                               | Purpose                                  |
| :------------------------------------ | :--------------------------------------- |
| `ConnectionStrings:DefaultConnection` | SQL Server connection string for EF Core |
| `Cors:AllowedOrigins`                 | Allowed origins for CORS policy          |

---

## 🛡️ Error Handling

> [!IMPORTANT]
> All errors follow the **RFC 7807 Problem Details** format (`application/problem+json`).

### Error Status Codes

| Scenario                      | HTTP Status | Description                      |
| :---------------------------- | :---------: | :------------------------------- |
| Validation failure            |    `400`    | Bad Request — invalid input data |
| Resource not found            |    `404`    | Not Found — entity doesn't exist |
| `ArgumentException`           |    `400`    | Bad Request — invalid argument   |
| `UnauthorizedAccessException` |    `401`    | Unauthorized — access denied     |
| Client cancelled request      |    `499`    | Client Closed Request            |
| Unhandled exception           |    `500`    | Internal Server Error            |

### Environment-Aware Details

| Environment     | Behavior                                                |
| :-------------- | :------------------------------------------------------ |
| **Development** | Full exception details included (`ex.ToString()`)       |
| **Production**  | Generic message: _"An internal server error occurred."_ |

### Example Problem Details Response

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Bad Request",
  "status": 400,
  "detail": "Validation failed: Firstname is required",
  "instance": "/api/v1/person"
}
```

---

## 🧪 Development

### Useful Commands

```bash
# 🔥 Hot reload development
dotnet watch run --project Web-Api

# 📦 Create a new migration
cd Web-Api
dotnet ef migrations add <MigrationName>

# 🔄 Update database with latest migration
dotnet ef database update

# 🗑️ Drop database (development only!)
dotnet ef database drop

# 📋 List applied migrations
dotnet ef migrations list
```

### Health Check

```http
GET /health
```

Returns `200 OK` when the application is healthy — ideal for **Kubernetes** liveness/readiness probes and container orchestration platforms.

---

## 🏗️ Architecture Notes

> [!TIP]
> This project follows **clean architecture principles** with clear separation of concerns.

### Design Principles

| Principle                    | Implementation                                                                                            |
| :--------------------------- | :-------------------------------------------------------------------------------------------------------- |
| **Clean Separation**         | Controllers depend only on `IPersonService`; DTOs are decoupled from domain models via mapping extensions |
| **Dependency Injection**     | All services, validators, and the `DbContext` are registered through the built-in DI container            |
| **Cooperative Cancellation** | Every async operation accepts a `CancellationToken` for graceful shutdown                                 |
| **Idempotency**              | Delete operations are idempotent — repeated deletes return consistent results                             |

### Request Pipeline

```
Request → ExceptionHandlingMiddleware → HttpsRedirection → CORS
        → ResponseCaching → Authorization → Controllers → Response
```

### Key Patterns

- **Repository-like Service Layer** — `IPersonService` abstracts persistence
- **DTO Pattern** — Separate input/output models with mapping extensions
- **Uniform Response Envelope** — `ApiResponse<T>` wraps all responses
- **Global Exception Handling** — Single middleware catches all unhandled exceptions
- **FluentValidation** — Declarative validation rules with detailed messages

---

## 📄 License

This project is licensed under the **MIT License**.

[![License](https://img.shields.io/badge/license-MIT-green?style=for-the-badge)](LICENSE)

---

### 🌟 Built with passion using .NET 10

**Web-Api** · Person Management API · © 2026
