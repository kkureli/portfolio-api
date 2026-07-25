# FinShark

FinShark is a full-stack app that helps investors manage stock data, comments, and portfolios without the noise of short-term market chatter.

![FinShark homepage](./homepage.png)

## Tech stack

| Layer | Technologies |
| --- | --- |
| Backend | ASP.NET Core 8, Entity Framework Core, SQL Server, ASP.NET Identity, JWT |
| Frontend | React 18, TypeScript, Tailwind CSS, Axios, React Router |

## Project structure

```
FinShark/
├── api/          # ASP.NET Core Web API
├── frontend/     # React client
└── FinShark.sln
```

## Features

- User registration / login (JWT)
- Stock CRUD with filtering, sorting, and pagination
- Stock comments
- Add / remove stocks from a user portfolio

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js](https://nodejs.org/) (LTS)
- SQL Server (local or Docker)

SQL Server with Docker:

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YourStrong@Passw0rd" \
  -p 1433:1433 --name finshark-sql \
  -d mcr.microsoft.com/mssql/server:2022-latest
```

## Configuration

### API

Set the connection string in `api/appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=FinShark;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True"
  }
}
```

Configure JWT settings (`Issuer`, `Audience`, `SigningKey`) in `api/appsettings.json`.

### Frontend

Update the API base URL in the frontend env / axios config if needed. Default API address: `http://localhost:5247`

## Getting started

### 1. Database

```bash
cd api
dotnet ef database update
```

### 2. API

```bash
cd api
dotnet run
```

- API: http://localhost:5247
- Swagger: http://localhost:5247/swagger

### 3. Frontend

```bash
cd frontend
npm install
npm start
```

The app usually opens at http://localhost:3000.

## API overview

| Resource | Endpoint | Description |
| --- | --- | --- |
| Account | `POST /api/account/register` | Register |
| Account | `POST /api/account/login` | Login (JWT) |
| Stock | `GET /api/stock` | List (filter / sort / pagination) |
| Stock | `GET /api/stock/{id}` | Get by id |
| Stock | `POST /api/stock` | Create |
| Stock | `PUT /api/stock/{id}` | Update |
| Stock | `DELETE /api/stock/{id}` | Delete |
| Comment | `GET/POST /api/comment` | List / create comments |
| Comment | `GET/PUT/DELETE /api/comment` | Get / update / delete comment |
| Portfolio | `GET /api/portfolio` | Get portfolio |
| Portfolio | `POST /api/portfolio/{stockId}` | Add to portfolio |
| Portfolio | `DELETE /api/portfolio/{stockId}` | Remove from portfolio |

### Stock query parameters

For `GET /api/stock`:

| Parameter | Type | Description |
| --- | --- | --- |
| `symbol` | string | Filter by symbol |
| `companyName` | string | Filter by company name |
| `sortBy` | enum | `Symbol`, `CompanyName`, `Purchase`, `LastDiv`, `Industry`, `MarketCap` |
| `isDescending` | bool | Descending sort (default: `false`) |
| `pageNumber` | int | Page number (default: `1`) |
| `pageSize` | int | Page size (default: `5`) |

Example:

```
GET /api/stock?symbol=AAPL&sortBy=MarketCap&isDescending=true&pageNumber=1&pageSize=10
```

For protected endpoints, use **Authorize** in Swagger with `Bearer <token>`.

## API architecture

```
Controllers → Repository / Service → EF Core → SQL Server
```

- **DTOs + Mappers** keep the API contract separate from entities
- **Interfaces** abstract repositories and the token service
- **Identity + JWT** handle authentication and authorization

## License

This repository is intended for learning / personal projects.
