# Employee Management API

Lightweight ASP.NET Core (.NET 8) Web API that stores employee documents in MongoDB. Includes Swagger for testing and a simple service layer using the official MongoDB.Driver.

## Features
- CRUD endpoints for Employee documents
- Uses MongoDB Atlas / Compass
- Swagger UI for quick testing
- Auto-creates database/collection on first insert

## Prerequisites
- .NET 8 SDK
- Visual Studio 2022 (or VS Code) or CLI
- MongoDB Atlas account or local MongoDB instance
- (Optional) MongoDB Compass for GUI inspection

## Configuration
1. Do NOT commit credentials to Git. Remove any connection strings with embedded credentials before pushing.
2. Edit `appsettings.json` (or use environment variables / user secrets). Example section:<br>
   "EmployeeStoreDB": { "EmployeesCollectionName": "Employees", "ConnectionString": "mongodb+srv://<username>:<password>@cluster0.xxxxx.mongodb.net/", "DatabaseName": "EmployeeDB" }

- For CI or public repos prefer environment variables. Use ASP.NET Core config naming: `EmployeeStoreDB__ConnectionString` and `EmployeeStoreDB__DatabaseName`.

## Run (Visual Studio)
1. Open solution in Visual Studio.
2. Select the launch profile (e.g., `http` or `https`) and click __Start Debugging__ (or __Start Without Debugging__).
3. Swagger UI will open (e.g., `/swagger`). Use the `POST /api/employees` endpoint to add an employee.

CLI option:
- From project folder:
  - dotnet run
  - Open https://localhost:7060/swagger or http://localhost:5238/swagger

## API Endpoints
- GET /api/employees — get all
- GET /api/employees/{id} — get by id
- POST /api/employees — create (Do NOT include `Id` in the POST payload; MongoDB will generate it)
- PUT /api/employees/{id} — update
- DELETE /api/employees/{id} — delete

Example POST body (do not include `Id`):<br>
  { "name": "Jane Doe", "department": "Engineering", "position": "Developer", "email": "jane@example.com", "phone": "555-0100", "salary": 75000, "dateOfJoining": "2024-01-15T00:00:00", "isActive": true }


## MongoDB Compass
- Use the same Atlas connection string to connect in Compass.
- Database and collection will be created automatically when you insert the first document.
- After POSTing data from Swagger, open Compass and refresh the DB list to see `EmployeeDB > Employees`.

Notes:
- If the repo is public, remove or rotate any credentials before pushing.
- To avoid committing secrets use __GitHub Secrets__ for CI and local __User Secrets__ or environment variables for development.

## Troubleshooting
- If Swagger returns DB connection errors, verify the connection string, whitelist your IP in Atlas, and ensure network access is allowed.

