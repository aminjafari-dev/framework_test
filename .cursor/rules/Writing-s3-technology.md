### Technologies Actually Used in This S3/Object Storage Implementation

| # | Technology                  | Why It's Used & Its Impact                                                                                                   |
|---|-----------------------------|--------------------------------------------------------------------------------------------------------------------------------------|
| 1 | **MinIO Client SDK** (.NET) | Core library to communicate with any S3-compatible storage (MinIO server, AWS S3, Wasabi, etc.). Provides the actual HTTP calls, signing (AWS Signature V4), retry logic, and streaming support. Extremely high impact — without it there is no real storage access. |
| 2 | **Microsoft.Extensions.DependencyInjection** (DI container) | Registers `IObjectStorage` and the concrete provider (Minio/Aws/Memory) as singletons/transients. Enables clean inversion of control and easy swapping of providers. Fundamental for testability and loose coupling. |
| 3 | **Microsoft.Extensions.Configuration** (appsettings.json binding) | Strongly-typed configuration binding for `ObjectStorage` section. Centralizes endpoint, credentials, SSL, region, etc. Makes the application 12-factor compliant and environment-agnostic. |
| 4 | **System.IO.Stream** & **MemoryStream** | Provider-agnostic way to upload/download large files without loading everything into memory. Enables true streaming and works perfectly with MinIO/AWS chunked uploads. Critical for performance and memory efficiency. |
| 5 | **async/await & Task-based Asynchronous Pattern (TAP)** | All storage operations are fully asynchronous and non-blocking. Prevents thread-pool starvation in ASP.NET Core and dramatically improves scalability under load. |
| 6 | **CancellationToken** | Passed to every public method so callers can cancel long-running uploads/downloads (e.g., user cancels file upload). Improves responsiveness and resource cleanup. |
| 7 | **IDictionary<string, string> metadata** | Allows attaching custom key-value metadata to objects (e.g., InvoiceId, UserId, GeneratedAt). Used by many teams for search, auditing, and lifecycle policies. Very useful feature of S3 protocol. |
| 8 | **Pre-signed URLs** (GetPresignedUrlAsync) | Generates temporary, secure URLs that clients (browser/mobile) can use to download or upload directly to storage without passing through your backend. Massive performance & security win. |

### Best Alternative/Complementary Technologies You Could Add (max 3)

1. **Polly** – Resilience policies (retry, circuit-breaker, timeout) around storage calls. Greatly increases reliability when dealing with transient network issues.
2. **AWS SDK for .NET (AWSSDK.S3)** – Native provider if you run primarily on AWS; slightly better performance and more features than MinIO client when talking to real AWS S3.
3. **Scrutor** – Assembly scanning to auto-register all `IObjectStorage` providers; reduces boilerplate when you have multiple storage implementations.

These are the exact technologies present in the current implementation and the most valuable ones you could introduce next.