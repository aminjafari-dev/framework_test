# Writing a Constant Class

Constant classes are used to store a set of related constant values. They are used in the Entekhab.Framework to provide a centralized place to store all the error codes, information codes, and other constant values used in the application.

## Conventions

- **`public class`**: Constants should be defined in a `public class`.
- **`public const`**: Each constant should be defined as a `public const`.
- **Naming Convention**: The class name should be in PascalCase (e.g., `ErrorCode`), and the constant names should also be in PascalCase (e.g., `UnknownError`).

## Example

Here is an example of an `ErrorCode` class:

```csharp
namespace Entekhab.Tax.Services.Statement.Constants;

public class ErrorCode
{
    public const int UnknownError = 10030000;
    public const int InvalidNationalId = 10031001;
    // ... other error codes
}
```
