### Technologies Actually Used in This OpenTelemetry Integration

| # | Technology                  | Exact Role in the Current Implementation                                      | Why It Was Chosen & Its Real Impact                                                                 |
|---|-----------------------------|-------------------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------|
| 1 | **OpenTelemetry (.NET SDK)**| Core library for tracing, metrics, and context propagation                   | Industry-standard, vendor-agnostic observability framework. Replaces deprecated OpenTracing/OpenCensus. 100% future-proof and supported by CNCF. |
| 2 | **ASP.NET Core Automatic Instrumentation** | Auto-creates spans for incoming HTTP requests, HttpClient outgoing calls, EF Core queries, etc. | Zero-code instrumentation → you get ~80% of traces for free. Huge productivity win and eliminates human error. |
| 3 | **OTLP (OpenTelemetry Protocol)** | Default exporter (gRPC + HTTP/protobuf) used by `AddOpenTelemetry()` extension | De-facto standard protocol accepted by Jaeger, Zipkin, Tempo, SigNoz, Honeycomb, Lightstep, New Relic, Datadog, etc. One exporter works everywhere. |
| 4 | **Jaeger Thrift Agent exporter** | Optional UDP exporter configured via `JaegerAgentHost/Port`                     | Extremely low overhead for local/dev environments and still widely used in many companies. |
| 5 | **System.Diagnostics.Activity** | Used internally by OpenTelemetry for trace context propagation               | Native .NET correlation mechanism (W3C trace-context compliant). Guarantees traceparent/trace-state headers flow correctly across services. |
| 6 | **Microsoft.Extensions.Hosting + Extension Methods** | `builder.AddOpenTelemetry()` is an extension on `WebApplicationBuilder`      | Keeps startup code clean and declarative → aligns perfectly with minimal APIs and .NET 6+ hosting model. |
| 7 | **Meter API + Instruments (Counter, Histogram, ObservableGauge, etc.)** | All custom metrics are created via OpenTelemetry native instruments          | Strongly-typed, high-performance, and automatically exported with correct cardinality and units. |
| 8 | **Dependency Injection (IMetricManager abstraction)** | Framework injects a thin wrapper instead of raw Meter instances              | Prevents magic strings, guarantees metric registration happens only once, and makes unit testing/mocking trivial. |

These are literally the only technologies present in the current implementation — nothing else has been added.

### Top 3 Additional Technologies You Could Realistically Add Next (Highly Recommended)

| Technology                  | Short Description & Benefit                                                                 |
|-----------------------------|---------------------------------------------------------------------------------------------|
| 1 **OpenTelemetry Collector** | Central agent that receives, processes, batches, and forwards telemetry. Reduces cardinality, adds sampling, encryption, and routing. Essential for production. |
| 2 **Prometheus Exporter + Grafana** | Add Prometheus remote-write or scraping exporter → instantly get beautiful dashboards and alerting on all your custom metrics. |
| 3 **Autometric / Semantic Conventions** | Use `SemanticConventions` constants and automatic attributes (http.route, db.statement, etc.) → your traces become instantly compatible with every observability vendor’s dashboards. |

These three additions would take the current integration from “great for development” to “enterprise-grade production observability” with almost zero extra code.