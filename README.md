# BlazorShop — Wiki

## Overview

BlazorShop is a Blazor-based e-shop solution split into a customer-facing storefront (`Blazor.Eshop`) and an administration app (`Blazor.Shop.Admin`), backed by a shared service/business layer and pluggable data providers for multiple databases.

## Solution Structure

| Project | Purpose |
|---|---|
| `Blazor.Eshop` | Customer storefront (Blazor web app) |
| `Blazor.Shop.Admin` | Admin/backoffice application |
| `Blazor.Shop.Services` | Business logic & service interfaces |
| `Blazor.Shop.Model` | Domain models |
| `Blazor.Shop.Model.Db` | Database entity models |
| `Blazor.Shop.Model.Identity` | Identity/auth models |
| `Blazor.Shop.Data.SqlServer` | SQL Server data access |
| `Blazor.Shop.Data.MySql` | MySQL data access |
| `Blazor.Shop.Data.PostgreSql` | PostgreSQL data access |
| `Blazor.Shop.Data.Oracle` | Oracle data access |
| `Blazor.Shop.Register` | DI registration helpers |
| `Blazor.Shop.BusinessLogic.Test` | Business logic tests |
| `Blazor.Shop.UI.Test` | UI/admin tests |

## Architecture

- Layered architecture: UI → Services → Data providers → Database.
- Data access is abstracted behind pluggable provider projects, allowing the same service layer to target SQL Server, MySQL, PostgreSQL, or Oracle.
- Shared models live in `Blazor.Shop.Model` / `Blazor.Shop.Model.Db`; identity in `Blazor.Shop.Model.Identity`.
- Localization via `.resx` resource files (e.g. `Messages.resx`, `Messages.de.resx`, `Messages.en.resx`, `Messages.sk.resx`).

## Key Features

- Multi-database support (SQL Server, MySQL, PostgreSQL, Oracle) with seed scripts (`InsertInitialData*.sql`).
- Internationalization (German, English, Slovak, default).
- Admin seed data scripts per database engine.
- Port of PrestaShop into .Net Core
- Compatible with PrestaShop 9.x
- Will contain data migration from and to PrestaShop

## Building

- Open `BlazorShop.sln` in Visual Studio 2026 (or compatible).
- Restore NuGet packages, build solution.
- Configure connection string in `appsettings.json` / `appsettings.Development.json` for the chosen data provider.
- Run seed scripts from `Blazor.Shop.Admin` for the target database.

## Testing

- `Blazor.Shop.BusinessLogic.Test` — unit tests for business logic.
- `Blazor.Shop.UI.Test` — UI/admin tests.

## Project Layout

```
BlazorShop/
├── Blazor.Eshop/            # Storefront
├── Blazor.Shop.Admin/       # Admin app + seed SQL
├── Blazor.Shop.Services/    # Services + interfaces
├── Blazor.Shop.Model/       # Domain models
├── Blazor.Shop.Model.Db/    # DB entities
├── Blazor.Shop.Model.Identity/
├── Blazor.Shop.Data.*/      # DB providers
├── Blazor.Shop.Register/    # DI registration
├── Blazor.Shop.*.Test/      # Tests
└── BlazorShop.sln
```

