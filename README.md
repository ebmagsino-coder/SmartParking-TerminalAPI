# Smart Parking Terminal API

.NET 8 Lambda-based REST API for parking terminal entry/exit operations.

## Architecture

```
Terminal App ──HTTPS──> API Gateway (API Key) ──> Lambda (.NET 8) ──> RDS SQL Server
```

## Endpoints

| Method | Path | Description |
|--------|------|-------------|
| POST | /api/parking/entry | Record vehicle entry |
| POST | /api/parking/exit | Process vehicle exit |
| GET | /api/parking/session/{id} | Get session details |
| POST | /api/parking/validate-card | Validate parking card |
| POST | /api/parking/balance | Check card balance |
| POST | /api/parking/load | Load balance onto card |
| POST | /api/parking/transactions | Transaction history for a card |

## Prerequisites

- .NET 8 SDK
- Node.js 18+ (for CDK)
- AWS CLI configured with credentials
- SQL Server database (local or RDS)

## Build

```bash
# Restore and build
cd src/SmartParking.TerminalApi
dotnet restore
dotnet build

# Run tests
cd ../SmartParking.TerminalApi.Tests
dotnet test

# Publish for Lambda
cd ../SmartParking.TerminalApi
dotnet publish -c Release -o bin/Release/net8.0/publish
```

## Local Development

Set the connection string environment variable:

```bash
set DB_CONNECTION_STRING=Server=localhost;Database=SmartParking;User Id=sa;Password=YourPassword;TrustServerCertificate=true;
```

Run locally:
```bash
cd src/SmartParking.TerminalApi
dotnet run
```

The API will be available at `https://localhost:5001/api/parking/`

## Database Migration

Before running the API, apply the database migration for the Balance column:

```sql
-- Run after the existing database scripts (01-06)
-- Located at: database/07-add-balance-column.sql
```

## Deploy to AWS

```bash
# Install CDK dependencies
cd cdk
npm install

# Build CDK
npm run build

# Deploy
npx cdk deploy

# After deployment, update Lambda environment variable with actual RDS connection string
# (use the RDS secret stored in Secrets Manager)
```

## Technology Stack

| Component | Technology |
|-----------|-----------|
| Runtime | .NET 8 |
| Hosting | AWS Lambda |
| API | Minimal API (ASP.NET Core) |
| Data Access | Dapper + Stored Procedures |
| Database | MS SQL Server (RDS Express) |
| Validation | FluentValidation |
| IaC | AWS CDK (TypeScript) |
| Auth | API Key (x-api-key header) |
| Tests | xUnit + Moq + FluentAssertions |

## Project Structure

```
SmartParking.TerminalApi/
├── src/
│   ├── SmartParking.TerminalApi/       # Lambda function code
│   │   ├── Data/                       # DbConnectionFactory + Repositories (Dapper)
│   │   ├── Functions/                  # (reserved for future per-function handlers)
│   │   ├── Models/                     # Entities, Requests, Responses
│   │   ├── Services/                   # Business logic (FeeCalculator, ParkingService)
│   │   ├── Validators/                 # FluentValidation validators
│   │   ├── Program.cs                  # Minimal API endpoint mapping
│   │   └── Startup.cs                  # DI configuration
│   └── SmartParking.TerminalApi.Tests/ # Unit tests
├── cdk/                                # AWS CDK infrastructure
└── README.md
```

## Fee Calculation

| Duration | Fee |
|----------|-----|
| 0-30 min | Free |
| 31-90 min | ₱50/hour (rounded up) |
| > 90 min | ₱50/hour (rounded up, max ₱300/day) |

Fee calculation uses the SQL function `dbo.fn_CalculateParkingFee` with a C# fallback.

## Team

| Role | Member |
|------|--------|
| Developer | Eguaras, Lester John |
| Developer | Gonzales, Louie Jay M. |
| Developer | Magsino, Edward B. |
