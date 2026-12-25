# Task 5 — User Management Application

Full-stack web application for user registration, authentication, email verification, and user management.

## Tech Stack

- **Backend:** ASP.NET Core (.NET 10), Clean Architecture, MediatR (CQRS), FluentValidation, Dapper, DbUp, PostgreSQL, JWT Bearer, MailKit (async background email queue)
- **Frontend:** React 19, TypeScript, Vite, Tailwind CSS v4, shadcn/ui, React Router, Axios, React Hook Form + Zod, Sonner
- **Tests:** xUnit (unit & integration tests)

## Project Structure

```text
task5/
├── backend/
│   ├── src/
│   │   ├── Backend.Domain/
│   │   ├── Backend.Application/
│   │   ├── Backend.Infrastructure/
│   │   └── Backend.Api/
│   └── tests/
│       └── Backend.Tests/
├── frontend/
│   └── src/
│       ├── app/routes/
│       ├── components/ui/
│       ├── features/
│       │   ├── auth/
│       │   └── users/
│       ├── lib/
│       └── pages/
└── docker-compose.yml
```

## Local Setup

### 1. Database
```bash
docker compose up -d
```

### 2. Backend
Copy `backend/src/Backend.Api/appsettings.Development.example.json` to `appsettings.Development.json` and fill in your credentials, then run:
```bash
cd backend
dotnet run --project src/Backend.Api
```

### 3. Frontend
Copy `frontend/.env.example` to `frontend/.env`, then run:
```bash
cd frontend
npm install
npm run dev
```

### 4. Tests & Build
```bash
cd backend && dotnet test
cd frontend && npm run lint && npm run build
```
