# NextMove API

`NextMove` is a URL shortener service built with `.NET 8 Web API`, `Entity Framework Core`, and `SQL Server`.

## Assignment Alignment Checklist

- [x] `.NET Web API` implementation
- [x] `SQL Server` + `Entity Framework Core`
- [x] URL shortening with collision handling
- [x] Custom alias support with validation and reserved words
- [x] Redirect endpoint with expiration/inactive handling
- [x] Analytics endpoints (`stats`, `clicks`)
- [x] JWT login/authentication
- [x] User ownership enforcement for URL management/analytics
- [x] Seeded test users for login
- [x] Dockerfile + docker-compose (API + database)
- [x] Postman collection included
- [x] README setup and usage instructions

## Features

- JWT authentication (`POST /api/v1/auth/login`)
- URL management (create/list/get/update/delete)
- Public redirect endpoint (`GET /{shortCode}`)
- Click analytics (stats + click history)
- Validation rules for URL and custom alias
- Dockerized API + SQL Server

## Tech Stack

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- BCrypt password hashing
- Swagger (OpenAPI)
- Docker / Docker Compose

## Project Structure

- `NextMoveApi/` - API project
- `NextMoveApi/Controllers` - API endpoints
- `NextMoveApi/Services` - business logic
- `NextMoveApi/Data` - EF context + DB seeding
- `NextMoveApi/NextMoveAPI.postman_collection.json` - Postman collection

## Prerequisites

- .NET 8 SDK
- Docker Desktop (for containerized run)
- SQL Server (if running without Docker)

## Configuration

Main config file: `NextMoveApi/appsettings.json`

JWT config includes:

- `Jwt:Issuer`
- `Jwt:Audience`
- `Jwt:Key`
- `Jwt:ExpiresInMinutes`

Connection string key:

- `ConnectionStrings:DefaultConnection`

Default JWT expiration configured in `appsettings.json`:

- `Jwt:ExpiresInMinutes = 60`

## Run with Docker (recommended)

From repository root:

```bash
docker compose -f NextMoveApi/docker-compose.yml up --build -d
```

API will be available at:

- `http://localhost:5000`
- Swagger: `http://localhost:5000/swagger`

## Run locally (without Docker)

From repository root:

```bash
dotnet restore NextMoveApi/NextMoveApi.csproj
dotnet run --project NextMoveApi/NextMoveApi.csproj
```

Default local URL (launch profile):

- `http://localhost:5201`

Swagger:

- `http://localhost:5201/swagger`

## Database Seeding (Test Users)

On startup, app seeds required test users in an idempotent way (it inserts missing users if they do not exist).

Seeded users:

- `marketer1` / `Password@123`
- `creator1` / `Password@123`
- `analyst1` / `Password@123`

## API Endpoints

### Authentication

- `POST /api/v1/auth/login`

### URL Management (Authenticated)

- `POST /api/v1/urls`
- `GET /api/v1/urls`
- `GET /api/v1/urls/{shortCode}`
- `PUT /api/v1/urls/{shortCode}`
- `DELETE /api/v1/urls/{shortCode}`

### Analytics (Authenticated)

- `GET /api/v1/urls/{shortCode}/stats`
- `GET /api/v1/urls/{shortCode}/clicks`

### Redirect (Public)

- `GET /{shortCode}`

## Redirect Behavior and HTTP Status Codes

- Valid short URL: `302 Found` redirect to original URL
- Expired short URL: `410 Gone`
- Disabled/inactive short URL: `404 Not Found`
- Unknown short URL: `404 Not Found`

## Validation and Business Rules

- `originalUrl` is required
- `originalUrl` max length: `2048`
- `originalUrl` must be valid `http/https`
- Prevents redirect loops (cannot shorten own base URL)
- `customAlias` (if provided):
  - length `3-50`
  - allowed chars: alphanumeric, `-`, `_`
  - reserved words are blocked (`api`, `admin`, `health`, `swagger`, etc.)
  - normalized and checked for uniqueness
- Ownership enforcement:
  - users can only read/update/delete their own links
  - users can only access analytics for their own links

## Response Envelope

All API responses use a consistent envelope:

- `success` (bool)
- `data` (object/null)
- `errors` (array/null)

## Postman Collection

Import:

- `NextMoveApi/NextMoveAPI.postman_collection.json`

Defaults included:

- `baseUrl = http://localhost:5201` (local run)
- Login uses seeded user credentials
- Token is automatically stored in collection variable `token`

For Docker Compose testing, set:

- `baseUrl = http://localhost:5000`

Recommended execution order:

1. `Authentication/Login`
2. `UrlManagement/CreateShortUrl`
3. `UrlManagement/GetUrls` / `GetSingleUrl`
4. `Redirect Testing/Redirect`
5. `Analytics/Stats` and `Analytics/Clicks`

## Deliverables

- Source code: this repository
- Documentation: `README.md`
- API testing: `NextMoveApi/NextMoveAPI.postman_collection.json`
- Deployment: `NextMoveApi/Dockerfile` and `NextMoveApi/docker-compose.yml`

## Notes

- This project currently uses SQL Server in `docker-compose.yml`.
- If running with Docker, API port is mapped as `5000:8080`.

Useful Docker reset commands:

```bash
docker compose -f NextMoveApi/docker-compose.yml down -v
docker compose -f NextMoveApi/docker-compose.yml up --build --force-recreate -d
```
