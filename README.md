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
2. Edit `appsettings.json` (or use environment variables / user secrets). Example section:
