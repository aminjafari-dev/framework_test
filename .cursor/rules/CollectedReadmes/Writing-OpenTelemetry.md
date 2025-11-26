# Using OpenTelemetry for Distributed Tracing and Metrics

The framework integrates with OpenTelemetry to provide distributed tracing and metrics collection. This allows you to monitor the performance and behavior of your application, especially in a microservices architecture. The `Entekhab.Core.Providers.OpenTelemetry` project simplifies this integration.

## Enabling OpenTelemetry

To enable OpenTelemetry in your service, you need to call the `AddOpenTelemetry` extension method in your `Program.cs` or `Startup.cs` file. This method reads the configuration from your `appsettings.json` and sets up the necessary collectors and exporters.

### Configuration in `Program.cs`

```csharp
var builder = WebApplication.CreateBuilder(args);

// Add and configure OpenTelemetry
builder.AddOpenTelemetry();

var app = builder.Build();
```

### Configuration in `appsettings.json`

Your `appsettings.json` file should contain an `OpenTelemetry` section to enable and configure the provider.

```json
{
  "OpenTelemetry": {
    "Name": "MyMicroserviceName",
    "IsEnable": true
  }
}
```

- **`Name`**: This is the name of your service, which will be used as the meter name. It helps in identifying the source of traces and metrics.
- **`IsEnable`**: A boolean flag to easily turn telemetry collection on or off.

## Creating Custom Metrics

Beyond the automatic instrumentation, you can create custom metrics to monitor specific aspects of your application. The `MetricManager` class is provided for this purpose.

### Conventions

- **Dependency Injection**: Inject the `IMetricManager` interface into your services, logics, or any other class where you need to record metrics.
- **Metric Registration**: Register your custom metrics once, typically in the constructor of the class that uses them.
- **Use Appropriate Metric Types**: Choose the right metric type for the data you are measuring.

### Metric Types (`MetricType`)

The following metric types are available:

- **`Counter`**: A value that only increases (e.g., number of requests processed).
- **`UpDownCounter`**: A value that can increase or decrease (e.g., number of active connections).
- **`Histogram`**: Records the distribution of a set of values (e.g., request duration).
- **`ObservableGauge`**: A value that is observed at a specific point in time (e.g., current CPU temperature).
- **`ObservableCounter`**: An observable counter.

### Example

Here is an example of how to use the `MetricManager` in a service.

```csharp
using Entekhab.Core.Providers.OpenTelemetry;
using Entekhab.Core.Providers.OpenTelemetry.Enums;

public class MyService
{
    private readonly IMetricManager _metricManager;
    private const string OrdersCreatedCounter = "orders.created.count";

    public MyService(IMetricManager metricManager)
    {
        _metricManager = metricManager;

        // Register the metric
        _metricManager.RegisterMetric(
            name: OrdersCreatedCounter,
            description: "Counts the number of orders created.",
            unit: "orders",
            type: MetricType.Counter
        );
    }

    public void CreateOrder()
    {
        // Business logic to create an order...

        // Increment the counter
        _metricManager.IncrementCounter(OrdersCreatedCounter);
    }
}
```
