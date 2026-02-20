# Fleet Management System
> **Academic Project Notice**  
> This repository contains an academic project developed for educational purposes

A layered **.NET 8** console application that simulates fleet and logistics management, including vehicle lifecycle tracking, driver assignments, and order handling.

The project focuses on domain modeling and extensible service design rather than UI.

---

## 1. Purpose of the project

The goal of this project was to:

* Practice domain-driven modeling in C#
* Implement inheritance with EF Core (TPH)
* Design a reusable generic service layer
* Enforce business rules through domain logic
* Validate logic using automated tests

---

## 2. Author and Project Contribution

**Klaudia Woch** – sole author responsible for all stages of the project, including:

* Designing the layered architecture (Domain, DAL, Services, Console UI)

* Implementing domain entities and business rules (vehicle inheritance, assignment logic, wear rate calculations)

* Configuring Entity Framework Core (relationships, DbContext)

* Developing a reusable generic CrudService<T> and specialized services

* Writing unit tests (xUnit) for domain logic and assignment constraints

* Preparing seed data and project documentation

---

## Tech Stack

* .NET 8
* C# 12
* Entity Framework Core (SQL Server / LocalDB)
* xUnit
* Microsoft.Extensions.DependencyInjection

---


## 3. Architecture Overview

The solution follows a layered architecture:

```
Fleet.Abstractions   -> Interfaces and shared contracts
Fleet.ConsoleApp     -> Entry point (UI layer)
Fleet.DAL            -> EF Core, DbContext, entity configurations
Fleet.Logic          -> Domain extensions (filtering, sorting, analytics)
Fleet.Model          -> Domain entities and business rules
Fleet.Services       -> Application services (generic and specialized)
Fleet.Tests          -> Unit tests (xUnit)
```

Key architectural decisions:

* Clear separation between domain logic (Fleet.Model), persistence (Fleet.DAL), and application services (Fleet.Services)
* Use of a generic `CrudService<T>` to centralize common CRUD operations and reduce repetition
* Specialized services (e.g., DriverService) extending base functionality with additional query logic
* Business rules implemented directly inside domain entities (e.g., Order.AssignOrder, Driver.AssignVehicle, vehicle-specific wear rate calculations)

---

## Testing

The project includes unit tests written using **xUnit**.

Tests cover:

* Wear rate calculations
* Assignment constraints
* State transitions
* Validation of domain rules

The goal was to ensure that business logic works independently of the database layer.

---

## How to Run the Project

### Requirements

* .NET 8 SDK
* SQL Server (LocalDB supported)

### Setup

```
git clone https://github.com/klaudiawoch/fleet-management-system.git
dotnet run --project Fleet.ConsoleApp
```

On first run, the database is automatically created and seeded.

> **Development Notes**  
> The repository includes a standard `.gitignore` file for .NET / Visual Studio projects.
> Build artifacts (`bin/`, `obj/`), IDE settings (`.vs/`, `*.user`), and other temporary files are excluded from version control.


---

## Future Improvements

* Replace console UI with Web API
* Introduce FluentValidation
* Introduce domain events
* Add Docker support


