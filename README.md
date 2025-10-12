
# MusicoStore

MusicoStore is an e-commerce platform for selling music-related products such as microphones, DVDs, and instruments. The application provides a user-friendly interface for browsing, filtering, and purchasing products.

## Features

- Browse products with filtering by name, description, price, category, and manufacturer.
- User authentication (simple middleware with hard-coded access token).
- Logging middleware for all incoming requests.
- Customers can view their order history after logging in.
- Administrators can manage products, categories, and manufacturers.
- Database seeded with realistic data.
- RESTful Web API for all CRUD operations.
- Use-case and data model diagrams included in `Diagrams/`.
- Technical documentation and overview included below.

## Getting Started

### Prerequisites

- .NET 8 SDK or newer
- SQLite
- Git

### Setup

1. Clone the repository:
	```
	git clone https://git.example.com/OWNER/REPO.git
	```
2. Navigate to the project folder:
	```
	cd pv179-musicostore
	```
3. Build and run the WebAPI:
	```
	dotnet run --project WebAPI/MusicoStore.csproj
	```
4. The API will be available at `http://localhost:5000`.

### Database

- The database is set up and seeded automatically on first run.
- Configuration files: `WebAPI/appsettings.json`, `WebAPI/appsettings.Development.json`

## Project Structure

- `WebAPI/` - REST API and middleware
- `BusinessLayer/` - Business logic and DTOs
- `DataAccessLayer/` - Database models and configurations
- `DAL.SQLite.Migrations/` and `DAL.MSSQL.Migrations/` - Database migrations
- `Infrastructure/` - Unit of Work and repository pattern
- `Diagrams/` - ERD and use-case diagrams

## Technical Overview

- Data model:
    ![Entity Relationship Diagram](Diagrams/ERD.png)

- Use-case model:
    ![Use Case Diagram](Diagrams/UCD.png)

- The application uses layered architecture (WebAPI, BusinessLayer, DataAccessLayer).
- Authentication and logging are handled via custom middleware.
- Each team member contributed a database entity, seeded data, and CRUD endpoints.

## Team & Contribution

- Work is divided between Team Lead and members.
- Each member created an entity, seeded data, and implemented CRUD endpoints.
- All changes are committed to feature branches, merged via merge requests, and approved by at least one team member.
- Merge requests for Milestone 1 are merged into the `milestone-1` branch, then into `master` after teacher approval.

