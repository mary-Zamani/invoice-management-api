# InvoiceDemo

A small, portfolio-safe invoice management API built with ASP.NET Core Minimal APIs and C#. It uses in-memory storage and synthetic data, so invoices are lost when the application stops. This is a learning/demo project, not production accounting software.

## Features
- List invoices, retrieve one invoice, create an invoice, and delete an invoice
- Invoice line validation and automatic subtotal, demo tax, and total calculation
- Swagger UI for trying the endpoints
- Unit tests for calculations, validation, and deletion

## Requirements
- .NET 10 SDK

## Run
```bash
dotnet restore
dotnet run --project InvoiceDemo --urls http://localhost:5080
```
Open `http://localhost:5080` for the API welcome response. Use the endpoints below with curl or an API client.

## Example request
```json
{
  "customerName": "Northwind Demo",
  "issueDate": "2026-01-15",
  "lines": [
    { "description": "Consulting", "quantity": 2, "unitPrice": 75.00 },
    { "description": "Setup", "quantity": 1, "unitPrice": 20.00 }
  ]
}
```

- `GET /api/invoices` — list invoices
- `GET /api/invoices/{id}` — get an invoice
- `POST /api/invoices` — create an invoice
- `DELETE /api/invoices/{id}` — delete an invoice

## Run tests
```bash
dotnet test
```

## Notes
- The sample tax rate is a placeholder (9%) for demonstrating calculations only. Verify current legal requirements before using any tax rate in a real system.
- Data is held in memory and is not persisted. No authentication or authorization is included.
- No company code, company data, credentials, or customer information are used.

## Possible next steps
Add persistence with SQLite/EF Core, authentication, invoice update/status operations, pagination, and integration tests.
