# ConferenceBooking

ConferenceBooking is an ASP.NET Core Web API for managing conference room rentals, bookings and business analytics.

The application allows customers to search available conference rooms, create bookings, select additional services, calculate rental costs automatically and generate analytical reports for business users.

---

# Business Requirements

The project was developed to solve conference room rental management tasks:

- Conference room management
- Customer management
- Booking management
- Rental cost calculation
- Availability search
- Business analytics and reporting

---

# Features

## Conference Room Management

- Create conference rooms
- Update conference rooms
- Delete conference rooms
- Retrieve conference rooms
- Search available conference rooms by capacity and date range

## Customer Management

- Create customers
- Retrieve customers
- Delete customers
- Prevent duplicate customer registration by email

## Booking Management

- Create bookings
- Retrieve bookings
- Delete bookings
- Prevent overlapping reservations
- Validate selected conference rooms and customers
- Support additional services

## Pricing Engine

The rental price is calculated automatically using:

- Room hourly rate
- Booking duration
- Configurable pricing rules
- Additional services

### Pricing Rules

| Time Period | Pricing Modifier |
|-------------|------------------|
| 06:00 - 09:00 | -10% |
| 09:00 - 18:00 | Standard |
| 12:00 - 14:00 | +15% |
| 18:00 - 23:00 | -20% |

Pricing rules are stored in application configuration and can be changed without modifying source code. 【1-eb3316】【2-43acd9】【3-05b745】

## Business Reports

The application provides:

- Revenue by conference room
- Most popular conference rooms
- Most popular additional services

【4-3f1fe1】【5-833059】

---

# Architecture

The solution follows layered architecture principles.

```text
ConferenceBooking.API
ConferenceBooking.BLL
ConferenceBooking.DAL
ConferenceBooking.Tests
```

## API Layer

Responsible for:

- Controllers
- Middleware
- Dependency Injection
- Swagger configuration
- Logging configuration

Implemented controllers:

```text
BookingsController
ConferenceRoomsController
CustomersController
ReportsController
```

【6-10fe0e】【7-382d91】【8-010c3e】【9-d8af20】

---

## Business Logic Layer

Responsible for:

```text
BookingService
ConferenceRoomService
CustomerService
PriceCalculator
ReportService
```

Business rules and validations are isolated from data access code. 【10-26bdb6】【11-624784】【12-8add79】【13-73638c】【4-3f1fe1】

---

## Data Access Layer

Responsible for:

```text
DbContext
Entities
Repositories
DTOs
```

Entity Framework Core is used as ORM with PostgreSQL database support. 【14-8be5bd】【15-4b20df】【16-99ad80】【17-ef45dd】【18-d3ca9f】

---

# Design Patterns

## Repository Pattern

Implemented repositories:

```text
BookingRepository
ConferenceRoomRepository
CustomerRepository
ServiceRepository
```

Repositories encapsulate data access logic and provide abstraction over Entity Framework Core. 【15-4b20df】【16-99ad80】【17-ef45dd】【18-d3ca9f】

## Service Layer Pattern

All business logic is implemented inside dedicated service classes and accessed through interfaces. 【19-1f9e0a】【20-89caa8】【21-1d5a69】【22-5ad001】【5-833059】

## DTO Pattern

DTOs are used to isolate API contracts from domain entities and simplify data transfer between layers. 【23-f973af】【24-3b25c3】【25-48018a】【26-1f6c8c】

---

# Technical Features

## Soft Delete

Entities support logical deletion through:

```text
IsDeleted
DeletedAt
```

Deleted records remain in the database and are automatically filtered from queries. 【14-8be5bd】【27-4e9e66】

## Audit Fields

The system automatically tracks:

```text
CreatedAt
UpdatedAt
DeletedAt
```

Audit information is maintained automatically during SaveChanges execution. 【14-8be5bd】【27-4e9e66】

## Global Exception Handling

Centralized exception handling middleware is implemented.

Supported responses:

- 400 Bad Request
- 401 Unauthorized
- 404 Not Found
- 409 Conflict
- 500 Internal Server Error

【28-0ffa72】

## Logging

Serilog is configured for:

- Console logging
- File logging

Log files are written to:

```text
logs/
```

【29-07a568】【1-eb3316】

## Swagger

Swagger UI is configured for API documentation and testing. 【29-07a568】

---

# Database

Database:

```text
PostgreSQL
```

ORM:

```text
Entity Framework Core
```

The application contains seed data for predefined services:

```text
Projector - 500
Wi-Fi - 300
Sound - 700
```

【14-8be5bd】

---

# Testing

Unit tests are implemented using:

```text
xUnit
Moq
FluentAssertions
```

## BookingService Tests

- CreateAsync_ShouldThrow_WhenRoomNotFound
- CreateAsync_ShouldThrow_WhenCustomerNotFound
- CreateAsync_ShouldThrow_WhenBookingOverlaps
- CreateAsync_ShouldCreateBookingSuccessfully

## CustomerService Tests

- CreateAsync_ShouldCreateCustomer
- CreateAsync_ShouldThrow_WhenEmailAlreadyExists
- GetByIdAsync_ShouldReturnCustomer
- DeleteAsync_ShouldThrow_WhenCustomerNotFound

## PriceCalculator Tests

- CalculatePrice_ShouldThrow_WhenEndTimeLessThanStartTime
- CalculatePrice_ShouldCalculateBasePrice
- CalculatePrice_ShouldApplyMorningDiscount
- CalculatePrice_ShouldIncludeServicesPrice
- CalculatePrice_ShouldApplyPeakCoefficient

Total:

```text
13 Unit Tests
```

【30-f5d075】【31-d1ac61】【32-d1e68a】

---

# API Endpoints

## Conference Rooms

```http
GET    /api/conferencerooms
GET    /api/conferencerooms/{id}
POST   /api/conferencerooms
PUT    /api/conferencerooms/{id}
DELETE /api/conferencerooms/{id}
POST   /api/conferencerooms/available
```

## Customers

```http
GET    /api/customers
GET    /api/customers/{id}
POST   /api/customers
DELETE /api/customers/{id}
```

## Bookings

```http
GET    /api/bookings
GET    /api/bookings/{id}
POST   /api/bookings
DELETE /api/bookings/{id}
```

## Reports

```http
GET /api/reports/revenue
GET /api/reports/popular-conference-rooms
GET /api/reports/popular-services
```

【6-10fe0e】【7-382d91】【8-010c3e】【9-d8af20】

---

# Run

## Restore Packages

```bash
dotnet restore
```

## Build

```bash
dotnet build
```

## Run Tests

```bash
dotnet test
```

## Create Migration

```bash
dotnet ef migrations add InitialCreate
```

## Update Database

```bash
dotnet ef database update
```

## Run API

```bash
dotnet run
```

---

# Future Improvements

- Authentication & Authorization
- Role-based access control
- Booking modification workflow
- Advanced reporting dashboards
- Integration tests
- Docker deployment
- Caching