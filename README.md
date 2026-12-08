# Basic Project

A small ASP.NET Core Razor Pages application and REST API backed by SQL Server. The API uses ADO.NET stored procedures and a repository layer.

## Requirements

- .NET 10 SDK
- SQL Server or SQL Server LocalDB

## Database setup

Create the `BaseDB` database, then run [`query.sql`](query.sql) against it. The script creates the `BaseClass` table and the `CreateBase` and `GetAll` stored procedures.

The development connection string is configured in `API/appsettings.json` for SQL Server LocalDB with Windows authentication. To use another database or credentials, set the `ConnectionStrings__DefaultConnection` environment variable rather than committing credentials.

## Run locally

Start the API from the repository root:

```powershell
dotnet run --project API/API.csproj
```

In a second terminal, start the web application:

```powershell
dotnet run --project UI/UI.csproj
```

The API listens on `https://localhost:5001` and the web application on `https://localhost:5003`. The UI's API endpoint is configurable with the `BaseAPIUrl` setting or `BaseAPIUrl` environment variable.

Swagger is available at `https://localhost:5001/swagger` in Development.

## Build

```powershell
dotnet build BasicProject.sln
```
