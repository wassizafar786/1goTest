# Devices API

REST API for device management. .NET 9, ASP.NET Core Web API, EF Core, MySQL.

All documentation and user-facing text in this solution are in English.

## Architecture

Layered structure:

| Layer | Project | Responsibility |
|-------|---------|----------------|
| Domain | Devices.Domain | BaseEntity (audit fields), Device entity, DeviceState enum, domain exceptions |
| Application | Devices.Application | DTOs, repository contract, device service, validators, mapping |
| Infrastructure | Devices.Infrastructure | DbContext, MySQL, repository implementation |
| API | Devices.Api | Controllers, Swagger, exception middleware, health checks, logging |

### Business rules

- **CreatedAt** is set on create and is not updatable.
- **Name** and **Brand** are not updatable when the device is **InUse**.
- **InUse** devices cannot be deleted.
- Validation is enforced on the server; errors use RFC 7807 Problem Details.

## Prerequisites

- .NET 9 SDK
- Docker and Docker Compose (for running with containers)
- MySQL 8 (for local run without Docker)

## Setup

**Restore**

```bash
cd <repository-root>
dotnet restore
```

**Database**

MySQL 8 must be running. Create database and user:

```sql
CREATE DATABASE devices CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
CREATE USER 'devices_user'@'%' IDENTIFIED BY 'devices_password';
GRANT ALL PRIVILEGES ON devices.* TO 'devices_user'@'%';
FLUSH PRIVILEGES;
```

Set the connection string in `src/Devices.Api/appsettings.json` or `appsettings.Development.json` if needed.

**Migrations**

Apply migrations (MySQL running; stop API if you see file lock errors):

```bash
dotnet ef database update --project src/Devices.Infrastructure --startup-project src/Devices.Api
```

Create a new migration after model changes:

```bash
dotnet ef migrations add <MigrationName> --project src/Devices.Infrastructure --startup-project src/Devices.Api
```

Example:

```bash
dotnet ef migrations add AddBaseEntityAndSeedData --project src/Devices.Infrastructure --startup-project src/Devices.Api
```

Migrations also run automatically when the API starts.

## Run locally

```bash
dotnet run --project src/Devices.Api
```

Swagger: `https://localhost:<port>/swagger` (port from launchSettings or ASPNETCORE_URLS).

## Run with Docker

```bash
docker compose up --build
```

- API: http://localhost:8080  
- Swagger: http://localhost:8080/swagger  
- Health: http://localhost:8080/health  

API waits for MySQL to be healthy, then applies migrations. Data is stored in the `mysql_data` volume.

**Docker env vars**

| Variable | Default |
|----------|--------|
| `MYSQL_ROOT_PASSWORD` | `root_password` |
| `MYSQL_USER` | `devices_user` |
| `MYSQL_PASSWORD` | `devices_password` |

Override via `.env` or environment. Connection string is set by compose.

## Tests

```bash
dotnet test tests/Devices.Tests/Devices.Tests.csproj
```

Unit and integration tests use mocks (Moq); no database or Docker is required to run tests.

## API

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/devices` | Create device |
| GET | `/api/devices/{id}` | Get by ID |
| GET | `/api/devices` | List (`?brand=`, `?state=`, `?page=`, `?pageSize=`) |
| PUT | `/api/devices/{id}` | Full update |
| PATCH | `/api/devices/{id}` | JSON Patch |
| DELETE | `/api/devices/{id}` | Delete |

**Create**

```bash
curl -X POST http://localhost:8080/api/devices \
  -H "Content-Type: application/json" \
  -d '{"name":"Laptop X","brand":"Acme","state":0}'
```

`state`: 0 = Available, 1 = InUse, 2 = Inactive.

**List**

```bash
curl "http://localhost:8080/api/devices?brand=Acme&state=0&page=1&pageSize=10"
```

**Patch**

```bash
curl -X PATCH http://localhost:8080/api/devices/{id} \
  -H "Content-Type: application/json-patch+json" \
  -d '[{"op":"replace","path":"/state","value":1}]'
```

## Config

| Variable | Purpose |
|----------|---------|
| `ConnectionStrings__DefaultConnection` | MySQL connection string |
| `ASPNETCORE_ENVIRONMENT` | Development / Production |
| `ASPNETCORE_URLS` | Listen URLs |

## Errors

RFC 7807 Problem Details. Status codes: 400 (validation), 404 (not found), 409 (conflict), 500 (server error).
