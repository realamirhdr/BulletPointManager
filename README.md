# Bullet Point Manager

A full-stack application for storing and searching bullet points. The backend uses **PostgreSQL** full-text search (tsvector) for fast, ranked search, and the frontend is a **React** app with a simple search UI.

---

## Features

- **Search** – Full-text search over bullet point statements with prefix matching and relevance ranking
- **CRUD** – Create, read, update, and delete bullet points via REST API
- **Pagination** – Search and list endpoints support `page` and `pageSize`
- **CORS** – Backend configured for the Vite dev server origin (`http://localhost:5173`)

---

## Tech Stack

| Layer    | Stack |
|----------|--------|
| **Frontend** | React 19, TypeScript, Vite 7, Tailwind CSS 4, Axios |
| **Backend**  | ASP.NET Core 8, .NET 8 |
| **Database** | PostgreSQL (with full-text search via `tsvector` / GIN index) |
| **API**      | REST, Swagger/OpenAPI in development |

---

## Project Structure

```
BulletPointManager/
├── backend/                    # ASP.NET Core Web API
│   ├── Controllers/
│   │   └── BulletPointController.cs
│   ├── Migrations/
│   ├── BulletPoint.cs          # Entity
│   ├── BulletPointVM.cs        # View model
│   ├── BulletPointService.cs   # Search & CRUD logic
│   ├── IBulletPointService.cs
│   ├── AppDbContext.cs        # EF Core + PostgreSQL
│   ├── Program.cs
│   ├── appsettings.json       # Connection string, etc.
│   └── Dockerfile
├── frontend/
│   └── bullet-point-manager/   # React + Vite app
│       ├── src/
│       │   ├── App.tsx
│       │   ├── components/
│       │   │   ├── BulletPoint/
│       │   │   └── SearchInput/
│       │   └── hooks/
│       │       └── GetBulletPoints.tsx
│       ├── package.json
│       └── vite.config.ts
└── README.md
```

---

## Prerequisites

- **.NET 8 SDK** – [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Node.js** (v18+) and npm
- **PostgreSQL** (e.g. 14+) running locally or in Docker

---

## Setup

### 1. Database (PostgreSQL)

Create a database and user, for example:

```sql
CREATE DATABASE bulletpointdb;
CREATE USER youruser WITH PASSWORD 'yourpassword';
GRANT ALL PRIVILEGES ON DATABASE bulletpointdb TO youruser;
```

### 2. Backend

1. Open `backend/appsettings.json` and set the connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=bulletpointdb;Username=youruser;Password=yourpassword"
}
```

2. Restore, run migrations, and start the API:

```bash
cd backend
dotnet restore
dotnet ef database update
dotnet run --urls "http://localhost:8081"
```

- API: **http://localhost:8081**
- Swagger: **http://localhost:8081/swagger**

The frontend is configured to call `http://localhost:8081`. If you run the backend on a different port, either use `--urls "http://localhost:YOUR_PORT"` or change the base URL in the frontend (e.g. in `GetBulletPoints.tsx`).

### 3. Frontend

```bash
cd frontend/bullet-point-manager
npm install
npm run dev
```

- App: **http://localhost:5173**

---

## Running with Docker (Backend)

From the `backend` folder:

```bash
docker build -t bulletpoint-api .
docker run -p 8081:8080 -e ConnectionStrings__DefaultConnection="Host=host.docker.internal;Port=5432;Database=bulletpointdb;Username=youruser;Password=yourpassword" bulletpoint-api
```

Adjust the connection string if PostgreSQL runs in another container or host. The app listens on port 8080 inside the container; map it to 8081 so the frontend can use `http://localhost:8081`.

---

## API Overview

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET`  | `/api/BulletPoint/Search?q=&page=1&pageSize=10` | Search with optional query, pagination |
| `GET`  | `/api/BulletPoint/All` | Get all bullet points |
| `POST` | `/api/BulletPoint/Create` | Create (body: `{ "statement": "..." }`) |
| `PUT`  | `/api/BulletPoint/Update` | Update (body: `{ "id": 1, "statement": "..." }`) |
| `DELETE` | `/api/BulletPoint/Delete` | Delete (body: raw `id` number) |

Search uses PostgreSQL full-text search with prefix matching (`word:*`) and ranking; the `Statement` column is stored in a generated `tsvector` with a GIN index.

---

## Scripts

### Frontend (`frontend/bullet-point-manager`)

- `npm run dev` – Start Vite dev server
- `npm run build` – TypeScript build + Vite production build
- `npm run preview` – Preview production build
- `npm run lint` – Run ESLint

### Backend (`backend`)

- `dotnet run` – Run API (use `--urls "http://localhost:8081"` to match frontend)
- `dotnet ef database update` – Apply migrations

---

## License

Use and modify as you like (e.g. personal/learning). Add a license file if you plan to share or publish.
