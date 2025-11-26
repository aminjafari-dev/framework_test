# Source Generator

The `Entekhab.SourceGenerator` is a powerful tool that automates the creation of models and other boilerplate code based on your entity classes. This helps to reduce development time and improve code consistency.

## Features

### 1. Auto Model Generator

The `AutoModelGenerator` is an incremental generator that automatically generates the following:

- **PropertyChanged Properties**: For each field in your entity, a property is generated that raises the `PropertyChanged` event when its value changes.
- **Models**: For each entity, a `Model` class is generated that inherits from `ModelBase<TEntity, TKey>`. This model includes properties for each field in the entity, as well as a `Deconstruct` method.
- **New and Update Models**: For each entity, `New` and `Update` models are generated that can be used for creating and updating entities.

### 2. Attributes

The source generator can be controlled using the following attributes:

- **`IgnoreGenerator`**: Ignores a class or property during code generation.
- **`IgnoreModelGenerator`**: Ignores a class or property when generating models.
- **`IgnoreNewModelGenerator`**: Ignores a property when generating `New` models.
- **`IgnoreUpdateModelGenerator`**: Ignores a property when generating `Update` models.
- **`IgnorePersianDate`**: Ignores a `DateTime` property when generating a `PersianDate` property.

### 3. Helpers


The project includes the following helper classes:

- **`BaseClassFinder`**: A syntax receiver that finds all classes that inherit from a specific base class.
- **`StringExtensions`**: A set of extension methods for converting strings to PascalCase and camelCase.

## Usage

To use the source generator, simply add it to your project and create entity classes that inherit from `EntityBase<TKey>`. The source generator will automatically generate the corresponding models and other code.
