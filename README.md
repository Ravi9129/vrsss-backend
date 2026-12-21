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
| `vrsss.Application` | `DTOs`, `Mappings`, `Services`, `Factories` and all `Interfaces` |
| `vrsss.Infrastructure` | `Repositories`, `Persistence` (database, migrations), `Security` (passwords, tokens) |
| `vrsss.Api` | Controllers, form models, access checks (`Filters`), error handling |

## Accounts

- People register at `POST /api/auth/register`. They can sign in only after an admin approves them.
- An admin can also create the account and choose its password. The user then sets their own at the first sign-in.
- An admin gives read, write and delete access per page. It is checked in the database on every request.
- Five wrong passwords lock the account for 15 minutes. A new password from an admin unlocks it at once.
- The access token lasts 15 minutes and is renewed with a refresh token that works once and lasts 7 days
  (`Jwt:ExpiryMinutes`, `Jwt:RefreshDays`).

## What visitors send

Everything goes to the database. Job applications are in `JobApplications`, their resume files in `Resumes`
and the contact form in `ContactEnquiries`. Include the database in your backups; no other folder holds data.

## Live server

Set these as environment variables: `ConnectionStrings__Default`, `Jwt__Key` (a random secret of at
least 32 characters), and for the first start `Seed__AdminEmail` and `Seed__AdminPassword`.
Allowed websites are listed under `Cors:Origins` in `appsettings.json`.

## Change the tables

```powershell
dotnet tool restore
dotnet ef migrations add NameOfChange -p vrsss.Infrastructure -s vrsss.Api -o Persistence/Migrations
```
