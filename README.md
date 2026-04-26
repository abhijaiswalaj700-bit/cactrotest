# CactroTest - ReleaseCheck

A release checklist tool to help developers manage their release process.

## Tech Stack

- **Backend:** ASP.NET Core 8.0, Entity Framework Core, PostgreSQL
- **Frontend:** Angular 17, Angular Material

---

## Getting Started Locally

### Backend (cactro-api)

1. Navigate to the API folder:
```bash
   cd cactro-api
```

2. Update connection string in `appsettings.json`:
```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Port=5432;Database=CactroTest;Username=postgres;Password=yourpassword"
   }
```

3. Run migrations:
```bash
   dotnet ef database update
```

4. Start the API:
```bash
   dotnet run
```

API runs on `http://localhost:5000`

---

### Frontend (cactro-web)

1. Navigate to the web folder:
```bash
   cd cactro-web
```

2. Install dependencies:
```bash
   npm install
```

3. Update API URL in `src/environments/environment.development.ts`:
```typescript
   export const environment = {
     apiUrl: 'http://localhost:44386'
   };
```

4. Start the app:
```bash
   ng serve
```

App runs on `http://localhost:4200`

---

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/releases/ping` | Health check |
| GET | `/api/releases` | Get all releases |
| GET | `/api/releases/{id}` | Get release by ID |
| POST | `/api/releases` | Create new release |
| PUT | `/api/releases/{id}` | Update release + steps |
| DELETE | `/api/releases/{id}` | Delete release |

### POST `/api/releases` - Request Body
```json
{
  "name": "Version 1.0.0",
  "date": "2024-01-01",
  "additionalInfo": "First release"
}
```

### PUT `/api/releases/{id}` - Request Body
```json
{
  "name": "Version 1.0.0",
  "date": "2024-01-01",
  "additionalInfo": "Updated notes",
  "steps": [
    { "stepIndex": 0, "isCompleted": true },
    { "stepIndex": 1, "isCompleted": false }
  ]
}
```

---

## Database Schema

### Releases
| Column | Type | Description |
|--------|------|-------------|
| Id | int | Primary key |
| Name | varchar | Release name |
| Date | timestamp | Release date |
| AdditionalInfo | varchar | Optional notes |

### ReleaseSteps
| Column | Type | Description |
|--------|------|-------------|
| Id | int | Primary key |
| ReleaseId | int | Foreign key → Releases |
| StepIndex | int | Step position (0-7) |
| IsCompleted | boolean | Completion state |

### Steps (hardcoded, same for every release)
| Index | Step |
|-------|------|
| 0 | All relevant GitHub PRs merged |
| 1 | CHANGELOG.md updated |
| 2 | All tests passing |
| 3 | Release created on GitHub |
| 4 | Deployed to demo |
| 5 | Tested thoroughly in demo |
| 6 | Deployed to production |
| 7 | Stakeholders notified |
