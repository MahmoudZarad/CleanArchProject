# 🚀 Standard Clean Architecture API

This is a robust and scalable Web API built using **Clean Architecture** (Onion Architecture) principles. The goal of this project is to showcase professional software engineering patterns.

## 🏗️ Architectural Patterns
* **Clean Architecture:** Strict separation of concerns across Domain, Application, Infrastructure, and API layers.
* **CQRS Pattern:** Separation of Commands (Write) and Queries (Read) using the **MediatR** library.
* **Repository & Unit of Work:** Unified data access layer with transaction management.

## 🛠️ Tech Stack & Libraries
* **.NET 10 Core Web API**
* **Entity Framework Core** (SQL Server)
* **MediatR** (In-process messaging)
* **FluentValidation** (Centralized request validation)
* **AutoMapper** (Entity-to-DTO mapping)
* **Serilog** (Advanced structured logging)
* **xUnit & Moq** (Unit Testing for Business Logic)

## ⚡ Key Features
- [x] **Automatic Validation:** Pipeline behavior to validate requests before reaching handlers.
- [x] **Custom Middleware:** Global exception handling for consistent API responses.
- [x] **Unit Testing:** Comprehensive tests for Handlers with Mocked dependencies.

## 🚀 How to Run
1. Update connection string in `appsettings.json`.
2. Run `Update-Database` in Package Manager Console.
3. Hit `F5` and explore via **Swagger UI**.
