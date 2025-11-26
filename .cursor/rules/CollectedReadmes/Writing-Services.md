# Writing a Service

Services are used to perform background tasks, communicate with external services, or to provide other functionalities that don't fit into the other layers.

There are two main types of services in the Entekhab.Framework:

1.  **Scheduled Services**: These are background services that run on a schedule.
2.  **HTTP Clients**: These are services that are used to communicate with external HTTP services.

## Scheduled Services

Scheduled services are used to perform tasks on a schedule, such as inquiring about the status of statements.

### Conventions

- **Interface**: Scheduled services must implement the `IHostedService` and `IDisposable` interfaces.
- **`IHostedService`**: This interface is part of ASP.NET Core and is used for long-running background tasks.
- **`StartAsync` and `StopAsync`**: These methods are called when the application starts and stops, respectively.
- **`Timer`**: A `System.Threading.Timer` should be used to execute a task at a specified interval.
- **Dependency Injection**: Scheduled services should use dependency injection to get services like `ILogger`, `IConfiguration`, and logic interfaces.
- **Registration**: Scheduled services must be registered in the `Program.cs` file using the `AddHostedService` method.

### Example

```csharp
using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Entekhab.Tax.Services.Statement.Services
{
    public class InquirySchedullerService : IHostedService, IDisposable
    {
        private Timer? timer = null;

        public Task StartAsync(CancellationToken stoppingToken)
        {
            timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromMinutes(10));
            return Task.CompletedTask;
        }

        private void DoWork(object? state)
        {
            // ...
        }

        public Task StopAsync(CancellationToken stoppingToken)
        { 
            timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            timer?.Dispose();
        }
    }
}
```

## HTTP Clients

HTTP clients are used to communicate with external HTTP services.

### Conventions

- **Interface**: HTTP clients should implement an interface that defines their public contract.
- **`IHttpClientFactory`**: `IHttpClientFactory` should be used to create `HttpClient` instances.
- **Dependency Injection**: HTTP clients should use dependency injection to get `ILogger`, `IHttpClientFactory`, `IHttpContextAccessor`, and `IDistributedCache`.
- **Caching**: `IDistributedCache` should be used to cache responses from the external service.
- **Registration**: HTTP clients must be registered in the `Program.cs` file using the `AddHttpClient` method.

### Example

```csharp
using System.Net.Http;

namespace Entekhab.Tax.Services.Statement.Services
{
    public interface ITspInquiryClient
    {
        // ...
    }

    public class TspInquiryClient : ITspInquiryClient
    {
        private readonly HttpClient client;

        public TspInquiryClient(IHttpClientFactory httpClientFactory)
        {
            client = httpClientFactory.CreateClient("TspApi");
        }

        // ...
    }
}
```
