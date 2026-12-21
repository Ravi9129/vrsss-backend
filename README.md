# VRSSS backend

.NET 10 API for the VRSSS website, with PostgreSQL.

## Run it

1. Start the project's own local database (after every PC restart). It needs PostgreSQL 18
   installed, uses port 5433, has no password and can be reached from this PC only.

   ```powershell
   .\start-db.cmd
   ```

2. Start the API. It creates the database, tables, cities and first admin by itself.

   ```powershell
   dotnet run --project vrsss.Api --launch-profile http
   ```

The API runs on http://localhost:5047/api. The first admin login is under `Seed` in
`vrsss.Api/appsettings.Development.json` and works on a development machine only.

## Layers

| Project | Holds |
| --- | --- |
| `vrsss.Domain` | Entities and enums |
| `vrsss.Application` | `DTOs`, `Services`, `Factories` and all `Interfaces` |
| `vrsss.Infrastructure` | `Repositories`, database, migrations, tokens, resume storage |
| `vrsss.Api` | Controllers, access checks, error handling |

## Live server

Set these as environment variables: `ConnectionStrings__Default`, `Jwt__Key` (a random secret of at
least 32 characters), and for the first start `Seed__AdminEmail` and `Seed__AdminPassword`.
Allowed websites are listed under `Cors:Origins` in `appsettings.json`.

## Change the tables

```powershell
dotnet tool restore
dotnet ef migrations add NameOfChange -p vrsss.Infrastructure -s vrsss.Api -o Persistence/Migrations
```
