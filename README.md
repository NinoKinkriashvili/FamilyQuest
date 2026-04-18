# FamQuest API

FamQuest is a family task and quiz management backend built with ASP.NET Core.  
It allows parents to assign tasks to children, review completed work, and create quizzes to support learning and reward achievements.

## Architecture

The project is built using **Clean Architecture**, separating responsibilities into layers:

- **API Layer** – Controllers, Middleware, Request handling
- **Application Layer** – Business logic, Services, DTOs, Validation
- **Domain Layer** – Core entities and business rules
- **Infrastructure Layer** – Database, Repositories, Entity Framework

Key principles:

- Separation of concerns
- Dependency Injection
- Repository pattern
- Service layer
- Scalable and maintainable structure

## Features

- Quest (task) management
- Quiz creation and submission
- Role-based behavior (Parent / Child)
- Score calculation and reward logic
- Input validation using FluentValidation
- Database migrations with Entity Framework
- Health check endpoint
- Swagger API documentation

## Tech Stack

- ASP.NET Core Web API
- C#
- Entity Framework Core
- SQL Server
- FluentValidation
- Mapster
- Swagger / OpenAPI
- Clean Architecture

## Author

Nino Kinkriashvili  
Backend Developer
