# Biblioteca API

A library management REST API built as a software development learning project with ASP.NET Core and SQL Server.

## Technology stack

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat-square&logo=dotnet)
![C%23](https://img.shields.io/badge/C%23-backend-239120?style=flat-square)
![SQL Server](https://img.shields.io/badge/SQL%20Server-database-CC2927?style=flat-square)
![Swagger](https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?style=flat-square&logo=swagger&logoColor=black)

- ASP.NET Core Web API (.NET 9), Entity Framework Core and SQL Server
- ASP.NET Core Identity and JWT bearer authentication
- AutoMapper, DTOs and Swagger/OpenAPI

## Project areas

- Books and authors, including book–author relationships
- Comments and user management
- Authentication and authorization
- Database migrations and API controllers

## Run locally

Prerequisites: .NET 9 SDK and a SQL Server instance.

```bash
git clone https://github.com/VictorFDJ/biblioteca-api.git
cd biblioteca-api/HolaMundoWebApi
dotnet restore
```

Configure the `DefaultConnection` connection string and application authentication settings for your development environment. Keep passwords and signing keys out of source control; use environment variables or local development secrets.

```bash
dotnet ef database update
dotnet run
```

Install the matching EF Core CLI tool if it is not already available. Open the Swagger interface at the URL shown when running the app (typically `https://localhost:7299/swagger` when using the HTTPS launch profile). Swagger is configured in the application.

## Repository structure

- `Controllers/` — HTTP endpoints
- `DTOs/` — data transfer objects
- `Entidades/` — domain entities
- `Datos/` and `Migrations/` — persistence and schema evolution
- `Servicios/` and `Utilidades/` — supporting services and utilities

## About

Academic and personal practice project for building backend development skills. For more projects, visit [VictorFDJ on GitHub](https://github.com/VictorFDJ) or [LinkedIn](https://www.linkedin.com/in/victor-fernandez-15b043293/).
