# ♻️ 01 — JQuery CF Project · Waste Management

> The first project of the series. An MVC application whose CRUD screens are driven end-to-end by **jQuery + AJAX**, backed by **EF Core Code-First**.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-blue)
![EF Core](https://img.shields.io/badge/EF_Core-Code--First-5C2D91)
![jQuery](https://img.shields.io/badge/jQuery-AJAX-0769AD?logo=jquery&logoColor=white)

## 🖼️ Screenshots

| Login | Dashboard |
|---|---|
| ![Login](./screenshots/login.png) | ![Dashboard](./screenshots/dashboard.png) |

## 📌 What This Project Demonstrates

- **AJAX-driven UI** — no full-page reloads; every list/insert/update/delete goes through `$.ajax`.
- **EF Core Code-First** basics — `DbContext` + POCO entities + startup schema creation.
- **Partial views** rendered on demand as JSON HTML fragments.

Everything else (auth, PDF, layered architecture) is intentionally kept minimal so the AJAX flow stays center-stage.

## 🎯 Domain — Recycling & Waste Tracking

Track waste-type collection across recycling centers with a simple disposal log.

## 📊 Database

| Table            | Purpose                                       |
|------------------|-----------------------------------------------|
| `AppUsers`       | Identity/cookie authentication users          |
| `WasteTypes`     | Categories of waste (paper, glass, plastic…)  |
| `RecycleCenters` | Physical collection points                    |
| `DisposalLogs`   | Records of `WasteType × RecycleCenter × Date` |

Auto-created on startup — no manual migration step.

## 🏗️ Tech Stack

- ASP.NET Core MVC · EF Core Code-First · SQL Server LocalDB
- jQuery 3 + AJAX for CRUD screens
- Bootstrap 5 UI
- Cookie Authentication

## 🚀 Running

```bash
cd 01-JQueryCFproject/JQueryCFproject
dotnet run
```

Browse: http://localhost:5002 (or https://localhost:7194)

## 🔐 Test Credentials

```
admin@test.com  /  Admin123!
user@test.com   /  User123!
```

## 💡 Key Files to Study

- `Controllers/*.cs` — endpoints returning `JsonResult` / `PartialView`
- `wwwroot/js/site.js` — AJAX call patterns
- `Models/AppDbContext.cs` — EF Core Code-First configuration
