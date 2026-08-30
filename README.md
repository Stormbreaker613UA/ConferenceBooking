# ConferenceBooking

ConferenceBooking is an ASP.NET Core Web API for managing conference room rentals, bookings and business analytics.

The application allows customers to search available conference rooms, create bookings, select additional services, calculate rental costs automatically and generate analytical reports.

## Documentation

Detailed technical documentation is available in:

- ProjectDocumentation.md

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

Pricing rules are stored in application configuration and can be changed without modifying source code.

## Business Reports

The application provides:

- Revenue by conference room
- Most popular conference rooms
- Most popular additional services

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

## Business Logic Layer

Responsible for:

```text
BookingService
ConferenceRoomService
CustomerService
PriceCalculator
ReportService
```

Business rules and validations are isolated from data access code.

## Data Access Layer

Responsible for:

```text
DbContext
Entities
Repositories
DTOs
```

Entity Framework Core is used as ORM with PostgreSQL database support.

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

Repositories encapsulate data access logic and provide abstraction over Entity Framework Core.

## Service Layer Pattern

All business logic is implemented inside dedicated service classes and accessed through interfaces.

## DTO Pattern

DTOs are used to isolate API contracts from domain entities and simplify data transfer between layers.

---

# Technical Features

## Soft Delete

Entities support logical deletion through:

```text
IsDeleted
DeletedAt
```

Deleted records remain in the database and are automatically filtered from queries.

## Audit Fields

The system automatically tracks:

```text
CreatedAt
UpdatedAt
DeletedAt
```

Audit information is maintained automatically during SaveChanges execution.

## Global Exception Handling

Centralized exception handling middleware is implemented.

Supported responses:

- 400 Bad Request
- 401 Unauthorized
- 404 Not Found
- 409 Conflict
- 500 Internal Server Error

## Logging

Serilog is configured for:

- Console logging
- File logging

Log files are written to:

```text
logs/
```

## Swagger

Swagger UI is configured for API documentation and testing.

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

---

# Sample Requests

## Create Customer

**POST** `/api/customers`

```json
{
  "fullName": "John Smith",
  "email": "john.smith@test.com"
}
```

## Create Conference Room

**POST** `/api/conferencerooms`

```json
{
  "name": "Conference Room A",
  "capacity": 50,
  "hourlyRate": 2000,
  "serviceIds": [
    "11111111-1111-1111-1111-111111111111",
    "22222222-2222-2222-2222-222222222222"
  ]
}
```

Available seeded services:

```text
11111111-1111-1111-1111-111111111111 = Projector
22222222-2222-2222-2222-222222222222 = Wi-Fi
33333333-3333-3333-3333-333333333333 = Sound
```

## Search Available Conference Rooms

**POST** `/api/conferencerooms/available`

```json
{
  "startTime": "2026-09-01T10:00:00",
  "endTime": "2026-09-01T14:00:00",
  "capacity": 30
}
```

## Create Booking

**POST** `/api/bookings`

```json
{
  "conferenceRoomId": "ROOM_ID",
  "customerId": "CUSTOMER_ID",
  "startTime": "2026-09-01T12:00:00",
  "endTime": "2026-09-01T14:00:00",
  "serviceIds": [
    "11111111-1111-1111-1111-111111111111",
    "33333333-3333-3333-3333-333333333333"
  ]
}
```

## Reports

```http
GET /api/reports/revenue
```

```http
GET /api/reports/popular-conference-rooms
```

```http
GET /api/reports/popular-services
```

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

---

# Running The Application

## Prerequisites

Before running the application ensure the following software is installed:

- .NET 10 SDK
- PostgreSQL

## Database Configuration

Update the connection string in `appsettings.json` according to your PostgreSQL configuration.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=ConferenceBookingDb;Username=postgres;Password=postgres"
  }
}
```

## Restore Packages

```bash
dotnet restore
```

## Build Project

```bash
dotnet build
```

## Apply Database Migrations

Migrations are already included in the repository.

Create database schema:

```bash
dotnet ef database update
```

## Run Unit Tests

```bash
dotnet test
```

## Start Application

```bash
dotnet run
```

## Open Swagger UI

After application startup open:

```text
https://localhost:7140/swagger
```

or use the port displayed in the application output.

Swagger provides API documentation and allows endpoint testing directly from the browser.

---

# Future Improvements

- Authentication & Authorization
- Role-based access control
- Booking modification workflow
- Advanced reporting dashboards
- Integration tests
- Docker deployment
- Caching