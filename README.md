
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

## Changes in Milestone 2

Since Milestone 1, we added:
- Business layer services for all entities with DTOs and mappers
- Full CRUD controllers in WebAPI with response wrapper
- xUnit tests covering all services
- Database audit logging
- Graylog + OpenSearch logging infrastructure via Docker Compose
- GitLab CI/CD pipeline
- Transaction management and soft delete pattern across services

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
- `BusinessLayer/` - Business logic, services, DTOs, and mappers
- `DataAccessLayer/` - Database models and configurations
- `DAL.SQLite.Migrations/` and `DAL.MSSQL.Migrations/` - Database migrations
- `Infrastructure/` - Unit of Work and repository pattern
- `Tests/` - xUnit test suites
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
- For Milestone 2, added business layer services, comprehensive tests, and logging infrastructure.

## Docker environment (Graylog + OpenSearch)

To enable centralized logging and auditing, the project includes a `docker-compose.yml`
file located in the `/docker` folder.

### Services included
- **MongoDB** – configuration database for Graylog
- **OpenSearch** – log storage backend
- **Graylog** – log management UI

### Starting the environment
`cp .env.example .env`

Then you need to set up enviroment variables. OpenSearch password, Graylog Sha Password and Password sercret.


Pinky promise you are not a hacker, then with password REDACTED, you can do this to get GRAYLOG_PASSWORD_SHA:

Linux:
`echo -n REDACTED | sha256sum`

And it will give you something like this: `240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9`

You can than copy this value into the .env file.

For GRAYLOG_PASSWORD_SECRET you can just do something like this:
`dotnetIsGreat123LetsGo`

OpenSearch password can be almost anything, but has to follow some rules, capital, digit etc.
It can look something like this if you get everyhing right: `secretForOpenSearch1*`

Then just do this:

`cd docker
docker compose up -d`

Don't forget, that you need to set up inputs in Graylog in order to see logs and do some visualizations in dashboard, you can do that in System -> Inputs -> Select and Launch new input -> then Start the input.

You can open Graylog UI by going to the address `localhost:9000`

Then for example, if you would have used the values I wrote above (which you surely didn't because it would be bad in production!) you can login by typing `username: admin` and `password: REDACTED`

Then you can configure inputs in Graylog, relax and watch your logs. If you want you can even create nice dashboards.

![Create Gelft UDP input, in System - Inputs](image.png)
Create Gelft UDP input, in System - Inputs


![Set-up/Run the input](image-1.png)
Set-up/Run the input

![Logs stream](image-2.png)
Logs stream