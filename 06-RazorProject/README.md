# 🐾 06 — Razor Project · Veterinary Clinic

> Departure from MVC — this one uses **Razor Pages** for a page-oriented UI, and **ADO.NET (raw `SqlConnection`)** for data access. No ORM. No safety net.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![Razor Pages](https://img.shields.io/badge/ASP.NET_Core-Razor_Pages-purple)
![ADO.NET](https://img.shields.io/badge/Data-ADO.NET_Raw-CC2927)

## 🖼️ Screenshots

| Login | Dashboard |
|---|---|
| ![Login](./screenshots/login.png) | ![Dashboard](./screenshots/dashboard.png) |

## 📌 What This Project Demonstrates

- **Razor Pages** as an alternative to controller-based MVC — page + code-behind (`.cshtml` + `.cshtml.cs`).
- **Raw ADO.NET** — hand-written `SqlConnection`, `SqlCommand`, `SqlDataReader`. You own every parameter binding.
- Life without an ORM: what EF Core actually saves you from.

## 🎯 Domain — Veterinary Clinic

Track pets, their owners, and each visit for medical examinations.

## 📊 Database

| Table       | Purpose                                     |
|-------------|---------------------------------------------|
| `Sahip`     | Pet owner (name, phone, address)            |
| `Hayvan`    | Pet (name, species, breed, birthdate, owner FK) |
| `Muayene`   | Examination record (`Hayvan × date × notes × cost`) |

## 🏗️ Tech Stack

- ASP.NET Core Razor Pages
- `Microsoft.Data.SqlClient` — raw ADO.NET, no ORM
- Cookie Authentication
- Bootstrap 5 · Bootstrap Icons

## 🚀 Running

```bash
cd 06-RazorProject/RazorProject
dotnet run
```

Browse: http://localhost:5158

## 🔐 Test Credentials

```
admin@test.com  /  Admin123!
user@test.com   /  User123!
```

## 💡 Key Files to Study

- `Pages/**/*.cshtml.cs` — page models with raw `SqlCommand` calls
- `Data/DbHelper.cs` — connection factory + query helpers
- Any `ExecuteReader` loop — see how much boilerplate an ORM removes
