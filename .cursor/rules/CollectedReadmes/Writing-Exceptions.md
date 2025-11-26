# Writing a Custom Exception

Custom exceptions are used to represent specific error conditions in the application. They allow you to handle different types of errors in a more granular way.

## Conventions

- **Inheritance**: Custom exceptions must inherit from the `System.Exception` class.
- **`[Serializable]` attribute**: Custom exceptions should be decorated with the `[Serializable]` attribute. This allows them to be serialized and deserialized.
- **Constructors**: Custom exceptions should provide the standard constructors for exceptions:
    - A default constructor.
    - A constructor that takes a message.
    - A constructor that takes a message and an inner exception.
    - A protected constructor for serialization.

## Example

Here is an example of a `TspException` class:

```csharp
using System;

namespace Entekhab.Tax.Services.Statement.Exceptions
{
    [Serializable]
    public class TspException : Exception
    {
        public TspException() { }
        public TspException(string message) : base(message) { }
        public TspException(string message, Exception inner) : base(message, inner) { }
        protected TspException(
          System.Runtime.Serialization.SerializationInfo info,
          System.Runtime.Serialization.StreamingContext context)
        { }
    }
}
```
