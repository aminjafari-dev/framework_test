# Writing a Logic Class

The Logic layer is the heart of the business application. It contains the business rules, and orchestrates the interaction between the controllers and the persistence layer.

## Conventions

- **Inheritance**: Logic classes must inherit from the `Logic<TModel, TEntity, TKey>` class.
- **Interfaces**: Each logic class must implement an interface that defines its public contract. The interface should be placed in the `Logics\Interfaces` directory.
- **Dependency Injection**: Services like `IPersistence`, `IConfiguration`, `ILogger`, `IStringLocalizer`, and other logic interfaces should be injected into the logic class's constructor.
- **Business Logic**: The logic class should contain the core business logic of the service.
- **CRUD Operations**: The base `Logic` class provides a rich set of CRUD operations, such as `GetData`, `Count`, `AddNewAsync`, `UpdateAsync`, and `DeleteAsync`.

## Key Features

The base `Logic` class provides several extension points to add custom logic.

### Events

You can subscribe to events to perform actions before and after data is persisted. This is useful for tasks like auditing, sending notifications, or updating related data.

**Single Operations:**
- `BeforeSave`: Triggered before an entity is added or updated.
- `AfterSave`: Triggered after an entity has been added or updated.
- `BeforeAdd`: Triggered before a new entity is added.
- `AfterAdd`: Triggered after a new entity has been added.
- `BeforeUpdate`: Triggered before an entity is updated.
- `AfterUpdate`: Triggered after an entity has been updated.
- `BeforeDelete`: Triggered before an entity is deleted.
- `AfterDelete`: Triggered after an entity has been deleted.

**Bulk Operations:**
- `BeforeBulkSave`
- `AfterBulkSave`
- `BeforeBulkAdd`
- `AfterBulkAdd`
- `BeforeBulkUpdate`
- `AfterBulkUpdate`
- `BeforeBulkDelete`
- `AfterBulkDelete`

To use these events, you can override the corresponding `On...` method (e.g., `OnBeforeAdd`) or subscribe to the event in the constructor of your logic class.

### Validation

You can add custom validation logic by overriding the `Validation` method. This method is called before adding or updating an entity.

```csharp
protected override bool Validation(TModel item, List<string>? validationMessages)
{
    if (string.IsNullOrWhiteSpace(item.Name))
    {
        validationMessages?.Add("Name cannot be empty.");
        return false;
    }
    return base.Validation(item, validationMessages);
}
```

### Model Modification

You can modify the model before it is processed by overriding the `ModelModification` method. This is useful for setting default values or transforming data.

```csharp
protected override TModel ModelModification(TModel item)
{
    item.LastModified = DateTime.UtcNow;
    return base.ModelModification(item);
}
```

## Example

Here is an example of a `BuyerInformationLogic` class:

```csharp
using Entekhab.Core.Logics;
using Entekhab.Core.Persistence.Interfaces;
using Entekhab.Tax.Services.Buyer.Entities;
using Entekhab.Tax.Services.Buyer.Logics.Interfaces;
using Entekhab.Tax.Services.Buyer.Models;

namespace Entekhab.Tax.Services.Buyer.Logics
{
	public class BuyerInformationLogic : Logic<BuyerInformationModel, BuyerInformation, Guid>, IBuyerInformationLogic
	{
		public BuyerInformationLogic(IPersistence<BuyerInformation, Guid> persistenceService, ILogger<BuyerInformationLogic> logger, IStringLocalizer<LogicLocalizer> localizer) 
            : base(persistenceService, logger, localizer)
		{
			// Subscribe to an event
            BeforeAdd += OnBeforeBuyerInformationAdd;
		}

        private void OnBeforeBuyerInformationAdd(EntekhabEntityEventArgs<BuyerInformationModel, BuyerInformation, Guid> entity)
        {
            // Perform some action before adding a new buyer
        }

		// ... business logic methods
	}
}
```

And its corresponding interface:

```csharp
using Entekhab.Core.Logics;
using Entekhab.Tax.Services.Buyer.Entities;
using Entekhab.Tax.Services.Buyer.Models;

namespace Entekhab.Tax.Services.Buyer.Logics.Interfaces
{
	public interface IBuyerInformationLogic : ILogic<BuyerInformationModel, BuyerInformation, Guid>
	{
		// ... additional methods
	}
}
```
