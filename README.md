# MusicoStore

MusicoStore is an e-commerce web application for music-related products
(instruments, microphones, accessories), developed as a team project for the
PV179 course at Masaryk University. It ships as two ASP.NET Core 8 front ends —
a customer-facing MVC application and a token-protected REST API — sharing one
layered business/data-access core.

![Product catalog](docs/images/01-product-catalog.png)

## Features

**Storefront (MVC)**
- Product browsing with filtering by name, description, price range,
  manufacturer, and category; server-side pagination
- Unified search across products, categories, and manufacturers with a
  debounced AJAX suggestion dropdown
- Session-backed shopping cart with coupon/gift-card application and
  multi-currency support (configurable, defaults to CZK)
- Guest checkout and authenticated checkout, order history with payment-status
  badges, address book management
- Registration and login via ASP.NET Core Identity

**Admin panel (MVC `/Admin` area, role-protected)**
- Product management with image upload
- Order and address management with status updates
- Manufacturer, category, and gift-card management (gift cards generate
  single-use coupon codes with validity windows)
- User management with password reset
- Audit log viewer for product changes

**Web API**
- REST endpoints for all entities (products, categories, manufacturers,
  orders, order items, addresses, gift cards, coupon codes, users, audit logs)
- Swagger UI in development, static bearer-token authentication
- Uniform JSON response wrapper

**Cross-cutting**
- Category data cached in memory (10-minute refresh)
- Audit logging of product changes persisted to the database
- Request-logging middleware plus optional Graylog (GELF) shipping
- Demo data generated with [Bogus](https://github.com/bchavez/Bogus) using a
  fixed random seed, so every fresh database contains the same realistic
  fixtures (no real customer data)

## Architecture

The solution follows a layered architecture; both front ends depend on the same
business layer rather than on each other.

![Architecture diagram](docs/images/architecture.svg)

| Project | Role |
| --- | --- |
| `MusicoStore.Web` | ASP.NET Core MVC storefront + admin area (Identity, session cart) |
| `WebAPI` | REST API with Swagger and bearer-token auth |
| `BusinessLayer` | Services, DTOs, mappers, facades, query objects |
| `DataAccessLayer` | EF Core entities, configurations, seeding |
| `Infrastructure` | Unit of Work, repositories, request-logging middleware |
| `DAL.SQLite.Migrations` / `DAL.MSSQL.Migrations` | EF Core migrations for SQLite (default) and MSSQL |
| `Tests` | xUnit service tests and Playwright E2E suite |
| `Diagrams` | Entity-relationship and use-case diagrams |

Additional diagrams: [ERD](Diagrams/ERD.png) · [Use-case diagram](Diagrams/UCD.png).

## Getting started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Git (SQLite is used through EF Core; no database server install needed)

### Run the MVC application (storefront + admin)

```bash
dotnet run --project MusicoStore.Web
```

The app listens on `http://localhost:5085` (see
`MusicoStore.Web/Properties/launchSettings.json`). On first start it applies
migrations and seeds demo data automatically
(`ApplyMigrationsOnStartup: true`).

### Run the Web API

```bash
dotnet run --project WebAPI
```

Swagger UI: `http://localhost:5220/swagger` in development. All non-public
endpoints require `Authorization: Bearer <token>` where `<token>` matches
`ApiKeyAuth:ValidToken` in configuration.

### Development-only seeded accounts

> **These credentials exist only so a fresh checkout runs out of the box.**
> They are not secrets and must never be used outside local development. For
> anything exposed beyond `localhost`, override them before the first start.

| Account | Purpose | Default (dev only) |
| --- | --- | --- |
| `admin` | Admin panel access | `admin@musicostore.local` / `Dev-Only-Admin-123` |
| `webapi-client` | Identity behind the API token | `webapi-client@musicostore.local` / `Dev-Only-Client-123` |

The API bearer token is set by `ApiKeyAuth:ValidToken` (development default:
`dev-only-api-token`).

All of these values are plain configuration and can be overridden with
environment variables, e.g.:

```bash
export SeedUsers__Admin__Password='choose-a-strong-password'
export SeedUsers__Admin__Email='ops@example.com'
export ApiKeyAuth__ValidToken='choose-a-long-random-token'
export ConnectionStrings__SQLite='Data Source=/var/data/musicostore.db'
```

Omitting a `SeedUsers` value skips seeding that account (a warning is logged).

### Demo product images

The seeded products ship with locally generated placeholder images under
`MusicoStore.Web/wwwroot/files/` so the UI is fully browsable without any
external assets. Uploading a product image in the admin panel stores files in
the same folder.

### Optional: centralized logging (Graylog + OpenSearch)

Request logging always goes to the console. Shipping logs to Graylog is
opt-in: set `Graylog:Enabled` to `true` (or
`Graylog__Enabled=true`) and run the bundled compose stack:

```bash
cp .env.example .env    # fill in your own local passwords
docker compose up -d
```

Then create a GELF UDP input in the Graylog UI at `http://localhost:9000`
(System → Inputs). The `.env.example` file documents each variable; all values
are placeholders for local use.

## Testing

### Service tests (xUnit + Moq + EF Core InMemory)

```bash
dotnet test Tests
```

The suite covers all business-layer services: products, orders, order items,
addresses, categories, manufacturers, gift cards, coupon codes, search, users,
images, and audit logs, including soft-delete and transaction behaviour.

Continuous integration runs on GitHub Actions
(`.github/workflows/dotnet.yml`): restore, build, and test on .NET 8 for every
push and pull request.

### Playwright E2E tests

`Tests/PlaywrightTests` contains browser tests for the main user flows: guest
checkout, registration validation, cart updates, coupon application, search,
and navigation.

```bash
cd Tests/PlaywrightTests
npm install
npx playwright install --with-deps chromium   # first run only
npx playwright test MusicoStoreE2ETests.spec.js
```

Outside CI, Playwright starts the MVC application itself (webServer config in
`playwright.config.js`, base URL `http://localhost:5085`). The suite targets
Chromium and Firefox; use `--headed` to watch it run or `--grep "Guest
Checkout"` for a single scenario. The HTML report is written to
`playwright-report/index.html`.

E2E tests use throwaway guest data generated at runtime; they do not touch any
external service.

## Screenshots

![Product details](docs/images/02-product-details.png)
![Shopping cart with gift card input](docs/images/03-shopping-cart.png)
![Admin product management](docs/images/04-admin-products.png)

## Limitations

- **Educational project.** Built as a university course project; it is not
  hardened for production use (no rate limiting, CSRF-hardening review, or
  security audit).
- **No real payments.** Orders track a payment status, but no payment gateway
  is integrated.
- **Static API token.** The WebAPI uses a single shared bearer token; per-user
  tokens/OAuth are not implemented.
- **In-memory session cart.** Cart contents live in the session store and are
  lost on restart.
- **Single-node caching.** Category caching uses `IMemoryCache`; there is no
  distributed cache.
- **SQLite-first.** MSSQL migrations exist but the MSSQL provider path is not
  exercised in CI.
- **Seed users are plaintext configuration values** (see above) — convenient
  for development, not a production identity story.

## Authors & contribution

Built by a three-person team:

| Author | GitHub |
| --- | --- |
| Filip Karásek | — |
| Ondřej Kříž | — |
| René Češka | [@nod3zer0](https://github.com/nod3zer0) |

Work was split by entity/feature and reviewed through merge requests.

René Češka's contributions include:

- **Order & address flows end to end**: order-item service, MVC order and
  address pages (create, edit, history, details), admin order/address
  management views, and checkout support for unauthenticated (guest) users.
- **Gift card & coupon system**: gift-card and coupon-code services, DTOs and
  mappers, admin gift-card UI, coupon application in the cart (including the
  order-total discount fix), and matching WebAPI controllers for gift cards and
  coupon codes.
- **MVC ↔ API parity**: ported MVC-only features to the WebAPI and kept
  behaviour consistent between the two front ends.
- **Currency configuration**: configurable currency settings and formatting
  used across cart and order views.
- **Testing**: service tests for order, address, gift-card, coupon-code, and
  search services, and the Playwright E2E suite covering guest checkout,
  registration, cart, coupons, and search.

## License

This project is licensed under the [GNU AGPL-3.0](LICENSE) (AGPL-3.0-only).
All team contributors have agreed to the license and to publishing the project
publicly. Third-party components keep their own licenses — see
[NOTICE.md](NOTICE.md) for the vendored Bootstrap/jQuery libraries and NuGet
packages used.
