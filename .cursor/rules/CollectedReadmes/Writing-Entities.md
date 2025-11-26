# Writing an Entity

Entities are the core of the business model, representing the data and behavior of the application. In the Entekhab.Framework, entities are designed to be simple, yet powerful, and are the foundation for the automatic generation of models and other boilerplate code.

## Conventions

- **Inheritance**: All entities must inherit from the `EntityBase<TKey>` class, where `TKey` is the type of the primary key.
- **Partial Records**: Entities should be defined as `partial record`s. This allows the source generator to extend the entity with additional functionality.
- **Primary Key**: Each entity must have a primary key property named `<EntityName>Id`.
- **Namespace**: The namespace for an entity should follow the pattern `Entekhab.Tax.Services.<ServiceName>.Entities`.

## Source Generation

The `Entekhab.SourceGenerator` automatically generates the following based on your entity classes:

- **Models**: `Model`, `New`, and `Update` models are generated for each entity.
- **PropertyChanged Properties**: For each field in your entity, a property is generated that raises the `PropertyChanged` event when its value changes.

### Attributes

The source generator can be controlled using the following attributes:

- **`IgnoreGenerator`**: Ignores a class or property during code generation.
- **`IgnoreModelGenerator`**: Ignores a class or property when generating models.
- **`IgnoreNewModelGenerator`**: Ignores a property when generating `New` models.
- **`IgnoreUpdateModelGenerator`**: Ignores a property when generating `Update` models.
- **`IgnorePersianDate`**: Ignores a `DateTime` property when generating a `PersianDate` property.

## Example

Here is an example of a `BuyerInformation` entity:

```csharp
using Entekhab.Core.Persistence.Domain;

namespace Entekhab.Tax.Services.Buyer.Entities {

    public partial record BuyerInformation : EntityBase<Guid> {
        public Guid BuyerInformationId { get; set; } = Guid.NewGuid();

        private string _code = string.Empty;
        private string _name = string.Empty;
        private string _nationalId = string.Empty;
        private string _economicCode = string.Empty;
        private string _postalCode = string.Empty;
        private string? _branchCode = string.Empty;
        private short _buyerType;
        private List<string> _organizationNationalIds = default!;
    }
}
```
