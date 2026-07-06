# 🏨 05 — Katmanli Code-First · Hotel Reservation

> Classic **N-Layer (DAL / BLL / UI)** architecture. The natural next step after #04's repository pattern — same interface-based decoupling, now with a fully separated business logic layer.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-blue)
![N-Layer](https://img.shields.io/badge/Architecture-N--Layer-red)
![EF Core](https://img.shields.io/badge/EF_Core-Code--First-5C2D91)

## 🖼️ Screenshots

| Login | Dashboard |
|---|---|
| ![Login](./screenshots/login.png) | ![Dashboard](./screenshots/dashboard.png) |

## 📌 What This Project Demonstrates

- **Physical N-Layer separation** — Data, Model, and UI are separate `.csproj` files with strict, one-way references (`UI → BLL/Data → Model`).
- **Business logic isolation** — repositories don't leak into controllers; a service/manager layer sits in between.
- **UnitOfWork** pattern (implicit through the data project).

## 🎯 Domain — Hotel Reservation System

Manage hotel rooms, customer profiles, and check-in/check-out reservations.

## 📊 Database

| Table          | Purpose                                     |
|----------------|---------------------------------------------|
| `AppUsers`     | Login accounts for staff/customers          |
| `Rooms`        | Rooms with type, capacity, nightly price    |
| `Customers`    | Guest profiles                              |
| `Reservations` | `Customer × Room × check-in × check-out`    |

## 🏗️ Tech Stack

- **UI Layer** — ASP.NET Core MVC (`KatmanlıCfIlkProje`)
- **Data Layer** — EF Core Code-First (`KatmanlıCfIlkProje.Data`)
- **Model Layer** — POCO entities (`KatmanlıCfIlkProje.Model`)
- Cookie Authentication · Bootstrap 5

## 🚀 Running

```bash
cd 05-KatmanliCodeFirst/KatmanlıCfIlkProje
dotnet run
```

Browse: http://localhost:5179

## 🔐 Test Credentials

```
admin@test.com  /  Admin123!
user@test.com   /  User123!
```

## 💡 Key Files to Study

- `*.Model/*.cs` — POCOs (referenced by everything, references nothing)
- `*.Data/` — EF Core DbContext + repositories/UoW (references only Model)
- `*/Controllers/*.cs` — controllers never touch DbContext directly
