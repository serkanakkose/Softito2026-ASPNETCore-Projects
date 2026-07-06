# 🎨 03 — Project Code-First · Art Gallery

> The mirror image of #02. Same "no login, no PDF" scope — but here the schema is authored **in C#** and EF Core generates the tables.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-blue)
![EF Core](https://img.shields.io/badge/EF_Core-Code--First-5C2D91)
![Migrations](https://img.shields.io/badge/Migrations-Enabled-success)

## 🖼️ Screenshots

| Home | Artwork List |
|---|---|
| ![Home](./screenshots/home.png) | ![List](./screenshots/list.png) |

## 📌 What This Project Demonstrates

- **EF Core Code-First** workflow — POCO classes + `DbContext` become the source of truth for the schema.
- Migrations (`dotnet ef migrations add …`) as the mechanism for schema evolution.
- Fluent API + Data Annotations for constraints.

**Intentionally omitted:** login and PDF — scoped strictly to Code-First mechanics.

## 🎯 Domain — Art Gallery Management

Track artworks, the artists who created them, ongoing exhibitions and completed sales.

## 📊 Database

| Table         | Purpose                                     |
|---------------|---------------------------------------------|
| `Categories`  | Oil painting, sculpture, digital, …         |
| `Artists`     | Registered painters/creators                |
| `Artworks`    | Individual pieces (title, price, artist)    |
| `Exhibitions` | Physical/online shows featuring artworks    |
| `Sales`       | Completed transactions `Artwork × Buyer`    |

## 🏗️ Tech Stack

- ASP.NET Core MVC · EF Core Code-First (with migrations) · SQL Server LocalDB
- Bootstrap 5 UI with an accent palette tuned for a gallery feel

## 🚀 Running

```bash
cd 03-ProjectCodeFirst/ProjectCodeFirst
dotnet run
```

Browse: http://localhost:5061

## 💡 Key Files to Study

- `Models/ArtGalleryDbContext.cs` — hand-written context with Fluent API
- `Migrations/` — auto-generated schema evolution history
- Compare with `02-ProjectDbFirst/Models/CarRentalDbContext.cs` to see the two workflows side-by-side
