# 💰 LoanApp — Full Stack Loan Management System

A production-ready loan application platform built with **ASP.NET Core 8** + **Entity Framework Core** + **SQLite**, featuring a beautiful dark-themed frontend.

---

## 🏗️ Architecture

```
LoanApp/
├── LoanApp.sln
└── LoanApp.API/
    ├── Controllers/
    │   ├── AuthController.cs       # Register / Login → JWT
    │   └── LoansController.cs      # CRUD + review + disburse + payments
    ├── Models/
    │   └── Models.cs               # User, LoanApplication, LoanPayment, enums
    ├── DTOs/
    │   └── DTOs.cs                 # Request/response records
    ├── Data/
    │   └── AppDbContext.cs         # EF Core context + seed data
    ├── Services/
    │   ├── AuthService.cs          # BCrypt + JWT generation
    │   └── LoanService.cs          # Business logic, amortization calculator
    ├── Migrations/                 # EF migrations (auto-applied on startup)
    ├── wwwroot/
    │   └── index.html              # Full SPA frontend (vanilla JS)
    ├── Program.cs                  # DI, middleware, JWT, Swagger, CORS
    └── appsettings.json
```

---

## 🚀 Quick Start

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### Run
```bash
cd LoanApp/LoanApp.API
dotnet restore
dotnet run
```

The app starts at **http://localhost:5000**  
Swagger UI: **http://localhost:5000/swagger**

---

## 🔐 Demo Accounts

| Role      | Email                    | Password     |
|-----------|--------------------------|--------------|
| Admin     | admin@loanapp.com        | Admin@123    |
| Officer   | officer@loanapp.com      | Officer@123  |
| Applicant | james@example.com        | User@123     |

---

## ✨ Features

### For Applicants
- **Register / Login** with JWT auth
- **Apply for loans** — Personal, Home, Auto, Business
- **Live rate calculator** — adjusts based on credit score
- **Track applications** — see status, review notes
- **Make payments** once loan is active

### For Loan Officers / Admins
- **Dashboard** with portfolio stats (total disbursed, outstanding, active loans)
- **Review applications** — Approve / Reject / Mark Under Review
- **Disburse loans** — generates full amortization schedule
- **Record payments** — auto-closes loan when fully repaid

---

## 🔌 API Endpoints

### Auth
| Method | Endpoint             | Description        |
|--------|----------------------|--------------------|
| POST   | /api/auth/register   | Create account     |
| POST   | /api/auth/login      | Get JWT token      |

### Loans
| Method | Endpoint                              | Role            |
|--------|---------------------------------------|-----------------|
| GET    | /api/loans                            | All (filtered)  |
| GET    | /api/loans/{id}                       | Detail          |
| POST   | /api/loans                            | Applicant only  |
| PUT    | /api/loans/{id}/review                | Officer/Admin   |
| PUT    | /api/loans/{id}/disburse              | Officer/Admin   |
| POST   | /api/loans/{id}/payments/{paymentId}  | Authenticated   |
| GET    | /api/loans/dashboard                  | Officer/Admin   |

---

## 💡 Business Logic

### Interest Rate Engine
Base rates by loan type:
- **Personal**: 12.5%  
- **Home**: 7.5%  
- **Auto**: 9.0%  
- **Business**: 11.0%  

Credit score adjustments:
- 750+: −1.5%
- 700–749: −0.5%
- 650–699: ±0%
- 600–649: +1.5%
- <600: +3.0%

### Amortization
Standard reducing-balance schedule generated on disbursal. Final payment adjusted to clear exact remaining balance.

---

## 🗄️ Database

SQLite (`loanapp.db`) — auto-created on first run via `db.Database.Migrate()`.  
Switch to SQL Server by changing the provider in `Program.cs` and `appsettings.json`.

---

## 🔧 Configuration

Edit `appsettings.json`:
```json
{
  "Jwt": { "Key": "your-256-bit-secret" }
}
```
