<div align="center">

# 🚀 Web-Api · Person Management API

### A modern, production-grade ASP.NET Core 10 Web API with JWT Authentication & Role-Based Authorization.

</div>

<table width="100%">
<tr>
<td align="center" width="16.66%"><a href="https://dotnet.microsoft.com/"><img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white"></a></td>
<td align="center" width="16.66%"><a href="https://learn.microsoft.com/ef/"><img src="https://img.shields.io/badge/EF%20Core-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white"></a></td>
<td align="center" width="16.66%"><a href="https://learn.microsoft.com/aspnet/core/security/authentication/"><img src="https://img.shields.io/badge/JWT-Auth-512BD4?style=for-the-badge&logo=jwt&logoColor=white"></a></td>
<td align="center" width="16.66%"><a href="https://fluentvalidation.net/"><img src="https://img.shields.io/badge/FluentValidation-11.3-1B6EC2?style=for-the-badge&logo=fluentvalidation&logoColor=white"></a></td>
<td align="center" width="16.66%"><a href="https://scalar.com/"><img src="https://img.shields.io/badge/Scalar-2.16-1A1A1A?style=for-the-badge&logo=scalar&logoColor=white"></a></td>
<td align="center" width="16.66%"><a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-green?style=for-the-badge"></a></td>
</tr>
</table>

---

![C# CommSchool image](public/CommSchool.jpg)

> [!IMPORTANT]
> Built on **.NET 10** with JWT Bearer authentication, role-based authorization, `TreatWarningsAsErrors`, and `latest-recommended` analysis level.

---

## ✨ Features

| Category       | Feature                   | Description                                             |
| -------------- | ------------------------- | ------------------------------------------------------- |
| **Security**   | JWT Authentication        | All endpoints require valid JWT token                   |
| **Security**   | Role-Based Authorization  | Only Admin role can update/delete resources             |
| **Core**       | Full CRUD                 | Create, read, update, and delete person resources       |
| **Querying**   | Pagination & Filtering    | Server-side paging with salary range and city filters   |
| **Validation** | FluentValidation          | DRY validation via shared base validator                |
| **Errors**     | RFC 7807 Problem Details  | Standardized error responses for HTTP APIs              |
| **Resilience** | Global Exception Handling | Centralized middleware with environment-aware details   |
| **Docs**       | OpenAPI + Scalar          | Modern, themeable interactive API documentation         |
| **Monitoring** | Health Checks             | Built-in `/health` endpoint                             |
| **Quality**    | Zero-Warning Policy       | `TreatWarningsAsErrors` + `latest-recommended` analysis |

---

## 🔐 Authentication & Authorization

### Overview

- **All Person endpoints** require a valid JWT token (`[Authorize]`)
- **PUT and DELETE** endpoints require the `Admin` role (`[Authorize(Roles = "Admin")]`)
- **POST, GET** endpoints require any authenticated user
- **Auth endpoint** (`/api/v1/auth/login`) is publicly accessible

### Default Seeded Users

| Username | Password    | Role    | Permissions                    |
| -------- | ----------- | ------- | ------------------------------ |
| `admin`  | `Admin@123` | `Admin` | Full access (CRUD)             |
| `user`   | `User@123`  | `User`  | Read & Create only (GET, POST) |

### Authentication Flow

1. **Login** — `POST /api/v1/auth/login` with credentials
2. **Receive JWT** — Response contains the Bearer token
3. **Use Token** — Add `Authorization: Bearer {token}` header to all Person API requests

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
    "expiresAt": "2026-08-04T12:00:00Z"
  },
  "message": "Login successful"
}
```

### Password Security

Passwords are hashed using **PBKDF2** with **SHA256** and **10,000 iterations** — no external packages required (KISS/YAGNI).

---

## 🗂️ API Endpoints

| Method   | Route                 | Auth Required | Role Required | Description                        |
| -------- | --------------------- | :-----------: | :-----------: | ---------------------------------- |
| `POST`   | `/api/v1/auth/login`  |      ❌       |       —       | Login and get JWT token            |
| `GET`    | `/api/v1/person`      |      ✅       |      Any      | Get paged, filtered list of people |
| `GET`    | `/api/v1/person/{id}` |      ✅       |      Any      | Get a single person by ID          |
| `POST`   | `/api/v1/person`      |      ✅       |      Any      | Create a new person                |
| `PUT`    | `/api/v1/person/{id}` |      ✅       |    `Admin`    | Update an existing person          |
| `DELETE` | `/api/v1/person/{id}` |      ✅       |    `Admin`    | Delete a person (idempotent)       |

---

## 📦 Data Models

### Person — Input DTO (Create/Update)

| Field            | Type            | Validation                       |
| ---------------- | --------------- | -------------------------------- |
| `CreateDate`     | `DateTime`      | Required, not greater than today |
| `Firstname`      | `string`        | Required, max 50 characters      |
| `Lastname`       | `string`        | Required, max 50 characters      |
| `JobPosition`    | `string`        | Required, max 50 characters      |
| `Salary`         | `decimal`       | Between 0 and 10,000             |
| `WorkExperience` | `double`        | Required, ≥ 0                    |
| `Address`        | `PersonAddress` | Required, all fields non-empty   |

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

---

## 🏗️ Architecture Principles

| Principle | Implementation                                                           |
| --------- | ------------------------------------------------------------------------ |
| **DRY**   | Shared `PersonDtoValidatorBase<T>` eliminates duplicate validation rules |
| **KISS**  | PBKDF2 password hashing using built-in .NET APIs (no extra packages)     |
| **YAGNI** | Only essential features — no over-engineering                            |
| **SOLID** | `IPersonService` & `IAuthService` interfaces for dependency inversion    |
| **SOLID** | Single responsibility — separate controllers, services, validators       |

---

## 🚀 Getting Started

```bash
# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Apply database migrations
dotnet ef database update

# Run the API
dotnet run
```

### Default Endpoints

| URL                             | Purpose                       |
| ------------------------------- | ----------------------------- |
| `http://localhost:5191`         | Primary development endpoint  |
| `http://localhost:5191/scalar/` | Interactive API documentation |
| `http://localhost:5191/health`  | Health check endpoint         |

---

### 🌟 Built with passion using .NET 10

**Web-Api** · Person Management API with JWT Auth · © 2026
