# MusicoStore

MusicoStore is an e-commerce platform for selling music-related products such as microphones, DVDs, and instruments. The application provides a user-friendly interface for browsing, filtering, and purchasing products.

## Features

- Browse products with filtering by name, description, price, category, and manufacturer
- **Unified search** across products, categories, and manufacturers with AJAX dropdown
- **Pagination** for product listings
- User authentication with ASP.NET Core Identity
- **Shopping cart** with session management and gift card support
- **Order management** with payment status tracking
- Customers can view their order history after logging in
- **Admin panel** for managing products, orders, manufacturers, gift cards, and users
- **Gift card system** with coupon codes and validity dates
- Database seeded with realistic data using Bogus
- RESTful Web API for all CRUD operations
- **Caching** for frequently accessed data (10-minute refresh)
- **Audit logging** for product changes
- Request logging with Graylog integration
- Use-case and data model diagrams included in `Diagrams/`

## Changes in Milestone 2

Since Milestone 1, we added:
- Business layer services for all entities with DTOs and mappers
- Full CRUD controllers in WebAPI with response wrapper
- xUnit tests covering all services
- Database audit logging
- Graylog + OpenSearch logging infrastructure via Docker Compose
- GitLab CI/CD pipeline
- Transaction management and soft delete pattern across services

## Changes in Milestone 3

Since Milestone 2, we added:

### Admin Panel (MVC)
- **Product Management**: Full CRUD operations for products with image upload
- **Order Management**: View and update order status, manage addresses
- **Manufacturer Management**: Create, edit, and manage manufacturers
- **Gift Card Management**: Create gift cards with multiple coupon codes
- **User Management**: Reset user passwords
- **Audit Log Viewer**: View product edit history

### Search Feature
- **Unified Search**: Search across Products, Categories, and Manufacturers simultaneously
- **AJAX Dropdown**: Real-time search results as you type (Alza-style)
- **Debounced Input**: Optimized to minimize server requests
- **Quick Results**: Top 5 results per entity type with instant navigation

### Gift Card System
- **Admin Creation**: Create gift cards with custom discount amounts
- **Coupon Codes**: Auto-generate unique coupon codes (configurable quantity)
- **Validity Dates**: Set start and end dates for gift card validity
- **Single Use**: Each coupon code can only be used once
- **Order Tracking**: Track which order used each coupon code
- **Shopping Cart Integration**: Apply gift cards in cart with discount display

### Additional Features
- **Pagination**: Product lists with configurable page sizes
- **Many-to-Many Categories**: Products can belong to multiple categories
- **Primary Category**: Each product has a designated primary category
- **Payment Status**: Users can view order history with payment status badges
- **Performance Caching**: Category data cached for 10 minutes
- **Optimized Queries**: Reduced redundant database calls

### MVC Application
- Separate MVC application with ASP.NET Core Identity
- Direct Business Layer integration (no API calls)
- User authentication and authorization
- Shopping cart with session management
- Order checkout and history
- Responsive UI with Bootstrap 5

## Getting Started

### Prerequisites

- .NET 8 SDK or newer
- SQLite
- Git

### Setup

1. Clone the repository:
	```bash
	git clone https://git.example.com/OWNER/REPO.git
	```
2. Navigate to the project folder:
	```bash
	cd pv179-musicostore
	```

#### Running the WebAPI:
3. Build and run the WebAPI:
	```bash
	dotnet run --project WebAPI/MusicoStore.csproj
	```
4. The API will be available at `http://localhost:5000`
5. Swagger UI: `http://localhost:5000/swagger`

#### Running the MVC Application:
3. Build and run the MVC app:
	```bash
	dotnet run --project MusicoStore.Web/MusicoStore.Web.csproj
	```
4. The web app will be available at `http://localhost:5001`
5. Default admin credentials:
   - **Email**: admin@musicostore.com
   - **Password**: REDACTED

#### Admin Panel Access:
- Navigate to: `http://localhost:5001/Admin`
- Login with admin credentials above
- Available admin features:
  - Product Management
  - Order Management
  - Manufacturer Management
  - Gift Card Management
  - User Management
  - Audit Log Viewer

### Database

- The database is set up and seeded automatically on first run
- Using SQLite for both WebAPI and MVC (separate databases)
- Configuration files:
  - WebAPI: `WebAPI/appsettings.json`, `WebAPI/appsettings.Development.json`
  - MVC: `MusicoStore.Web/appsettings.json`, `MusicoStore.Web/appsettings.Development.json`
- Seed data includes:
  - Products with realistic names and prices
  - Categories with hierarchical structure
  - Manufacturers
  - Admin and test users
  - Sample orders

## Project Structure

- `WebAPI/` - REST API with Swagger documentation
- `MusicoStore.Web/` - MVC web application with admin panel
- `BusinessLayer/` - Business logic, services, DTOs, mappers, and facades
- `DataAccessLayer/` - EF Core models, configurations, and seeding
- `DAL.SQLite.Migrations/` - SQLite database migrations
- `DAL.MSSQL.Migrations/` - MSSQL database migrations (alternative)
- `Infrastructure/` - Unit of Work, repository pattern, and middleware
- `Tests/` - xUnit test suites with mocking
- `Diagrams/` - ERD and use-case diagrams

### Key Components

#### Admin Controllers (MVC)
- `ProductManagementController` - CRUD for products with image upload
- `OrderManagementController` - Order status management
- `ManufacturerManagementController` - Manufacturer CRUD
- `GiftCardController` - Gift card and coupon code management
- `UserManagementController` - Password reset functionality
- `AuditLogController` - Product edit history viewer

#### Services (Business Layer)
- `ProductService` - Product management with audit logging
- `OrderService` - Order processing and status updates
- `SearchService` - Unified search across entities
- `GiftCardService` - Gift card creation and validation
- `CouponCodeService` - Coupon code validation and usage tracking
- `CategoryService` - Category management with caching
- `CartService` - Shopping cart session management (MVC only)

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

## Playwright E2E Testing

The project includes a comprehensive Playwright E2E test suite for browser-based testing of all major user flows (guest checkout, registration, cart, coupon, search, etc).

### Running E2E Tests Locally

1. **Install Node.js** (18+ recommended)
2. **Install dependencies**:
   ```bash
   cd Tests/PlaywrightTests
   npm install
   npx playwright install --with-deps
   ```
3. **Start the MVC app** (in a separate terminal):
   ```bash
   dotnet run --project MusicoStore.Web/MusicoStore.Web.csproj
   ```
4. **Run the E2E tests**:
   ```bash
   npx playwright test MusicoStoreE2ETests.spec.js --reporter=html
   ```
5. **View the HTML report**:
   Open `playwright-report/index.html` in your browser.

#### Useful Playwright Commands

- Run in headed mode: `npx playwright test --headed`
- Run specific test: `npx playwright test --grep "Guest Checkout"`
- Debug mode: `npx playwright test --debug`

### CI Integration

- Playwright E2E tests run automatically in GitLab CI using the official Playwright Docker image.
- See `.gitlab-ci.yml` for the `playwright_e2e` job definition.
- Results are available as pipeline artifacts.

### Troubleshooting

- **App Not Running**: Start the MVC app before running tests.
- **Port in Use**: Stop the process using the port or update the test config.
- **Slow Tests**: Adjust timeouts in `playwright.config.js` if needed.

### Test Coverage

- Guest checkout, registration, cart, coupon, search, navigation, and edge cases are covered.
- See `Tests/PlaywrightTests/MusicoStoreE2ETests.spec.js` for all scenarios.

## How to deploy
- Add Tag to the branch on GitLab
- Docker Image will be created and pushed to Azure Container Registery
- Then on VM do the following:
```
cp .env.example .env
```
change enviroment variables
```
docker compose up -d
```

That's it.