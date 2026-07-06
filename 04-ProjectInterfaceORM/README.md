# 🏢 04 — Project Interface ORM · Coworking Reservation

> Introduces **interface-based data access** — the UI layer never talks to `DbContext` directly, only to interfaces. First step toward a testable, decoupled architecture.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-blue)
![Repository](https://img.shields.io/badge/Pattern-Repository-orange)
![Multi-Project](https://img.shields.io/badge/Solution-3_projects-informational)

## 🖼️ Screenshots

| Login | Dashboard |
|---|---|
| ![Login](./screenshots/login.png) | ![Dashboard](./screenshots/dashboard.png) |

## 📌 What This Project Demonstrates

- **Repository / Interface** pattern — every entity has an `I{Entity}Repository` interface + concrete EF Core implementation.
- **Solution split** — three projects: `.Models` (POCOs), `.Data` (DbContext + repositories), and the MVC UI.
- Dependency injection wiring interfaces to implementations.

This is the architectural sibling of #05 — same idea, taken one step further into physical N-layer separation.

## 🎯 Domain — Coworking Space Reservations

Multi-branch coworking booking system. Members reserve workspace rooms with configurable amenities across different branches.

## 📊 Database

| Table            | Purpose                                        |
|------------------|------------------------------------------------|
| `AppUsers`       | Registered members                             |
| `Branches`       | Physical coworking locations                   |
| `WorkspaceRooms` | Bookable rooms grouped under a branch          |
| `Amenities`      | Whiteboards, projectors, coffee, …             |
| `RoomAmenities`  | Junction: which amenities a room has           |
| `Reservations`   | `Member × Room × start × end`                  |

## 🏗️ Tech Stack

- ASP.NET Core MVC (`ProjectInterfaceORM`)
- Data project (`ProjectInterfaceORM.Data`) — EF Core context + repositories
- Models project (`ProjectInterfaceORM.Models`) — POCO domain classes split into `Admin/` and `User/` folders
- Cookie Authentication · Bootstrap 5

## 🚀 Running

```bash
cd 04-ProjectInterfaceORM/ProjectInterfaceORM
dotnet run
```

Browse: http://localhost:5113

## 🔐 Test Credentials

```
admin@test.com  /  Admin123!
user@test.com   /  User123!
```

## 💡 Key Files to Study

- `ProjectInterfaceORM.Data/Repositories/I*Repository.cs` — the interfaces
- `ProjectInterfaceORM.Data/Repositories/*Repository.cs` — EF Core implementations
- `ProjectInterfaceORM/Program.cs` — DI registration linking interfaces to concrete classes
