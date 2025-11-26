# Writing a Custom Attribute

Custom attributes are a powerful way to add metadata to your code. They are used in the Entekhab.Framework to provide a declarative way to control the behavior of the framework.

## Conventions

- **Inheritance**: Custom attributes must inherit from the `System.Attribute` class.
- **`[AttributeUsage]` attribute**: Custom attributes should be decorated with the `[AttributeUsage]` attribute, which specifies how the custom attribute can be used.
- **Constructors**: Custom attributes can have constructors to accept parameters.
- **Properties**: Custom attributes can have properties to expose the values passed to the constructor.

## Example

Here is an example of a `JsonPropertyOrderAttribute` class:

```csharp
using System;

namespace Entekhab.Tax.Services.Statement.Attributes
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    sealed class JsonPropertyOrderAttribute : Attribute {

        private readonly int index;

        public JsonPropertyOrderAttribute(int index) {
            this.index = index;
        }

        public int Index {
            get { return index; }
        }
    }
}
```
