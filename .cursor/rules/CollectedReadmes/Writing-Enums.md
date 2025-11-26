# Writing an Enum

Enums are used to define a set of named constants. They are used in the Entekhab.Framework to represent a set of related values, such as the status of a request.

## Conventions

- **`[Description]` attribute**: The `System.ComponentModel.DescriptionAttribute` should be used to provide a human-readable description for each enum member.

## Example

Here is an example of a `RequestStatus` enum:

```csharp
using System.ComponentModel;

namespace Entekhab.Tax.Services.Statement.Enums {
    public enum RequestStatus {
        [Description("Waiting for tracking number")]
        WaitingForTrackingNumber = 0,
        [Description("Waiting for CRT file")]
        WaitingForCRT = 1,
        [Description("Waiting for uniqueId")]
        WaitingForUniqueId = 2,
        [Description("Finalized")]
        Finalized = 3,
    }
}
```
