
# Entekhab.Keycloak.AdminOperations

This project provides a client for interacting with the Keycloak Admin API, allowing you to manage users, roles, and other Keycloak entities programmatically.

## Features

### 1. Keycloak Token Service

The `KeycloakTokenService` class provides a way to obtain an access token from Keycloak.

**Methods:**

- **`GetAccessToken`**: Gets an access token from Keycloak using either client credentials or a username and password.

### 2. User REST API

The `UserRestApi` class provides a client for the Keycloak User REST API.

**Interfaces:**

- **`IUserRestApi`**: An interface that defines the contract for the `UserRestApi` class.

**Methods:**

- **`Count`**: Counts the number of users.
- **`GetAll`**: Gets a list of users.
- **`Remove`**: Removes a user.
- **`GetUser`**: Gets a user by their ID.
- **`GetUserGroupCount`**: Gets the number of groups a user is a member of.
- **`LogOut`**: Logs out a user.
- **`Update`**: Updates a user.
- **`Create`**: Creates a new user.
- **`PhoneNumberExists`**: Checks if a phone number exists.
- **`ResetPasswordAsync`**: Resets a user's password.
- **`ImportUsersFromExcel`**: Imports users from an Excel file.

### 3. Admin REST API

The `AdminRestApi` class provides a client for the Keycloak Admin REST API.

**Interfaces:**

- **`IAdminRestApi`**: An interface that defines the contract for the `AdminRestApi` class.

**Methods:**

- **`RemoveAttackDetection`**: Removes attack detection for a realm or a user.
- **`AttackDetected`**: Checks if an attack is detected for a user.

### 4. Models

The project includes a comprehensive set of models for representing Keycloak entities, such as:

- `KeycloakUserModel`
- `KeycloakSettingModel`
- `KeycloakAccessTokenModel`
- `Credential`
- `FederatedIdentity`
- `ClientConsents`
- `SocialLink`
- `UserProfileMetadata`
