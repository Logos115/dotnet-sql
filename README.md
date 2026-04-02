# Shared SQL Session Demo (.NET 7)

Tiny ASP.NET Core 7 minimal API sample that stores session in SQL Server via `Microsoft.Extensions.Caching.SqlServer`.

Goal: hit instance A, then instance B, and observe the same session-backed values (`counter`, `sessionGuid`) from one browser session.

## Prerequisites

- .NET 7 SDK
- SQL Server instance reachable by both app instances

## 1) Create database and session table

Create a database (example name: `SharedSqlSessionDemo`) and run:

- `scripts/create-session-table.sql`

Equivalent built-in command (optional) if `dotnet-sql-cache` is installed:

- `dotnet sql-cache create "<connection-string>" dbo SessionCache`

## 2) Configure each instance

Edit `src/SharedSqlSessionDemo.Web/appsettings.json`:

- `ConnectionStrings:SessionDb` -> same SQL Server DB for both instances.
- `InstanceName` -> different on each host (example: `Instance-A`, `Instance-B`).
- `DataProtection:KeyRingPath` -> shared path (UNC/file share) when running on different IIS servers, for example:
  - `\\\\fileserver\\aspnet-keys\\shared-sql-session-demo`

The shared Data Protection key ring is required across servers so the session cookie can be decrypted by both instances.

## 3) Run locally as two instances

From repo root (one-command option):

```powershell
.\run-two-instances.ps1
```

Or manually, in separate terminals:

```powershell
dotnet run --project .\src\SharedSqlSessionDemo.Web\SharedSqlSessionDemo.Web.csproj --urls "http://localhost:5001"
```

In a second terminal:

```powershell
dotnet run --project .\src\SharedSqlSessionDemo.Web\SharedSqlSessionDemo.Web.csproj --urls "http://localhost:5002"
```

Set a different `InstanceName` per terminal using environment variable:

```powershell
$env:InstanceName="Instance-A"; dotnet run --project .\src\SharedSqlSessionDemo.Web\SharedSqlSessionDemo.Web.csproj --urls "http://localhost:5001"
```

```powershell
$env:InstanceName="Instance-B"; dotnet run --project .\src\SharedSqlSessionDemo.Web\SharedSqlSessionDemo.Web.csproj --urls "http://localhost:5002"
```

## 4) Verify shared session behavior

From the same browser:

1. Open `http://localhost:5001/` (counter increments, GUID created).
2. Open `http://localhost:5002/` (same `sessionGuid`, continued counter).
3. Refresh either URL and verify counter continues across both.

Optional read-only endpoint:

- `GET /peek` returns current values without incrementing.

## One-command build check

```powershell
dotnet build .\SharedSqlSessionDemo.sln -warnaserror
```
