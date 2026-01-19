# RctFeed API

## Overview
RctFeed API is a .NET 10 data feed management solution developed using the Standard Framework. This API provides a robust interface for managing various business entities such as customers, categories, manufacturers, product lines, and more.

## Technologies
- .NET 10
- C# 13.0
- ASP.NET Core Web API
- Entity Framework Core
- OData Protocol
- EFxceptions (for improved exception handling)
- Swagger/OpenAPI (for API documentation)

## Features
- RESTful API endpoints following standard HTTP protocols
- OData support for advanced querying (filter, sort, expand, select, orderby, top/skip, count)
- Comprehensive exception handling with detailed error responses
- Database operations for numerous business entities
- CORS support for cross-origin requests
- Swagger UI for API documentation and testing

## Project Structure
The solution follows a clean architecture with separation of concerns:

- **Brokers**: Data access and external service interaction
  - `DateTimeBroker`: Handles date/time operations
  - `LoggingBroker`: Manages application logging
  - `StorageBroker`: Manages database interactions

- **Services**:
  - **Foundations**: Core business logic for each entity
  - **Processing**: Complex processing operations
  - **Views**: View-specific service operations

## Entities
The API manages numerous business entities including:
- Customers & Customer Balances
- Categories & SubCategories
- Company Types & Categories
- Manufacturers
- People
- Product Lines
- and more

## Getting Started

### Prerequisites
- .NET 10 SDK
- SQL Server (or compatible database)
- Visual Studio 2026 or compatible IDE

### Installation
1. Clone the repository.
2. Configure the database connection string in `appsettings.json` and/or `appsettings.Development.json`.
3. Apply migrations and update the database (EF Core).
4. Build and run the application.

### Running
- Development: `dotnet run --project src/RctFeed.Api`
- Environment variables: set `ASPNETCORE_ENVIRONMENT=Development` for local development.

### API Documentation
- Swagger UI (Development): `https://localhost:5001/swagger` or `http://localhost:5000/swagger`
- OpenAPI JSON: `/swagger/v1/swagger.json`

## API Endpoints
Endpoints follow REST conventions:
- `GET /api/{entity}` — Retrieve all entities
- `GET /api/{entity}/{id}` — Retrieve a specific entity
- `POST /api/{entity}` — Create a new entity
- `PUT /api/{entity}/{id}` — Update an existing entity
- `DELETE /api/{entity}/{id}` — Delete an entity

### OData Examples
- Filter: `GET /odata/Categories?$filter=contains(Name,'Electronics')`
- Sort: `GET /odata/Categories?$orderby=Name desc`
- Select: `GET /odata/Categories?$select=Id,Name`
- Expand: `GET /odata/Categories?$expand=SubCategories`
- Pagination: `GET /odata/Categories?$top=20&$skip=40`
- Count: `GET /odata/Categories?$count=true`

## Development Guidelines
- Follow the Standard Framework development patterns.
- Ensure all services have robust exception handling (EFxceptions).
- Use the broker pattern for external dependencies.
- Maintain separation between foundational and processing services.
- Add unit and integration tests for services and controllers.
- Keep Swagger/OpenAPI docs up-to-date.

## License
Copyright (c) Alan Michas.
Licensed under the MIT License.