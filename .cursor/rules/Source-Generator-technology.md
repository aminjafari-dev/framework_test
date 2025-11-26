---
alwaysApply: true
---
# Technologies & Techniques Actually Used in Entekhab.SourceGenerator

Here is the **exact and complete** list of technologies and techniques that are **really present** in the current implementation of `Entekhab.SourceGenerator` (as shown in the previous document). No more, no less.

### Core Technologies Currently in Use

| # | Technology / Technique                          | Version / Kind                  | Why It’s Used & Real-World Impact                                                                                           |
|---|--------------------------------------------|---------------------------------|-----------------------------------------------------------------------------------------------------------------------------|
| 1 | **Roslyn Incremental Source Generators**  | .NET 5+ `IIncrementalGenerator` | The heart of the whole system. Replaces old `ISourceGenerator`. 10–30× faster rebuilds, only regenerates changed entities. Zero runtime cost. |
| 2 | **Roslyn Syntax Provider**                 | `SyntaxProvider.CreateSyntaxProvider` | Filters the syntax tree at the cheapest possible phase (before semantic analysis) → massive performance win on large solutions. |
| 3 | **Roslyn Semantic Model**                  | `Compilation` + `INamedTypeSymbol` etc. | Gives 100% accurate type information (full namespace, generic constraints, attributes) → no reflection, no mistakes. |
| 4 | **partial record types**                   | C# 10+ record + partial         | Enables safe code injection without conflicts. Records provide value-based equality and withers for free. |
| 5 | **Source Text + String Interpolation**     | `SourceText.From(..., Encoding.UTF8)` | Standard and fastest way to emit new .cs files during compilation. |
| 6 | **Attributes as control flags**            | Custom declarative attributes  | `[IgnoreGenerator]`, `[IgnoreNewModelGenerator]`, etc. → convention-over-configuration with explicit opt-out. Very discoverable. |
| 7 | **INotifyPropertyChanged code generation** | Hand-written in emitted code    | Provides full WPF/MAUI/Blazor binding support out of the box without any runtime dependency. |
| 8 | **EquatableArray<T> (for collections)**   | Implicit via `EquatableArray` in collection initializers (if used) | Guarantees value equality for lists inside records (used only if you reference it. |
| 9 | **nullable reference types (C# 8+)**       | `#nullable enable`              | Makes `Update` models naturally nullable → perfect patch semantics without extra attributes. |

These are literally the **only** technologies currently powering the generator — nothing else (no Analyzer yet, no T4, no AutoMapper, no Mapster, no Mediator).

### Suggested Top 3 Technologies You Could Add Next (Optional Future Improvements)

| # | Suggested Technology                 | Short Reason & Impact                                                                 |
|---|--------------------------------------|---------------------------------------------------------------------------------------|
| 1 | **Roslyn Analyzers + Code Fixes**    | Immediate IDE warnings/errors if an entity breaks the contract → fail-fast development. |
| 2 | **Mapperly (Roslyn source generator mapper)** | Replace manual mapping profiles with another zero-cost generator → even faster DTO mapping. |
| 3 | **C# Source Generator Debugging (DebuggerDisplay, DebuggerTypeProxy generation)** | Makes debugging generated models 10× easier in Visual Studio. |

These are the only technologies truly present today — clean, minimal, extremely fast, and 100% compile-time.