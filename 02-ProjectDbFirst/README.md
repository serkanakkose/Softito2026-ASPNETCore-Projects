# 🚗 02 — Project DB-First · Car Rental

> Reverse-engineering an existing SQL Server schema into EF Core entities via **Database-First** scaffolding.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-blue)
![EF Core](https://img.shields.io/badge/EF_Core-DB--First-5C2D91)

## 🖼️ Screenshots

| Home | Car List |
|---|---|
| ![Home](./screenshots/home.png) | ![List](./screenshots/list.png) |

## 📌 What This Project Demonstrates

- **EF Core Database-First** workflow — `Scaffold-DbContext` generates entity classes and `DbContext` from an existing schema.
- Working with a schema you **don't own** or can't change (common in enterprise environments).
- Difference between hand-written POCOs and scaffolded models.

**Intentionally omitted:** login and PDF — this sample is scoped to the DB-First workflow only.

## 🎯 Domain — Car Rental

Manage a rental fleet: cars grouped by brand and category, rented to customers over date ranges.

## 📊 Database

| Table          | Purpose                             |
|----------------|-------------------------------------|
| `Brands`       | Toyota, Ford, BMW, …                |
| `CarCategories`| Sedan, SUV, hatchback, …            |
| `Cars`         | Individual vehicles in the fleet    |
| `Customers`    | People who rent cars                |
| `Rentals`      | `Car × Customer × dates × price`    |

Schema is created on first run and re-scaffolded by EF tooling.

## 🏗️ Tech Stack

- ASP.NET Core MVC · EF Core Database-First · SQL Server LocalDB
- Bootstrap 5 UI

## 🚀 Running

```bash
cd 02-ProjectDbFirst/ProjectDdFirst
dotnet run
```

Browse: http://localhost:5052

## 💡 Key Files to Study

- `Models/CarRentalDbContext.cs` — the scaffolded context (compare with 03's hand-written one)
- `Models/*.cs` — entities generated from the DB schema
