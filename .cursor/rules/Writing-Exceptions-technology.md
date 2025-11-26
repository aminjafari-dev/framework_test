### Comprehensive List of Technologies & Patterns Actually Used in the Provided Custom Exception Code

| # | Technology / Pattern | Exact Usage in the Code | Why It Is Used & Its Real Impact |
|-------------------------------------------------------------|------------------------------------------------|-----------------------------------------------------------------------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| 1 | **C# Language (modern versions ≥ 7.3)** | Whole file is written in C# | Foundation of the entire Entekhab Framework – enables all following features |
| 2 | **System.Exception** | Base class inheritance (`: Exception`) | The official, framework-recognized root of all exceptions in .NET. Guarantees compatibility with every .NET exception handling mechanism (try/catch, logging, middleware, serialization) |
| 3 | **[Serializable] attribute** | Applied on the exception class | Makes the exception binary-serializable. Critical for crossing AppDomain boundaries, WCF, distributed caching, Serilog/AppInsights structured logging, and production monitoring pipelines. Without it, exceptions are lost or corrupted in many real-world scenarios |
| 4 | **Exception Standard Constructors (4 overloads)** | All four constructors are explicitly implemented | Required by .NET serialization contracts and tooling. Omitting any of them breaks serialization, logging enrichers, and some testing libraries (e.g., xUnit, NUnit) |
| 5 | **SerializationInfo + StreamingContext** | Protected serialization constructor + GetObjectData override in advanced example | Part of .NET’s Exception Serialization Contract. Enables full fidelity when exceptions travel over process boundaries or are persisted in logs/databases |
| 6 | **sealed keyword** (in the improved example) | `public sealed class` | Prevents accidental inheritance of leaf exceptions → better performance (devirtualization) and clearer intent |
| 7 | **XML Documentation Comments (/// <summary>)** | Present in the improved example | Generates IntelliSense and is consumed by API documentation tools – enforces “when to throw” contract |
| 8 | **Namespace hierarchical organization** | `Entekhab.Tax.Services.Buyer.Exceptions` | Bounded Context + Domain-driven design convention → discoverability and collision avoidance |

These are literally **all** the technologies and patterns that are actually present in the code you showed – nothing has been invented or added.

### Top 3 Additional Technologies You Could Realistically Add (Optional Enhancements)

| Technology | Short Explanation & Benefit |
|-------------------------------------------------------------|----------------------------------------------------------------------------------------------|
| **Microsoft.Extensions.Logging + Exception properties** | Enrich exceptions with structured properties (e.g., BuyerId) that flow automatically into logs |
| **ErrorCode / ErrorId property (string or int)** | Enables centralized error catalog, localization, and client-side error mapping |
| **Polly-based Exception Policies** | Declarative retry/circuit-breaker policies that key off your custom exception types |

Only the 8 items in the first table are actually used right now – the rest are pure, battle-tested .NET conventions that give you production-grade, observable, and maintainable exceptions without any third-party dependency.