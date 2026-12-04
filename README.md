
# Stock Replenishment Management System

## 1. Project Overview

The Stock Replenishment Management System is a web-based application developed using ASP.NET Core Web API, Blazor Web App, and MudBlazor.

The application helps manage stock locations, inventory items, and replenishment requests. It supports the complete replenishment workflow, including request creation, validation, approval, rejection, and fulfillment.

## 2. Technologies Used

- C#
- .NET 10
- ASP.NET Core Web API
- Blazor Web App
- MudBlazor
- Entity Framework Core
- Entity Framework Core InMemory Database
- NUnit
- NSubstitute
- Visual Studio 2026

## 3. Solution Structure

```text
StockReplenishment/
│
├── StockReplenishment.sln
│
├── StockReplenishment.Api/
│   ├── Controllers/
│   ├── Data/
│   ├── Domain/
│   ├── Dtos/
│   └── Program.cs
│
├── StockReplenishment.Web/
│   ├── Components/
│   ├── Services/
│   ├── wwwroot/
│   └── Program.cs
│
├── StockReplenishment.Tests/
│   └── ControllerTests/
│
└── README.md
```

## 4. Main Features

### Stock Location Management
- View stock locations.
- Add new stock locations.
- Edit existing stock locations.
- Delete stock locations when no related records exist.

### Stock Item Management
- View available stock items.
- Add new stock items.
- Edit stock item details.
- Delete stock items.
- Validate stock quantities and prevent duplicate article numbers within a location.

### Replenishment Request Management
- Create replenishment requests.
- Edit and delete draft requests.
- Set request priority.
- Add multiple items to a request.
- Search requests by request number.
- Filter requests by status and priority.

### Request Workflow

1. Draft – Create a replenishment request.
2. Submitted – Submit the request for processing.
3. Validation – Verify article availability and requested quantities.
4. Approved – Approve successfully validated requests.
5. Rejected – Reject submitted requests with a reason.
6. Fulfilled – Fulfill approved requests and update stock quantities.

### Dashboard
- Total stock locations.
- Total stock items.
- Pending replenishment requests.
- Fulfilled requests.
- Recent replenishment requests.
- Stock inventory summary.
- Stock status overview chart.

## 5. Prerequisites

Install the following before running the application:

- .NET 10 SDK
- Visual Studio 2026 (optional, for IDE-based execution)
- ASP.NET and web development workload (for Visual Studio)

## 6. Build the Solution

Open a terminal in the solution root directory.

Restore NuGet packages:

```bash
dotnet restore
```

Build all projects:

```bash
dotnet build
```

## 7. How to Run the Application

The API and Blazor Web application must both be running.

### Option 1: Using Visual Studio

1. Open `StockReplenishment.sln`.
2. Restore NuGet packages.
3. Right-click the solution and select Configure Startup Projects.
4. Select Multiple Startup Projects.

| Project | Action |
|---|---|
| StockReplenishment.Api | Start |
| StockReplenishment.Web | Start |
| StockReplenishment.Tests | None |

5. Press F5 or click Start.

### Option 2: Using the Command Line

Open two separate terminals from the solution root directory.

**Terminal 1 – Start API**

```bash
dotnet run --project StockReplenishment.Api
```

**Terminal 2 – Start Blazor Web**

```bash
dotnet run --project StockReplenishment.Web
```

Open the Blazor application using the URL displayed in the Web project's terminal.

### Application URLs

- API: https://localhost:7174/
- Blazor Web: https://localhost:7019/
- API OpenAPI document: https://localhost:7174/openapi/v1.json

## 8. Database Information

The application uses Entity Framework Core InMemory Database.

- Database name: `StockReplenishmentDb`
- Initial sample data is populated through the database initializer.
- Sample stock locations, stock items, and a replenishment request are provided automatically when the database is empty.

**Note:** InMemory database records are reset when the API application restarts. The initializer repopulates the sample data.

## 9. Running Unit Tests

The solution includes NUnit tests for controller functionality.

Run all tests from the solution root directory:

```bash
dotnet test
```

Alternatively:

```bash
dotnet test StockReplenishment.Tests/StockReplenishment.Tests.csproj
```

**Latest test result:** 12 tests passed.

## 10. API Endpoints

### Stock Locations

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/StockLocations | Get all locations |
| GET | /api/StockLocations/{id} | Get location by ID |
| POST | /api/StockLocations | Create location |
| PUT | /api/StockLocations/{id} | Update location |
| DELETE | /api/StockLocations/{id} | Delete location |

### Stock Items

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/StockItems | Get all stock items |
| POST | /api/StockItems | Create stock item |
| PUT | /api/StockItems/{id} | Update stock item |
| DELETE | /api/StockItems/{id} | Delete stock item |

### Replenishment Requests

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/ReplenishmentRequests | Get requests |
| GET | /api/ReplenishmentRequests/{id} | Get request details |
| POST | /api/ReplenishmentRequests | Create request |
| PUT | /api/ReplenishmentRequests/{id} | Update draft request |
| DELETE | /api/ReplenishmentRequests/{id} | Delete draft request |
| POST | /api/ReplenishmentRequests/{id}/submit | Submit request |
| POST | /api/ReplenishmentRequests/{id}/validate | Validate request |
| POST | /api/ReplenishmentRequests/{id}/approve | Approve request |
| POST | /api/ReplenishmentRequests/{id}/reject | Reject request |
| POST | /api/ReplenishmentRequests/{id}/fulfill | Fulfill request |

## 11. Testing Summary

The application has been tested for:

- Stock location CRUD operations.
- Stock item CRUD operations.
- Replenishment request creation and management.
- Request validation and workflow transitions.
- Stock availability validation.
- Stock quantity updates during fulfillment.

All 12 NUnit tests passed during the latest test run.

## 12. Conclusion

The Stock Replenishment Management System provides a centralized application for managing inventory and replenishment workflows. It combines a RESTful API with a Blazor-based user interface and automated unit tests.
