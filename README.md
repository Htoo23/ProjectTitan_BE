# Project Titan Backend

This repository contains a **clean architecture** implementation of the backend for **Project Titan**, an enterprise inventory management system.  The system is designed around **modularity**, **scalability**, and **maintainability** using .NET 8 and ASP.NET Core Web API.  Although this code cannot be compiled inside this environment (the .NET SDK is not available here), the folder structure and source files follow established patterns and are ready to be opened in your local development environment with the .NET 8 SDK installed.

## Structure

```
project_titan_backend/
├── ProjectTitan.sln               # Visual Studio solution file
└── src
    ├── ProjectTitan.Domain        # Domain layer: entities and core models
    ├── ProjectTitan.Application   # Application layer: services, DTOs and contracts
    ├── ProjectTitan.Infrastructure# Infrastructure layer: EF Core context and service implementations
    └── ProjectTitan.Api           # Presentation layer: ASP.NET Core Web API
```

### Domain Layer

The **Domain** project contains plain C# classes that model the core business concepts of the inventory system (e.g., users, roles, products, categories, inventory records).  There are no direct dependencies on external libraries or frameworks in this layer.

### Application Layer

The **Application** project defines contracts and data transfer objects (DTOs) for interacting with the system.  It declares interfaces for user and product services, along with request/response models.  Business logic (such as validating input or orchestrating changes) would live here.

### Infrastructure Layer

The **Infrastructure** project provides concrete implementations for persistence (using Entity Framework Core with PostgreSQL), caching (via Redis), and authentication (JWT token generation).  It depends on both the **Domain** and **Application** layers.

### API Layer

The **Api** project exposes RESTful endpoints using ASP.NET Core Web API.  It wires up dependency injection, authentication, authorization and routing.  Controllers in this layer translate HTTP requests into calls to services defined in the **Application** layer.

## How to use

To run this backend on your own machine:

1. Ensure [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) is installed.
2. Clone this repository and navigate into the `project_titan_backend` directory.
3. Restore NuGet packages and build:

   ```bash
   dotnet build ProjectTitan.sln
   ```

4. Update the connection strings for PostgreSQL and Redis in `src/ProjectTitan.Api/appsettings.json`.
5. Run database migrations (if using EF Core migrations) and start the API:

   ```bash
   dotnet run --project src/ProjectTitan.Api/ProjectTitan.Api.csproj
   ```

The API will start listening on the configured URL (by default `https://localhost:5001`).  Swagger UI will be available at `/swagger` when running locally.
