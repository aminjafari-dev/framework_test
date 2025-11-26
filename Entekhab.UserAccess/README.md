# UserAccess Feature

## Description
The **UserAccess** feature exposes a clean-architecture compliant microservice that offers CRUD-style operations for registering, authenticating, and maintaining user profiles by username/access-code credentials. The design follows Entekhab Framework conventions (Mongo persistence, RabbitMQ messaging, Redis cache) while adding profile-image storage via the local filesystem (S3-ready abstraction).

## Architecture
- **Domain Layer**
  - `Entities/UserAccount.cs` – Aggregate root describing the persisted user object used by the source generator to emit DTOs.
  - `Enums/UserStatus.cs` – Enumeration describing allowed lifecycle states with localized descriptions.
  - `Logic/Interface/IUserAccountLogic.cs` – Contract for business workflows (registration, login, profile management).
  - `Logic/UserAccountLogic.cs` – Implements domain rules, validation, and specialized operations on top of the generic `Logic<T>` base class.
- **Data Layer**
  - `Services/Interface/IProfileStorageService.cs` – Abstraction for storing profile assets (filesystem or future S3).
  - `Services/ProfileStorageService.cs` – Local implementation that persists images under `wwwroot/uploads`.
  - `Constants/ErrorCodes.cs` – Canonical error-code definitions for observability and client contracts.
  - `Constants/PublicKeys.cs` – Redis/RabbitMQ keys referenced by caching and messaging layers.
- **Presentation Layer**
  - `Controllers/V1/UserAccountsController.cs` – Versioned API controller exposing register/login CRUD endpoints plus profile-image upload.
  - `Requests/*.cs` – Strongly-typed request DTOs for register, login, and profile update pipelines.
  - `Program.cs` – Minimal hosting file wiring Entekhab Host fluents, DI registrations, middleware pipeline, and versioning.

## Use Cases
1. **Use Case:** `RegisterAsync`
   - **Description:** Creates a new user with username/access-code credentials while enforcing uniqueness and defaults.
   - **Data Flow:** `UserAccountsController.Register` → `IUserAccountLogic.RegisterAsync` → `Logic<UserAccount>.AddAsync` → `MongoDB Persistence`.
2. **Use Case:** `LoginAsync`
   - **Description:** Authenticates a user by validating username/access-code and updates the last-login timestamp.
   - **Data Flow:** `UserAccountsController.Login` → `IUserAccountLogic.LoginAsync` → `IPersistence.FirstOrDefaultAsync` → `OperationResult`.
3. **Use Case:** `UpdateProfileAsync`
   - **Description:** Allows a user to modify personal info (display name, email, bio, status).
   - **Data Flow:** `UserAccountsController.UpdateProfile` → `IUserAccountLogic.UpdateProfileAsync` → `Logic<UserAccount>.UpdateAsync`.
4. **Use Case:** `UpdateProfileImageAsync`
   - **Description:** Persists a new profile image and updates the stored image path for the user.
   - **Data Flow:** `UserAccountsController.UploadProfileImage` → `IProfileStorageService.SaveProfileImageAsync` → `IUserAccountLogic.UpdateProfileImageAsync`.

## Data Flow
1. Client sends HTTP request (e.g., register).
2. Controller validates payload and maps it to `UserAccountModel`.
3. BLoC-equivalent logic (`IUserAccountLogic`) executes domain rules/validation.
4. Persistence layer (Mongo) stores/retrieves entities; storage service handles profile files.
5. OperationResult is returned to `ApiBaseController.ReturnResult`, producing a consistent API response envelope.

## Key Components
- **Entekhab Host & Core packages** for configuration, DI, logging, localization, and Mongo persistence.
- **ASP.NET Core 10** with API Versioning, Swagger, Serilog integration.
- **ProfileStorageService** enabling filesystem-based uploads (easily replaceable with S3 via `IS3Service`).
- **Source Generator** auto-creates `UserAccountModel`/DTOs from the `UserAccount` entity.
- **Docker & Pipeline Dockerfiles** for containerized builds targeting .NET 10.0.

