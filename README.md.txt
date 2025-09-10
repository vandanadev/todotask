# ✅ ToDo Application

## 📌 Project Overview
The application allows users to:

- Create tasks with **title** and **description**
- Toggle task status between **Pending** and **Completed**
- Retrieve all tasks via **GraphQL query**
- Persist tasks in a **SQLite database**
- Run both backend and frontend in **Docker containers**

---

## 🛠️ Tech Stack

### Backend
- **ASP.NET Core 8**
- ASP.NET Core + HotChocolate GraphQL API  
- EF Core **Code-First approach** with SQLite  

### Frontend
- **React (TypeScript)**
- **Relay GraphQL Client**
- **Adobe React Spectrum UI components**

### Deployment
- **Docker (multi-stage builds)**
- **Docker Compose**

---


## ⚙️ Features Implemented

### GraphQL Schema
- **Task type** → `id`, `title`, `description`, `status`

**Query**
- `allTasks`

**Mutations**
- `CREATE_TASK`
- `TOGGLE_STATUS`
- `UPDATE_TASK`

**Subscription**
- `onTaskUpdated` for real-time updates

### Backend
- ASP.NET Core + HotChocolate GraphQL API  
- EF Core with SQLite for persistence  
- Auto migration on startup  

### Frontend
- Add task form  
- Toggle task status  
- Task list view  
- Real-time updates via GraphQL subscription  
- Styled with Adobe React Spectrum  

### Dockerization
- Backend and frontend combined in a single container  
- React build served from backend `wwwroot`  
- SQLite database persisted in Docker volume  
- `docker-compose.yml` provided for orchestration  

---


## ⚙️ Setup Instructions

### 🔹 Local Development


#### Backend
```bash
cd ToDo.Api
dotnet restore
dotnet ef database update
dotnet run
: Runs backend at: http://localhost:8080/graphql

Frontend
bash
Copy code
cd todo-frontend
npm install --legacy-peer-deps
npm start
: Runs frontend at: http://localhost:8080


🔹 Docker Deployment

- The provided multi-stage Dockerfile builds both backend and frontend into a single container.
The React app is served from the backend via wwwroot.

Build Backend & Frontend Image
docker build -t todo-list:dev .

Run Container
docker run -d -p 8080:8080 --name todo-list todo-list:dev

Services:
Backend API: http://localhost:8080/graphql
Frontend UI: http://localhost:8080


---
Services

Frontend + Backend (combined): http://localhost:8080
GraphQL API: http://localhost:8080/graphql
Database: SQLite persisted in todo-data volume


📂 Project Structure
.
├── ToDo.Api/                 # ASP.NET Core Backend
│   ├── Controllers/
│   ├── Data/
│   ├── GraphQL/
│   ├── Models/
│   ├── Services/
│   ├── Program.cs
│   ├── Dockerfile
│   └── ...
│
├── todo-frontend/            # React Frontend
│   ├── src/
│   │   ├── Component/
│   │   ├── Relay/
│   │   ├── App.tsx
│   │   └── index.tsx
│   ├── package.json
│   └── ...
│
├── docker-compose.yml
└── README.md



🖥️ Frontend Usage

Open http://localhost:8080 in your browser

Add tasks using the form
Toggle task status between Pending and Completed
Updates reflect instantly via GraphQL subscription


AI Tools & Productivity Approach

ChatGPT (GPT-5) → Assisted in generating boilerplate code for GraphQL queries/mutations, Dockerfiles, and frontend components.
VS Code + Extensions → For TypeScript, React, and GraphQL development, with live debugging support.
