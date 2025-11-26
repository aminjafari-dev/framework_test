# Entekhab.DefaultTemplate1

A minimal Entekhab Framework-ready .NET 10 service template that wires all mandatory infrastructure (MongoDB, RabbitMQ, Redis, JWT, localization, and logging) while following the enforced folder structure.

## Getting Started
1. Ensure .NET 10 SDK is installed.
2. Restore dependencies:
   ```bash
   dotnet restore Entekhab.DefaultTemplate1/Entekhab.DefaultTemplate1.csproj
   ```
3. Update `appsettings.json` (connection strings, secrets, job schedules).
4. Build and run (if needed) using your preferred IDE.

## Project Layout
- `Program.cs` – entry point configured with Entekhab fluent extensions.
- `appsettings*.json` – configuration hierarchy.
- `Constants/` – shared keys and error codes.
- `Controllers/V1/` – API controllers (placeholder folder).
- `Entities/`, `Logic/`, `Services/`, etc. – clean architecture scaffolding ready for implementations.
- `Dockerfile` & `Pipeline-Dockerfile` – containerization targets using .NET 10 images.
- `NuGet.config` – authenticated feeds required for Entekhab packages.

## Notes
- Do not store real secrets in repo; use environment-specific overrides or secret stores.
- Update `ErrorCodes` ranges before adding new codes.
- Register new logic/services using feature-specific extension methods to keep `Program.cs` tidy.
