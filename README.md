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

...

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
https://localhost:{port}/swagger
```

Swagger provides API documentation and allows endpoint testing directly from the browser.

...

# Future Improvements

- Authentication & Authorization
- Role-based access control
- Booking modification workflow
- Advanced reporting dashboards
- Integration tests
- Docker deployment
- Caching