# 🏔️ 08 — Mountain Club · Web API + MVC Consumer

> First **two-solution project** — a REST Web API and an MVC front-end living in separate solutions. Data flows over HTTP via `HttpClient`.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![Web API](https://img.shields.io/badge/ASP.NET_Core-Web_API-green)
![MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-blue)
![EF Core](https://img.shields.io/badge/EF_Core-Code--First-5C2D91)
![HttpClient](https://img.shields.io/badge/Consumer-HttpClient-informational)

## 🖼️ Screenshots

| Login | Dashboard |
|---|---|
| ![Login](./screenshots/login.png) | ![Dashboard](./screenshots/dashboard.png) |

## 📌 What This Project Demonstrates

- **Physical separation of API and UI** — two independent solutions, deployable independently.
- **`HttpClient` (via `IHttpClientFactory`)** as the API consumer from MVC.
- **Swagger / OpenAPI** documentation exposed by the API.
- **CORS** setup for cross-origin calls in development.

The API is the source of truth for domain data; the MVC solution is a thin, view-oriented consumer that also owns its own authentication database.

## 🎯 Domain — Mountaineering Club

A hobby club tracking mountains, climbers, expeditions to those mountains, and the gear each climber owns.

## 📊 Database

**API side** (`ApplicationDbContext`):

| Table         | Purpose                                    |
|---------------|--------------------------------------------|
| `Mountains`   | Registered peaks (name, altitude, country) |
| `Climbers`    | Club member profiles                       |
| `Expeditions` | `Mountain × [Climber] × date × outcome`    |
| `Equipments`  | Gear inventory per climber                 |

**MVC side** (`AuthDbContext`) — separate DB for login concerns:

| Table       | Purpose                       |
|-------------|-------------------------------|
| `AppUsers`  | Cookie authentication users   |

## 🏗️ Tech Stack

- **API** — ASP.NET Core Web API + EF Core Code-First + Swagger — http://localhost:5155
- **MVC** — ASP.NET Core MVC + `HttpClient` + Cookie Authentication + Bootstrap 5 — http://localhost:5152
- Newtonsoft.Json for MVC-side response parsing
- CORS `AllowAll` policy in development

## 🚀 Running

Start the API **first**, then the MVC:

```bash
# Terminal 1 — API
cd 08-MountainClub/MountainClubApi
dotnet run
# → Swagger UI at http://localhost:5155

# Terminal 2 — MVC
cd 08-MountainClub/MountainClubMVC
dotnet run
# → http://localhost:5152
```

## 🔐 Test Credentials

```
admin@test.com  /  Admin123!
user@test.com   /  User123!
```

## 💡 Key Files to Study

- `MountainClubApi/Controllers/*.cs` — REST endpoints returning `IActionResult` with DTOs
- `MountainClubMVC/Controllers/*.cs` — controllers making `client.GetAsync("api/…")` calls
- `MountainClubMVC/Program.cs` — `AddHttpClient("MountainClubApi", …)` registration
- Compare with #09 to see the EF-Core-API vs Dapper-API version of the same architecture
