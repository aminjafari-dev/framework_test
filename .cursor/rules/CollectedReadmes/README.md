# Entekhab.Framework

Entekhab.Framework is a comprehensive, modular framework for building modern, scalable, and maintainable .NET applications. It provides a rich set of features and tools to accelerate development and improve code quality.

## Table of Contents

- [Core Modules](#core-modules)
  - [Extensions](#extensions)
  - [Global](#global)
  - [Logics](#logics)
  - [Persistence](#persistence)
  - [Hosting](#hosting)
- [Providers](#providers)
  - [Kafka](#kafka)
  - [ELK](#elk)
  - [Messaging](#messaging)
  - [OpenTelemetry](#opentelemetry)
  - [RabbitMQ](#rabbitmq)
  - [RedisFIFOQueue](#redisfifoqueue)
  - [S3](#s3)
  - [Service Discovery](#service-discovery)
- [3rd Party Integrations](#3rd-party-integrations)
  - [Keycloak](#keycloak)
- [Source Generators](#source-generators)

## Core Modules

### Extensions

The [Entekhab.Core.Extensions](./01.%20Core/Extensions/Entekhab.Core.Extensions/README.md) project provides a collection of extension methods to simplify common tasks and improve code readability.

### Global

The [Entekhab.Global](./01.%20Core/Global/Entekhab.Global/README.md) project provides global functionalities that can be used across the framework, including configuration, localization, serialization, and error handling.

### Logics

The [Entekhab.Core.Logics](./01.%20Core/Logics/Entekhab.Core.Logics/README.md) project forms the business logic layer of the framework, providing a structured way to manage and operate on data.

### Persistence

The [Entekhab.Core.Persistence](./01.%20Core/Persistences/Entekhab.Core.Persistence/README.md) project provides the core persistence layer for the framework, defining the interfaces and base classes for data access. It also includes drivers for [Entity Framework](./01.%20Core/Persistences/Entekhab.Core.Persistence.Driver.EF/README.md) and [MongoDB](./01.%20Core/Persistences/Entekhab.Core.Persistence.Driver.MongoDB/README.md).

### Hosting

The [Entekhab.Host](./01.%20Core/Hosting/Entekhab.Host/README.md) and [Entekhab.Host.Web](./01.%20Core/Hosting/Entekhab.Host.Web/README.md) projects provide hosting configurations and base classes for building web applications with the framework.

## Providers

### Kafka

The [Entekhab.Core.Providers.Kafka](./01.%20Core/Providers/Kafka/Entekhab.Core.Providers.Kafka/README.md) project provides a Kafka provider for the framework, allowing applications to produce and consume messages from a Kafka cluster.

### ELK

The [Entekhab.Core.Providers.ELK](./01.%20Core/Providers/LoggingProvider/Entekhab.Core.Providers.ELK/README.md) project provides an ELK (Elasticsearch, Logstash, Kibana) provider for the framework, allowing applications to send logs to an Elasticsearch cluster.

### Messaging

The [Entekhab.Core.Providers.Messaging](./01.%20Core/Providers/Messaging/Entekhab.Core.Providers.Messaging/README.md) project provides a messaging provider for the framework, allowing applications to send emails and notifications.

### OpenTelemetry

The [Entekhab.Core.Providers.OpenTelemetry](./01.%20Core/Providers/OpenTelemetry/Entekhab.Core.Providers.OpenTelemetry/README.md) project provides an OpenTelemetry provider for the framework, allowing applications to collect and export telemetry data (metrics and traces).

### RabbitMQ

The [Entekhab.Core.Providers.RabbitMQ](./01.%20Core/Providers/RabbitMQ/Entekhab.Core.Providers.RabbitMQ/README.md) project provides a RabbitMQ provider for the framework, allowing applications to produce and consume messages from a RabbitMQ cluster.

### RedisFIFOQueue

The [Entekhab.Core.Providers.RedisFIFOQueue](./01.%20Core/Providers/RedisFIFOQueue/Entekhab.Core.Providers.RedisFIFOQueue/README.md) project provides a Redis-based FIFO (First-In, First-Out) queue implementation for the framework.

### S3

The [Entekhab.Core.S3](./01.%20Core/Providers/S3/Entekhab.Core.S3/README.md) and [Entekhab.Core.S3.Minio](./01.%20Core/Providers/S3/Entekhab.Core.S3.Minio/README.md) projects provide an S3-compatible object storage implementation, with a specific driver for Minio.

### Service Discovery

The [Entekhab.Core.Providers.ServiceDiscovery](./01.%20Core/Providers/ServiceDiscoveries/Entekhab.Core.Providers.ServiceDiscovery/README.md) and [Entekhab.Core.Providers.Consul](./01.%20Core/Providers/ServiceDiscoveries/Entekhab.Core.Providers.Consul/README.md) projects provide a service discovery implementation, with a specific driver for Consul.

## 3rd Party Integrations

### Keycloak

The [Entekhab.Keycloak.AdminOperations](./02.%203rdParties/Entekhab.Keycloak.AdminOperations/README.md) project provides a client for interacting with the Keycloak Admin API, allowing you to manage users, roles, and other Keycloak entities programmatically.

## Source Generators

The [Entekhab.SourceGenerator](./98.%20Source%20Generators/Entekhab.SourceGenerator/README.md) project provides a source generator that automatically creates models and other boilerplate code based on your entity classes.