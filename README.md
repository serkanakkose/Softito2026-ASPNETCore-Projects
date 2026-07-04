# Softito 2026 — ASP.NET Core Projects

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-13.0-239120?logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927?logo=microsoftsqlserver&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-yellow.svg)
![Status](https://img.shields.io/badge/status-learning--portfolio-brightgreen)

> **Nine hands-on ASP.NET Core projects, each built around a different architectural pattern.**
> A progressive learning portfolio — from the simplest MVC + jQuery starter to a full Web-API-backed pharmacy management system with PDF reporting.

---

## 📖 About This Repository

This repository is a **structured practice portfolio** built during the *Softito 2026 Backend Bootcamp*. Instead of a single "kitchen-sink" application, each folder is an **independent, runnable project** that isolates one architectural idea so it can be studied in depth:

- ORMs — from raw **ADO.NET**, to **Dapper + Stored Procedures**, to **Entity Framework Core** (Code-First & DB-First)
- UI Paradigms — **MVC**, **Razor Pages**, **jQuery/AJAX-driven** SPAs
- Application Shape — from **monolith** to **Web API + HttpClient MVC** two-solution setups
- Design Patterns — **Repository**, **Unit of Work**, **N-Layer (DAL/BLL/UI)**, **Interface segregation**

Every project after #01 introduces at least one new concept that the previous ones lacked. Read them in order and you get a hands-on tour of how a .NET web application can be structured.

---

## 🗺️ The Learning Path

| #  | Project                                              | Stack                                    | What's New Here                                          |
|----|------------------------------------------------------|------------------------------------------|----------------------------------------------------------|
| 01 | [**JQuery CF Project**](./01-JQueryCFproject/)       | MVC · EF Core Code-First · jQuery · AJAX | Baseline — first MVC app, AJAX-driven CRUD               |
| 02 | [**Project DB-First**](./02-ProjectDbFirst/)         | MVC · EF Core Database-First             | Reverse-engineering an existing schema into models       |
| 03 | [**Project Code-First**](./03-ProjectCodeFirst/)     | MVC · EF Core Code-First · Migrations    | Model-driven schema evolution                            |
| 04 | [**Project Interface ORM**](./04-ProjectInterfaceORM/) | MVC · EF Core · Repository Pattern      | Interface-based data access abstraction                  |
| 05 | [**Katmanli Code-First**](./05-KatmanliCodeFirst/)   | MVC · EF Core · N-Layer (DAL/BLL/UI)     | Clean separation into physical assemblies                |
| 06 | [**Razor Project**](./06-RazorProject/)              | Razor Pages · ADO.NET · Raw SQL          | Page-oriented UI without controllers, no ORM safety net  |
| 07 | [**Dapper Project MVC**](./07-DpperProjectMVC/)      | MVC · Dapper · Stored Procedures         | Micro-ORM performance, SQL ownership                     |
| 08 | [**Mountain Club**](./08-MountainClub/)              | Web API + MVC · EF Core · HttpClient     | First split into two solutions, cross-service calls      |
| 09 | [**Eczane (Pharmacy) System**](./09-EczaneSistem/)   | Web API + MVC · Dapper · QuestPDF        | Final capstone — Dapper API, PDF reports, per-page search |

Each project ships its own `README.md` with the domain description, database schema, screenshots placeholders, and run instructions.

---

## 🧭 Architecture Matrix

|                       | 01 | 02 | 03 | 04 | 05 | 06 | 07 | 08 | 09 |
|-----------------------|:--:|:--:|:--:|:--:|:--:|:--:|:--:|:--:|:--:|
| ASP.NET Core MVC      | ✅ | ✅ | ✅ | ✅ | ✅ |    | ✅ | ✅ | ✅ |
| Razor Pages           |    |    |    |    |    | ✅ |    |    |    |
| Web API (separate)    |    |    |    |    |    |    |    | ✅ | ✅ |
| Entity Framework Core | ✅ | ✅ | ✅ | ✅ | ✅ |    |    | ✅ |    |
| Dapper + SP           |    |    |    |    |    |    | ✅ |    | ✅ |
| ADO.NET (raw)         |    |    |    |    |    | ✅ |    |    |    |
| Cookie Authentication | ✅ | — | — | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| Repository Pattern    |    |    |    | ✅ | ✅ |    |    |    |    |
| N-Layer               |    |    |    |    | ✅ |    |    |    |    |
| jQuery / AJAX         | ✅ |    |    |    |    |    |    |    |    |
| HttpClient consumer   |    |    |    |    |    |    |    | ✅ | ✅ |
| PDF Reporting         | —  | —  | —  | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| Per-page Search       |    |    |    |    |    |    |    |    | ✅ |

*(— = intentionally omitted so the sample stays focused on the featured pattern.)*

---

## 🧰 Common Building Blocks

Wherever they appear, these libraries are used consistently across projects:

| Concern              | Library / Approach                                                |
|----------------------|-------------------------------------------------------------------|
| Authentication       | ASP.NET Core Identity **or** raw Cookie Authentication            |
| PDF Generation       | [QuestPDF](https://www.questpdf.com/) (Community license)         |
| JSON Serialization   | `System.Text.Json` (API), `Newtonsoft.Json` (MVC ↔ API bridges)   |
| DB Engine            | SQL Server LocalDB (`(localdb)\MSSQLLocalDB`)                     |
| Schema Bootstrap     | Idempotent `IF NOT EXISTS` scripts run on app startup             |
| Front-end            | Bootstrap 5 + Bootstrap Icons, project-specific accent palettes   |
| Password Storage     | SHA-256 with per-user salt (learning purpose — not production)    |

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB (ships with Visual Studio) **or** a full SQL Server instance
- A code editor: Visual Studio 2022+, Rider, or VS Code with the C# Dev Kit

### Clone & Run

```bash
git clone https://github.com/serkanakkose/Softito2026-ASPNETCore-Projects.git
cd Softito2026-ASPNETCore-Projects

# Pick any project and run it
cd 01-JQueryCFproject
dotnet run
```

### Running a Split-Solution Project (08 or 09)

Projects **#08** and **#09** consist of **two independent solutions** — a Web API and an MVC consumer. Start the API first, then the MVC:

```bash
# Terminal 1 — start the API
cd 09-EczaneSistem/EczaneApi
dotnet run
# → http://localhost:5067 (Swagger UI on root)

# Terminal 2 — start the MVC client
cd 09-EczaneSistem/EczaneMvc
dotnet run
# → http://localhost:5068 (Login screen)
```

Test credentials shipped in seed data (where a login screen exists):

```
Admin — admin@test.com  /  Admin123!
User  — user@test.com   /  User123!
```

---

## 📁 Repository Structure

```
Softito2026-ASPNETCore-Projects/
│
├── 01-JQueryCFproject/          MVC + jQuery/AJAX + EF Core Code-First
├── 02-ProjectDbFirst/           MVC + EF Core Database-First
├── 03-ProjectCodeFirst/         MVC + EF Core Code-First
├── 04-ProjectInterfaceORM/      MVC + Repository pattern
├── 05-KatmanliCodeFirst/        N-Layer (DAL / BLL / UI)
├── 06-RazorProject/             Razor Pages + ADO.NET
├── 07-DpperProjectMVC/          MVC + Dapper + Stored Procedures
├── 08-MountainClub/             Web API + MVC (EF Core)
│   ├── MountainClubApi/
│   └── MountainClubMVC/
├── 09-EczaneSistem/             Web API + MVC (Dapper + PDF)
│   ├── EczaneApi/
│   └── EczaneMvc/
│
├── .gitignore
└── README.md                    ← you are here
```

---

## 🎯 Why These Choices?

Some deliberate design decisions worth calling out:

- **No single "ideal" architecture is promoted.** Each project shows a pattern that shines in *some* context — Dapper for SQL-heavy reporting workloads, EF Core for rapid modeling, Razor Pages for simple form-driven apps.
- **Authentication is intentionally simple.** No role hierarchies, no elaborate permission systems — the point of these samples is the **data-access and structural** decisions, not identity.
- **Every schema is created idempotently on startup.** Clone, `dotnet run`, and you have working data in seconds — no migration ceremonies required.
- **Two-solution projects use raw `HttpClient`** rather than a code-generated client or gRPC. This makes the HTTP contract visible at every call site — good for learning.

---

## 👤 Author

**Serkan Akköse**
- GitHub: [@serkanakkose](https://github.com/serkanakkose)
- Portfolio built during the Softito 2026 Backend Bootcamp

---

## 📜 License

Released under the [MIT License](./LICENSE) — feel free to fork, copy, and remix for your own learning.
