
# Entekhab.Global

This project provides global functionalities that can be used across the framework, including configuration, localization, serialization, and error handling.

## Features

### 1. Application Settings

The `ApplicationSettings` class defines the application's configuration properties.

**Properties:**

- **`Title`**: The title of the application.
- **`Name`**: The name of the application.
- **`Theme`**: The current theme of the application.
- **`Languages`**: An array of supported languages.
- **`UICulture`**: The UI culture of the application.
- **`Culture`**: The culture of the application.
- **`MainDomain`**: The main domain of the application.

**Usage:**

These settings can be bound from a configuration file (e.g., `appsettings.json`) and accessed throughout the application.

### 2. JSON Converters

The `DictionaryStringObjectJsonConverter` class provides a custom `JsonConverter` for deserializing dictionaries with string keys and object values.

**Usage:**

This converter can be added to the `JsonSerializerOptions` to handle complex dictionary deserialization scenarios.

```csharp
var options = new JsonSerializerOptions();
options.Converters.Add(new DictionaryStringObjectJsonConverter());
var dictionary = JsonSerializer.Deserialize<Dictionary<string, object?>>(json, options);
```

### 3. Localization

The `GlobalSharedLocalizer` class provides a shared localization service that can be used to access resources from multiple assemblies.

**Interfaces:**

- **`ISharedLocalizer`**: An interface that extends `IStringLocalizer` for shared localization.

**Usage:**

The `GlobalSharedLocalizer` can be injected into services and controllers to provide localized strings.

```csharp
public class MyService
{
    private readonly ISharedLocalizer _localizer;

    public MyService(ISharedLocalizer localizer)
    {
        _localizer = localizer;
    }

    public string GetGreeting()
    {
        return _localizer["HelloWorld"];
    }
}
```

### 4. Error Handling

The `ErrorViewModel` class represents a model for displaying error information.

**Properties:**

- **`Title`**: The title of the error.
- **`ShortDescription`**: A short description of the error.
- **`Description`**: A detailed description of the error.
- **`Reasons`**: A list of reasons for the error.
- **`Code`**: The error code.
- **`RequestId`**: The request ID associated with the error.

**Usage:**

This model can be used to display a user-friendly error page.

### 5. JSON Naming Policies

The `KebabCasePropertyNamingPolicy` and `SnakeCasePropertyNamingPolicy` classes provide custom `JsonNamingPolicy` implementations for serializing property names to kebab-case and snake_case, respectively.

**Usage:**

These policies can be set in the `JsonSerializerOptions` to control the naming convention of serialized JSON.

```csharp
// Kebab-case
var options = new JsonSerializerOptions
{
    PropertyNamingPolicy = new KebabCasePropertyNamingPolicy()
};
var json = JsonSerializer.Serialize(myObject, options);

// Snake-case
var options = new JsonSerializerOptions
{
    PropertyNamingPolicy = new SnakeCasePropertyNamingPolicy()
};
var json = JsonSerializer.Serialize(myObject, options);
```
