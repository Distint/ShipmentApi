Shipment API

ASP.NET Core Web API for managing shipments demonstrating clean architecture, Entity Framework Core (SQLite), validation, pagination, persistence, Swagger docs, and automated testing.

------------------------------------------------------------

OVERVIEW

The Shipment API exposes endpoints to manage a simple shipment domain.

Core capabilities:

- Create shipments
- Retrieve shipments (paged and by ID)
- Update shipment details
- Delete shipments
- EF Core with relational DB (SQLite)
- Input validation and business rule enforcement
- Async/await usage throughout for I/O-bound operations
- Pagination on list endpoints (pageNumber/pageSize)
- Mapping between layers (Entity - DTO)
- Global error handling with consistent HTTP responses
- Swagger UI with documented endpoints
- Automated integration and unit tests
- Setup guide (this README)

------------------------------------------------------------

ARCHITECTURE

The solution follows Clean Architecture principles.

Project structure:

- ShipmentApi.Domain  
  Domain entities and enums. No dependencies on EF Core or ASP.NET.

- ShipmentApi.Application  
  DTOs, service interfaces, business rules, validation logic, and mapping.

- ShipmentApi.Infrastructure  
  Entity Framework Core DbContext and repository implementations.

- ShipmentApi.Api  
  ASP.NET Core Web API project. Hosts controllers, middleware, dependency injection, and Swagger configuration.

- ShipmentApi.Tests  
  Automated tests, including integration tests (HTTP-level) and unit tests for service-layer business logic.

Request flow:

Controller → Service → Repository → Database

Design principles:

- Controllers are intentionally thin and delegate logic to the application layer.
- Services enforce business rules and coordinate persistence.
- Repositories encapsulate data access concerns.
- DTOs define the external API contract and validation rules.
- EF Core is used with SQLite for local persistence.
- Migrations are applied automatically at startup for development convenience.

------------------------------------------------------------

TESTING

The solution includes both integration and unit tests.

Integration tests:
- Use WebApplicationFactory to host the API in memory.
- Execute real HTTP requests against the API.
- Validate end-to-end behavior, including routing, validation, persistence, and responses.

Covered scenarios include:
- Successful shipment creation (HTTP 201)
- Duplicate tracking number rejection (HTTP 409)
- Paged shipment retrieval with total count

Unit tests:
- Target the ShipmentService directly.
- Validate business rules in isolation using mocked repositories.
- Ensure invalid operations do not persist data.

All tests can be executed with:

dotnet test

------------------------------------------------------------

API DOCUMENTATION (SWAGGER)

Swagger UI is included and enabled in Development environments.

Swagger is available locally at:

http://localhost:5278/swagger

------------------------------------------------------------

RUNNING THE API LOCALLY

Prerequisites:

- .NET SDK 8.0

Steps:

1. Clone the repository:
   git clone https://github.com/Distint/ShipmentApi
   cd ShipmentApi

2. Restore dependencies:
   dotnet restore

3. Run the API:
   dotnet run --project ShipmentApi.Api OR
   dotnet run --project .\ShipmentApi.Api\ShipmentApi.Api.csproj --launch-profile http

------------------------------------------------------------

ENVIRONMENT CONFIGURATION

The API uses standard ASP.NET Core environments.

------------------------------------------------------------

VALIDATION AND ERROR HANDLING

Input validation is enforced using DTO validation and service-level rules.

Behavior:
- Invalid input returns HTTP 400 (Bad Request)
- Business conflicts (e.g., duplicate tracking numbers) return HTTP 409 (Conflict)
- Missing resources return HTTP 404 (Not Found)
- Unhandled errors return HTTP 500 with a generic message in non-development environments

------------------------------------------------------------
