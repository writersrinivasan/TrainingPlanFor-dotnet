# GenAI Training for .NET Developers

Enterprise-ready interactive training web app scaffold for `.NET` and GenAI curriculum delivery.

## Repository structure
- `src/backend/GenAITrainer.Api` - .NET 10 Web API for curriculum, prompt lab, progress, and capstone services
- `src/frontend` - React + TypeScript SPA with dashboard, module library, prompt lab, capstone workspace, and admin pages
- `.gitignore` - workspace ignore rules for .NET and Node
- `dotnet-training.sln` - solution file referencing the backend project

## Quick start
### 1. Backend
```bash
cd src/backend/GenAITrainer.Api
dotnet restore
dotnet run --urls http://localhost:5235
```

### 2. Frontend
```bash
cd src/frontend
npm install --legacy-peer-deps
npm run dev
```

Then open the application at `http://localhost:4173`.

## Development details
- Backend target framework: `net10.0`
- Frontend tooling: Vite, React, React Router
- API proxy configured in `src/frontend/vite.config.ts` to forward `/api` requests to `http://localhost:5235`

## Features included
- curriculum module service with 11 training modules
- prompt lab with reusable prompt templates
- progress tracking API
- capstone project workspace
- admin panel placeholders for governance and analytics
- initial enterprise documentation and repo scaffold

## Deployment and extension
- Add persistent storage by replacing the in-memory repository in `src/backend/GenAITrainer.Api/Data/InMemoryTrainingRepository.cs`
- Add auth using Azure AD B2C, Auth0, or IdentityServer in backend services
- Integrate OpenAI / Azure OpenAI calls in backend prompt execution endpoints
- Expand the frontend with module lesson pages, assessments, and team analytics

## Notes
- The current backend is scaffolded with in-memory data for rapid prototyping.
- The frontend includes a basic prompt execution demo and static module content.

## Contribution
1. Clone the repo
2. Install backend and frontend dependencies
3. Run backend and frontend locally
4. Extend the training modules and product lifecycle simulation
