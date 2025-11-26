# Writing an Extension Method

Extension methods are a powerful feature of C# that allow you to add new methods to existing types without modifying them. They are used in the Entekhab.Framework to provide a fluent and intuitive API for configuring and using various services.

## Conventions

- **Static Class**: Extension methods must be defined in a static class.
- **`this` keyword**: The first parameter of an extension method must be the type that you want to extend, and it must be preceded by the `this` keyword.

## Example

Here is an example of an extension method that adds Redis caching to the application:

```csharp
using Microsoft.Extensions.Hosting;

namespace Entekhab.Tax.Services.Statement.Extensions;

public static class RedisExtensions
{
    public static IHostApplicationBuilder AddRedisCacheExtension(this IHostApplicationBuilder builder)
    {
        // ...
        return builder;
    }
}
```
