# 💊 09 — Eczane Sistem · Pharmacy Management (Capstone)

> The capstone of the series — combines everything: **Dapper Web API**, **MVC consumer via HttpClient**, **QuestPDF reporting**, and **per-page search** on every CRUD screen.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![Web API](https://img.shields.io/badge/ASP.NET_Core-Web_API-green)
![MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-blue)
![Dapper](https://img.shields.io/badge/Dapper-Micro--ORM-orange)
![Stored Procedures](https://img.shields.io/badge/Data-Stored_Procedures-CC2927)
![QuestPDF](https://img.shields.io/badge/PDF-QuestPDF-4B9CD3)

## 🖼️ Screenshots

| Login | Dashboard |
|---|---|
| ![Login](./screenshots/login.png) | ![Dashboard](./screenshots/dashboard.png) |

## 📌 What This Project Demonstrates

- **Dapper Web API + HttpClient MVC** — the "missing" combination that #07 (Dapper monolith) and #08 (EF Core split) didn't cover.
- **QuestPDF** for landscape A4 reports (drug list, sales report, customer list).
- **Server-side search** on every list page (`?aramaKelimesi=…`).
- **Idempotent DB bootstrap** — 6 tables, 26 stored procedures, and seed data created on first run.

## 🎯 Domain — Pharmacy Management

Track drug inventory categorized and sourced from manufacturers, sold to customers with per-sale line items.

## 📊 Database

| Table         | Purpose                                        |
|---------------|------------------------------------------------|
| `Kullanicilar`| Login accounts                                 |
| `Kategoriler` | Drug categories (antibiotic, painkiller, …)    |
| `Ureticiler`  | Manufacturers (Bayer, Pfizer, Sanofi, …)       |
| `Ilaclar`     | Individual drugs with barcode, price, stock    |
| `Musteriler`  | Customer profiles                              |
| `Satislar`    | Sales transactions `Drug × Customer × qty × total` |

**26 stored procedures** — five CRUDs per entity + `sp_Auth_Login` / `sp_Auth_Register`.

## 🏗️ Tech Stack

**API** (`EczaneApi`, port `5067`):
- ASP.NET Core Web API
- Dapper + `Microsoft.Data.SqlClient`
- Stored Procedures for every operation
- Swashbuckle (Swagger UI)

**MVC** (`EczaneMvc`, port `5068`):
- ASP.NET Core MVC
- `HttpClient` via `IHttpClientFactory`
- Newtonsoft.Json
- QuestPDF (Community license) for reports
- Cookie Authentication (SP-backed)
- Bootstrap 5 with a teal accent palette

## 📄 PDF Reports

| Report              | Endpoint                    | Content                                    |
|---------------------|-----------------------------|--------------------------------------------|
| Drug List           | `/Pdf/IlacListesi`          | Every drug with stock & price              |
| Sales Report        | `/Pdf/SatisRaporu`          | Date-sorted sales + total revenue          |
| Customer List       | `/Pdf/MusteriListesi`       | All registered customers                   |

## 🔍 Search

Every CRUD index page accepts an `aramaKelimesi` query parameter and filters client-side after the API call:

```csharp
if (!string.IsNullOrWhiteSpace(aramaKelimesi))
{
    list = list.Where(x => x.Ad.Contains(aramaKelimesi, StringComparison.OrdinalIgnoreCase))
               .ToList();
}
```

Fields searched: category name/description · manufacturer name/country · drug name/barcode/category/manufacturer · customer name/phone/email · sale drug/customer.

## 🚀 Running

Start the API **first**, then the MVC:

```bash
# Terminal 1 — API
cd 09-EczaneSistem/EczaneApi
dotnet run
# → Swagger UI at http://localhost:5067

# Terminal 2 — MVC
cd 09-EczaneSistem/EczaneMvc
dotnet run
# → Login screen at http://localhost:5068
```

## 🔐 Test Credentials

```
admin@test.com  /  Admin123!
```

No user/admin split — anyone who signs in can perform every operation. This is a deliberate simplification to keep the focus on the data-access and API-consumer story.

## 💡 Key Files to Study

- `EczaneApi/Data/DbInit.cs` — the entire schema, all 26 SPs, and seed data in one idempotent script
- `EczaneApi/Controllers/*.cs` — Dapper + SP call pattern (`conn.QueryAsync<T>("sp_…", …, commandType: StoredProcedure)`)
- `EczaneMvc/Controllers/PdfController.cs` — QuestPDF fluent composition
- `EczaneMvc/Controllers/*Controller.cs` — HttpClient consumer pattern with search filtering
