# 📋 07 — Dapper Project MVC · Task Management

> A monolithic MVC app powered by **Dapper micro-ORM** and **Stored Procedures**. All data operations flow through hand-written SPs.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-blue)
![Dapper](https://img.shields.io/badge/Dapper-Micro--ORM-orange)
![Stored Procedures](https://img.shields.io/badge/Data-Stored_Procedures-CC2927)

## 🖼️ Screenshots

| Login | Dashboard |
|---|---|
| ![Login](./screenshots/login.png) | ![Dashboard](./screenshots/dashboard.png) |

## 📌 What This Project Demonstrates

- **Dapper** — thin object mapping without change-tracking overhead.
- **Stored Procedures for every operation** — all business rules pushed to SQL side.
- Contrast against EF Core: less magic, more control, more SQL knowledge required.
- Monolithic MVC (no API split) so the Dapper story stays undistracted.

## 🎯 Domain — Task & Project Management

A simple team task tracker: users work on projects, projects contain tasks, tasks move through statuses (To Do → In Progress → Done).

## 📊 Database

| Table       | Purpose                                     |
|-------------|---------------------------------------------|
| `AuthUsers` | Login credentials                           |
| `Users`     | Team member profiles                        |
| `Projects`  | Named containers for work                   |
| `Statuses`  | Configurable pipeline stages                |
| `Tasks`     | `Project × User × Status × title × due`     |

Every CRUD operation has its own SP (e.g. `sp_Task_GetAll`, `sp_Task_Add`, `sp_Task_UpdateStatus`).

## 🏗️ Tech Stack

- ASP.NET Core MVC (monolith — no separate API)
- **Dapper** + **`Microsoft.Data.SqlClient`**
- SQL Server LocalDB — schema + SPs created idempotently on startup
- Cookie Authentication with SP-backed login (`sp_Auth_Login`, `sp_Auth_Register`)
- Bootstrap 5 UI

## 🚀 Running

```bash
cd 07-DpperProjectMVC/DpperProjectMVC
dotnet run
```

Browse: http://localhost:5098

## 🔐 Test Credentials

```
admin@test.com  /  Admin123!
user@test.com   /  User123!
```

## 💡 Key Files to Study

- `Models/Context.cs` — `DapperContext` returning `SqlConnection`
- Any `*Repository.cs` — see how `conn.QueryAsync<T>("sp_Name", …, commandType: StoredProcedure)` replaces LINQ
- SP scripts in `Data/DbInit.cs` — the actual SQL the app runs
