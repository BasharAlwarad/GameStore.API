# GameStore.API

Teaching materials by Bashar Alwarad to teach ASP.NET API development.

Reach out on LinkedIn: [Bashar Alwarad](https://www.linkedin.com/in/bashar-alwarad-2a960b1b6/)

## Current branch: `feature/intro`

This branch introduces the first setup step for the course: starting a .NET 9 API in Visual Studio Code.

## How to navigate this project

This project is designed to evolve through Git branches. Each branch represents a new step in the learning journey and adds new concepts or improvements to the API.

Students should move through the branches in order to follow the course progression.

In every branch, read the `README.md` file first to see the latest instructions, goals, and updates for that stage.

## Getting started (ASP.NET 9)

### Prerequisites

- .NET 9 SDK installed
- Git installed
- Visual Studio Code installed

### Recommended VS Code extensions

- C# Dev Kit
- C#
- .NET Install Tool
- REST Client
- GitLens

### 1. Open the repository in VS Code

```bash
code .
```

If you do not have the `code` command available, open the folder from Visual Studio Code manually.

### 2. Create the starter project

```bash
dotnet new webapi --framework net9.0
```

This command creates the first ASP.NET Core API files in the current folder.

### 3. Restore and run the project

```bash
dotnet restore
dotnet run
```

### 4. What students should notice

- The branch name tells you which lesson you are reading.
- The README explains what changed in this step.
- Later branches will add API features, data access, validation, and clean architecture concepts.

### Next step for teachers

When this branch is ready, create the next branch for the first real API feature and update this README with the new lesson.
