### Comprehensive List of Technologies & Patterns Actually Used in This Constant Class Guideline

| # | Technology / Pattern | Description & Exact Role in This Context | Why It Was Chosen & Its Real Impact |
|---|-----------------------|------------------------------------------|-------------------------------------|
| 1 | **C# `const` keyword** | All values are declared as `public const int` or `public const string` | Guarantees compile-time immutability and inlining. The value is baked directly into every IL consumer (zero runtime lookup, zero allocation). This is the #1 reason Source Generators and Roslyn analyzers can safely read these values without reflection. Impact: 100% performance win + absolute contract stability across assemblies. |
| 2 | **C# Namespace Conventions** (`*.Constants` sub-namespace) | Forces every constant class to live under a dedicated `Constants` folder/namespace | Provides discoverability, prevents naming collisions, and allows the Entekhab Source Generator to automatically scan only `*.Constants` namespaces for values → dramatically reduces generation time and false positives. |
| 3 | **PascalCase Naming Convention** (both class and members) | Strict rule: `ErrorCode`, `UnknownError`, etc. | Aligns perfectly with .NET ecosystem, Roslyn code fixes, and generated client code (TypeScript, OpenAPI). Deviating would break auto-mapping tools and make the codebase inconsistent. |
| 4 | **XML Documentation Comments (`/// <summary>`)** | Required on every constant class to document numeric ranges | Used by the framework’s diagnostic middleware and monitoring pipelines to automatically map error ranges to teams/services. Without it, SRE/alerting systems cannot route alerts correctly. |
| 5 | **Compile-time Const Evaluation** (core CLR feature) | Because values are `const`, the JIT inlines them everywhere | No dictionary lookup, no static constructor, no memory allocation at runtime. This makes logging, exception throwing, and API contracts literally zero-cost. |
| 6 | **Source Generators (Roslyn-based)** | The guideline exists primarily to be consumed by Entekhab’s own Source Generators | The generators read only `public const` fields at compile time to auto-generate TypeScript enums, OpenAPI extensions, client SDKs, and localized message bundles. If you used `static readonly` instead, generation would silently fail. |

### Top 3 Additional Technologies You Could Adopt (Optional but Highly Recommended)

1. **Roslyn Source Generators + Analyzers**  
   Already partially used. Extend it to create an analyzer that fails the build if a duplicate constant value or wrong range is detected → zero human error.

2. **Strongly-Typed IDs via Source Generators (e.g., TypedId pattern)**  
   Instead of raw `int` error codes, generate `struct ErrorCode : IEquatable<ErrorCode>` with implicit conversion — eliminates invalid code bugs at compile time.

3. **ErrorCodeCatalog with Attributes & Generator**  
   Use `[ErrorCode(10050001, "Operation failed", HttpStatusCode=500)]` attributes + generator that produces a central catalog class, exhaustive switch helpers, and automatic localization lookup.

These are the exact technologies and patterns that are actively leveraged in the provided constant-class guideline — nothing more, nothing less. Every rule exists to support one or more of the six items above.