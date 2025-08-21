# 🔐 Advanced Authentication System

An enterprise-grade authentication system built using **.NET 8**, following **Onion Architecture**, **Repository Pattern**, and modern authentication best practices. Designed as part of a technical assessment for Clearer Outsourcing.

---

## 🚀 Features

- ✅ **User Registration** with secure password hashing (ASP.NET Identity)
- ✅ **User Login** with JWT generation
- ✅ **JWT Token Validation Middleware**
- ✅ **Two-Factor Authentication (2FA)** via:
  - Time-based OTP (TOTP)
  - SMS Verification
  - Email Code Verification
- ✅ **Audit Logging** of login attempts and security events
- ✅ **Secure Password Hashing** (ASP.NET Identity)
- ✅ **Device/Session Management**
- ✅ **Rate Limiting & Brute-force Protection**
- ✅ Built with **Clean Code**, **SOLID Principles**, and **Unit-Testable Design**

---

## 🧱 Architecture

### ✅ Onion Architecture (Clean Architecture)

The solution is structured into the following layers:

/src
│

├── MyBank.Domain # Entities, Enums, Interfaces (core business logic)

├── MyBank.Application # Use cases, DTOs, Interfaces, MediatR handlers

├── MyBank.Infrastructure # Repositories, services, external integrations (SMS, Email)

├── MyBank.Persistence # EF Core context, migrations, repository implementations

├── MyBank.API # Presentation layer - controllers, middleware, auth setup


### ✅ Patterns & Practices

- **Repository Pattern** – abstract data access logic
- **Dependency Injection** – manage service lifetimes
- **CQRS with MediatR** – separate read/write operations cleanly
- **Configuration Binding** – secure and type-safe app settings
- **Options Pattern** – for managing settings like JWT, 2FA, etc.

---

## 🔐 Security Design

| Feature                 | Details                                                                      |
|------------------------|-------------------------------------------------------------------------------|
| Password Hashing       | ASP.NET Identity's built-in hashing                                          |
| Token Authentication   | JWT Bearer Tokens with expiration and validation                             |
| Two-Factor Auth        | TOTP + optional SMS/Email verification                                       |
| Rate Limiting          | Basic middleware-based rate limiting applied to auth endpoints               |
| Audit Trails           | Logs successful and failed login/2FA attempts                                |
| Device Fingerprinting  | Optional Device ID stored in cookies for persistent sessions                 |

---

## 🧪 API Endpoints (Auth Module)

| Method | Endpoint                 | Description                      |
|--------|--------------------------|----------------------------------|
| POST   | `/api/auth/register`     | Register new user                |
| POST   | `/api/auth/login`        | Authenticate user, return JWT    |
| POST   | `/api/auth/verify-2fa`   | Verify 2FA token (TOTP/SMS/Email)|
| GET    | `/api/auth/status`       | Get 2FA & login status           |
| POST   | `/api/auth/logout`       | Invalidate session (if tracked)  |

---

## 🔧 Tech Stack

- **.NET 8 / ASP.NET Core Web API**
- **Entity Framework Core (In-Memory / SQLite)**
- **MediatR (CQRS)**
- **FluentValidation**
- **AutoMapper**
- **JWT Bearer Authentication**
- **BCrypt / ASP.NET Identity**
- **TOTP (via Otp.NET)**
- **Postman / Swagger for API Testing**

---

## 🧪 How to Run

```bash
# 1. Clone the repo
git clone https://github.com/your-username/advanced-auth-system.git
cd advanced-auth-system

# 2. Setup the database (InMemory or SQLite)
# 3. Run the application
dotnet run --project MyBank.API

# 4. Open Swagger at:
http://localhost:5000/swagger
📁 Folder Structure
📦 MyBank
├── 📂 API             → Entry point: controllers, middlewares, swagger
├── 📂 Application     → DTOs, services interfaces, MediatR handlers
├── 📂 Domain          → Entities, enums, domain interfaces
├── 📂 Infrastructure  → Email/SMS/TOTP providers
├── 📂 Persistence     → DbContext, Repository implementations

📬 Postman Collection
Import the Postman_Collection.json file from the /docs folder.

Includes tests for:

Register

Login

2FA Setup

Token Validation

📄 Additional Notes
💡 This solution goes beyond the basic requirement to showcase:

Secure authentication design

Multi-factor authentication

Modular architecture suited for microservices

📦 Easily extendable to include OAuth2, IdentityServer, or third-party login.

📚 References
Microsoft Docs – JWT Authentication

Onion Architecture

MediatR

Otp.NET

✅ Deliverables Checklist
Deliverable	Status
GitHub Repository	✅
Swagger/Postman API Tests	✅
Documentation (README)	✅
