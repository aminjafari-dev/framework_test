# appsettings.json

The `appsettings.json` file is used to store the configuration settings for the application. It is a JSON file that contains a set of key-value pairs.

## Structure

The `appsettings.json` file is divided into several sections, each of which contains a set of related configuration settings.

### Application

This section contains general information about the application, such as its name, title, and theme.

### Logging

This section contains the configuration settings for logging.

### Serilog

This section contains the configuration settings for Serilog, which is a popular logging framework for .NET.

### ElasticSearch

This section contains the configuration settings for Elasticsearch, which is used for logging and monitoring.

### Cache

This section contains the configuration settings for caching. The Entekhab.Framework supports Redis as a distributed cache.

### TaxAPi

This section contains the configuration settings for the Tax API, such as the base URLs for the different services.

### MongoDB

This section contains the configuration settings for MongoDB, such as the connection string and the database name.

### Identity

This section contains the configuration settings for Identity, which is used for authentication and authorization.

### RabbitMQ

This section contains the configuration settings for RabbitMQ, which is used for asynchronous messaging.

### Jwt

This section contains the configuration settings for JWT (JSON Web Token), which is used for authentication.

### Scheduled Services

This file also contains the configuration settings for the scheduled services, such as `InquiryScheduleService` and `SendToSAPSchedullerService`. These sections contain settings like the due time and whether the service is active.

## Example

```json
{
  "Application": {
    "Title": "My Application",
    "Name": "My-App"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  },
  "MongoDB": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "My-App-DB"
  },
  "RabbitMQ": {
    "Host": "localhost"
  }
}
```
