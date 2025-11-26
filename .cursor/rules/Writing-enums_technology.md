### Technologies Explicitly Used in This Enum Documentation & Code

| # | Technology / Feature                  | Exact Usage in the Example                                                                 | Why It Was Chosen & Its Real Impact                                                                                              |
|---|---------------------------------------|--------------------------------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------|
| 1 | **C# 9.0+ Records** (implicitly supported) | The enum is a classic C# enum, but the entire framework around it heavily relies on records for entities – this enum is designed to be consumed by record-based models | Provides immutability, value-based equality, and perfect compatibility with source generators – eliminates manual DTO boilerplate   |
| 2 | **C# Enums with explicit underlying type (int)** | `public enum RequestStatus` defaults to `int`, and values are explicitly assigned `= 0, 1, 2, 3` | Guarantees stable serialization to JSON, database (EF Core), message queues, and external APIs – prevents breaking changes when reordering members |
| 3 | **System.ComponentModel.DescriptionAttribute** | `[Description("Waiting for tracking number")]` on every member                            | Critical for: <br>• Swagger/OpenAPI human-readable enum names <br>• Automatic dropdown labels in UI <br>• Audit logs & monitoring <br>• Zero-cost localization <br>→ Used by source generators and reflection tools across the entire Entekhab Framework |
| 4 | **Explicit Integer Values (0, 1, 2…)** | Every member has a hard-coded integer value                                                | Ensures forward and backward compatibility with database (tinyint/int columns), cache keys, and third-party systems – one of the most important stability decisions |
| 5 | **Dedicated .Enums Sub-Namespace**     | `Entekhab.Tax.Services.Statement.Enums`                                                    | Enforces discoverability, prevents naming conflicts, and is required by the framework’s source generators and Roslyn analyzers      |
| 6 | **XML Documentation Comments (///)**   | Full `<summary>` on enum and each member                                                   | Automatically consumed by IntelliSense, Swagger, and documentation generators – part of the framework’s “self-documenting” policy |
| 7 | **PascalCase Naming Convention**      | `WaitingForTrackingNumber`, `Finalized`, etc.                                              | Aligns with .NET Design Guidelines and is enforced by Roslyn analyzers in the solution                                          |

These are literally the only technologies/features present in the provided enum code and documentation – nothing else is used.

### Top 3 Additional Technologies You Could Realistically Add (Optional Enhancements)

| Technology                            | Short Benefit if Added                                                                                             |
|---------------------------------------|--------------------------------------------------------------------------------------------------------------------|
| `[Flags]` + bitwise combination       | Only if the enum ever needs to represent multiple states at once (rare for status enums)                         |
| `System.Text.Json` + `[JsonConverter]` custom converter | For custom serialization (e.g., serialize as string instead of number) – useful for cleaner APIs                 |
| `SmartEnum` (Ardalis.SmartEnum nuget) | Adds type-safety, methods, and FromValue/FromName patterns – eliminates need for extension methods manually     |

Only the first 7 items are actually used right now – the rest are strictly optional and not present in the current codebase.