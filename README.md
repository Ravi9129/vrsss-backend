# VRSSS backend

.NET 10 API for the VRSSS website, with PostgreSQL.

## Run it

1. Have PostgreSQL 18 running on port 5432. On Windows it starts with the PC.
   The connection is in `vrsss.Api/appsettings.Development.json` and has no password, so `pg_hba.conf`
   needs this line above the others (then reload the server):

   ```
   host    all    postgres    127.0.0.1/32    trust
   ```

   The address has to be `127.0.0.1`: the rule does not cover `localhost`. If your server asks for a
   password instead, see "Use another PostgreSQL server".

2. Create the database, the tables and the first admin. Repeat this whenever there is a new migration.

   ```powershell
   dotnet tool restore
   dotnet ef database update -p vrsss.Api
   ```

   In Visual Studio: Tools > NuGet Package Manager > Package Manager Console, then `Update-Database`.

3. Start the API.

   ```powershell
   dotnet run --project vrsss.Api --launch-profile http
   ```

The API runs on http://localhost:5047/api. The first admin login is written at the top of
`vrsss.Api/Data/Seeding/AdminSeeder.cs`. Its password has to be changed at the first sign-in.

### Change a login in the database

Type the new email or password into the `Users` table in pgAdmin, or run:

```sql
UPDATE "Users" SET "Email" = 'you@example.com', "PasswordHash" = 'YourNewPassword1' WHERE "UserId" = 1;
```

The password works at once. The first sign-in replaces it with its hash, so it does not stay readable.

### Use another PostgreSQL server

For a server that needs a password, right-click `vrsss.Api` in Visual Studio, choose Manage User Secrets and
enter the connection there. It stays on this PC and is used instead of the one in `appsettings.Development.json`.

```json
{
  "ConnectionStrings:Default": "Host=localhost;Port=5432;Database=vrsss;Username=postgres;Password=YOUR_PASSWORD"
}
```

### See the tables in pgAdmin

PostgreSQL 18 > Databases > `vrsss` > Schemas > public > Tables. Choose Refresh after an update.

### Fill the dropdowns

No list is written in the code. A new database starts with empty lists: an admin adds locations, roles,
work modes, education levels, services and so on under Job masters on the website.

## Folders

Everything is in one project, `vrsss.Api`.

| Folder | Holds |
| --- | --- |
| `Controllers` | The API addresses. A controller only calls a service. |
| `DTOs` | What the website sends and receives, one folder per module |
| `Services` | The business rules |
| `Factories` | Build entities from DTOs |
| `Mappings` | Turn entities into DTOs |
| `Repositories` | Read and write the database |
| `Entities`, `Enums` | The database tables as classes |
| `Interfaces` | One interface for every service, repository, factory, seeder and security class, and for public forms |
| `Data` | `AppDbContext`, table settings (`Configurations`), `Migrations` and the first admin (`Seeding`) |
| `Security` | Password hashing and sign-in tokens |
| `Filters`, `Middleware` | Access check, bot check, error handling |
| `Extensions` | One `Add…` method per kind of class; `Program.cs` calls each of them |
| `Common` | Shared constants, response, errors and validation |

A request always goes the same way: controller, service, repository, database.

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
least 32 characters), and for the first database update `Seed__AdminEmail` and
`Seed__AdminPassword`. Never go live with the default password: it is in the code.
Run `dotnet ef database update -p vrsss.Api` with them set before starting a new version; the API does not change tables itself.
Allowed websites are listed under `Cors:Origins` in `appsettings.json`.

## Change the tables

```powershell
dotnet tool restore
dotnet ef migrations add NameOfChange -p vrsss.Api -o Data/Migrations
dotnet ef database update -p vrsss.Api
```
