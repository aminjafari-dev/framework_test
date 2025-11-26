# Program.cs

The `Program.cs` file is the entry point of the application. It is responsible for configuring and running the application.

## Structure

The `Program.cs` file is divided into two main parts:

1.  **Service Configuration**: This is where all the services are registered with the dependency injection container.
2.  **Application Configuration**: This is where the HTTP request pipeline is configured.

## Service Configuration

The Entekhab.Framework provides a fluent API for configuring the services. The following is a list of the most important configuration methods:

- **`ApplicationSettingConfiguration()`**: Configures the application settings.
- **`AddLocalizationConfig()`**: Configures localization.
- **`UseMongoDb()`**: Configures and registers MongoDB.
- **`AddLogicService()`**: Registers the logic services.
- **`AddJwtAuthorization()`**: Configures JWT-based authorization.
- **`AddRedisCacheExtension()`**: Configures and registers Redis cache.
- **`AddRabbitMQConnection()`**: Configures and registers RabbitMQ.
- **`WebConfiguration()`**: Configures the web application.

### Registering Services

In addition to the fluent API, you also need to manually register your services, publishers, and consumers.

- **Services**: Services should be registered with the `AddScoped`, `AddTransient`, or `AddSingleton` methods. Hosted services should be registered with `AddHostedService`.
- **Publishers**: Publishers should be registered with `AddScoped`.
- **Consumers**: Consumers should be registered with the `AddRMQConsumer` extension method.

## Application Configuration

The application is configured using the `Use...` extension methods. The following is a list of the most important configuration methods:

- **`UseSwagger()`**: Enables the Swagger middleware.
- **`UseSwaggerUI()`**: Enables the Swagger UI middleware.
- **`UseCors()`**: Enables CORS.
- **`UseRouting()`**: Enables routing.
- **`UseAuthorization()`**: Enables authorization.
- **`UseAuthentication()`**: Enables authentication.
- **`MapControllers()`**: Maps the controllers.
- **`MapHub<THub>()`**: Maps a SignalR hub.

## Example

```csharp
WebApplicationBuilder builder = WebApplication.CreateBuilder(args)
    .ApplicationSettingConfiguration()
    .AddLocalizationConfig()
    .UseMongoDb()
    .AddLogicService();

// ... register other services

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseRouting();

app.UseAuthorization();
app.UseAuthentication();

app.MapControllers();

app.Run();
```
