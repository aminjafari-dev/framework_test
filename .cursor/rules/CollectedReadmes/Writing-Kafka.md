# Writing Kafka Producers and Consumers

This document describes how to create and use Kafka producers and consumers within the framework. The `Entekhab.Core.Providers.Kafka` project provides a managed way to interact with a Kafka cluster.

## Writing a Kafka Producer

Producers are used to send messages to a Kafka topic.

### Conventions

- **Interface**: Each producer should ideally have an interface defining its contract.
- **Dependency Injection**: Producers should use dependency injection to get an `IKafkaProducer<TKey, TValue>` instance.
- **Registration**: Producers must be registered in the `Program.cs` or `Startup.cs` file using the `AddKafkaProducer` extension method.
- **`IDisposable`**: Producers should implement `IDisposable` to properly dispose of the underlying Kafka producer.

### Example

Here is an example of a generic Kafka publisher:

```csharp
using Entekhab.Core.Providers.Kafka.Interfaces;

public interface IMyKafkaPublisher<TKey, TValue>
{
    Task PublishMessageAsync(string topic, TKey key, TValue value);
}

public class MyKafkaPublisher<TKey, TValue> : IMyKafkaPublisher<TKey, TValue>, IDisposable
{
    private readonly IKafkaProducer<TKey, TValue> _producer;

    public MyKafkaPublisher(IKafkaProducer<TKey, TValue> producer)
    {
        _producer = producer ?? throw new ArgumentNullException(nameof(producer));
    }

    public Task PublishMessageAsync(string topic, TKey key, TValue value)
    {
        return _producer.SendMessageAsync(topic, key, value);
    }

    public void Dispose()
    {
        (_producer as IDisposable)?.Dispose();
        GC.SuppressFinalize(this);
    }
}
```

## Writing a Kafka Consumer

Consumers are responsible for processing messages from a Kafka topic.

### Conventions

- **Interface**: Each consumer processor must implement the `IKafkaConsumerProcessor<TMessage>` interface.
- **Dependency Injection**: Consumers should use dependency injection for any required services, such as a logger or business logic classes.
- **Registration**: Consumers must be registered in the `Program.cs` file using the `AddKafkaConsumer` extension method, specifying the processor, message type, key type, topic, and consumer group.
- **`ProcessMessageAsync` method**: This method is the entry point for processing messages received from the topic.

### Example

Here is an example of a `MyConsumerProcessor` class:

```csharp
using Entekhab.Core.Providers.Kafka.Interfaces;
using MyProject.Models; // Assuming MyMessage model exists here
using MyProject.Logics.Interfaces; // Assuming IMyLogic exists here

namespace MyProject.Consumers;

public class MyConsumerProcessor : IKafkaConsumerProcessor<MyMessage>
{
    private readonly ILogger<MyConsumerProcessor> _logger;
    private readonly IMyLogic _logic;

    public MyConsumerProcessor(ILogger<MyConsumerProcessor> logger, IMyLogic logic)
    {
        _logger = logger;
        _logic = logic;
    }

    public Task ProcessMessageAsync(MyMessage message)
    {
        try
        {
            var result = _logic.Process(message);
            if (!result.IsSuccessful)
            {
                _logger.LogError("Error processing message: {AllMessages}", result.AllMessages);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unknown error occurred while processing the message.");
            throw;
        }
        return Task.CompletedTask;
    }
}
```

## Configuration

To use the Kafka producer and consumer, you need to configure them in your `Program.cs` or `Startup.cs`.

```csharp
// 1. Add a Kafka producer for string keys and values
builder.AddKafkaProducer<string, string>();

// 2. Register your custom publisher that uses the producer
builder.Services.AddScoped(typeof(IMyKafkaPublisher<,>), typeof(MyKafkaPublisher<,>));

// 3. Add a Kafka consumer with its processor
// This will listen on "my-topic" with the group "my-group"
builder.AddKafkaConsumer<MyConsumerProcessor, MyMessage, string>("my-topic", "my-group");
```

## Serialization

The framework provides generic JSON serializer and deserializer for Kafka messages, which are used by default when you register the producer and consumer.

- **`GenericJsonSerializer<T>`**: Serializes objects to a JSON string.
- **`GenericJsonDeserializer<T>`**: Deserializes a JSON string to an object of type `T`.

If you need custom serialization, you can implement your own `ISerializer<T>` and `IDeserializer<T>` from the `Confluent.Kafka` library and configure them accordingly.
