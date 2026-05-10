# queue-ticket-api

Basic REST API setup for the queue ticket system, built with .NET 10 and SQL Server.

## What is included

- SQL Server connection setup
- EF Core `QueueTicketDbContext`
- Basic queue tables: `QueueTickets` and `QueueCounters`
- Local CORS setup for Angular
- Health check endpoint for testing API and database connection

## Run locally

From the API project:

```bash
cd queue-ticket-api
docker compose up -d
```

Then run the API:

```bash
dotnet run --launch-profile local
```

The API runs at:

```text
http://localhost:3000
```

Quick checks:

```bash
curl http://localhost:3000/api
curl http://localhost:3000/api/health
```

## Database

SQL Server runs in Docker on port `1433`.

Connection string:

```text
Server=localhost,1433;Database=QueueTicketDb;User Id=sa;Password=QueueTicket_dev#2026;TrustServerCertificate=True;Encrypt=True;Connection Timeout=3
```

In development, the API creates the database and basic tables automatically when SQL Server is available.

## Environments

This project has 3 environments.

| Environment | API command | Config file | Use case |
| --- | --- | --- | --- |
| `local` | `dotnet run --launch-profile local` | `appsettings.Local.json` | Run on your machine with Docker SQL Server |
| `development` | `dotnet run --launch-profile development` | `appsettings.Development.json` | Shared/dev setup before production |
| `production` | `dotnet run --launch-profile production` | `appsettings.Production.json` | Real deployment |

Production should not keep the real database password in code. Set it with an environment variable when deploying:

```bash
ConnectionStrings__DefaultConnection="Server=YOUR_SERVER;Database=QueueTicketDb;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;Encrypt=True"
```
