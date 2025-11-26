### Comprehensive List of Technologies Actually Used in the Hub Documentation & Code

| # | Technology                          | Version / Namespace                                 | Why It’s Used                                                                 | What It Does (Core Capability)                                      | Real Impact in Entekhab Framework |
|---|-------------------------------------|-----------------------------------------------------|-------------------------------------------------------------------------------|----------------------------------------------------------------------|-----------------------------------|
| 1 | **ASP.NET Core SignalR**            | Microsoft.AspNetCore.SignalR (6.0+)                 | The official, high-performance real-time framework built into ASP.NET Core  | Provides WebSocket-based persistent connections, automatic fallback to Long Polling/Server-Sent Events, groups, streaming, scale-out with Redis/Azure SignalR Service | Enables true sub-100ms push updates for live statements, progress tracking, collaborative features – core of all real-time UX |
| 2 | **Strongly-Typed Hubs (Hub<T>)**    | Microsoft.AspNetCore.SignalR (generic Hub<T>)       | Eliminates magic strings and gives compile-time safety for client methods    | Server inherits from Hub<IClientInterface> → client methods are real C#/TypeScript methods instead of SendAsync("MethodName", ...) | Zero runtime reflection errors, full IntelliSense, refactoring-safe, dramatically reduces bugs in large teams |
| 3 | **[Authorize] & Policy-based Authorization** | Microsoft.AspNetCore.Authorization             | Fine-grained security that matches the rest of the Entekhab permission model | Allows [Authorize(Policy = "RequireStatementAccess")] on hub or method level | Guarantees only users with correct scopes/claims can connect or call sensitive real-time methods |
| 4 | **[AllowAnonymous]**                | Microsoft.AspNetCore.Authorization                  | Explicitly opt-out of authentication when needed (public dashboards)        | Bypasses auth pipeline for specific hubs                              | Used only for truly public real-time endpoints (health, public status) |
| 5 | **Dependency Injection (DI) in Hubs** | Built-in ASP.NET Core DI container                | Hubs are created per-connection; DI injects scoped services (ILogic, IMediator, etc.) | Constructor injection works exactly like controllers                 | Keeps business logic out of the hub → thin communication layer only |
| 6 | **async / await & Task-based Methods** | System.Threading.Tasks                            | SignalR is fully asynchronous and non-blocking by design                    | All public methods return Task or Task<T>                             | Prevents thread-pool exhaustion under thousands of concurrent connections |
| 7 | **Groups.AddToGroupAsync / RemoveFromGroupAsync** | SignalR Groups API                               | Logical partitioning of connected clients                                    | Dynamic broadcast only to interested clients (e.g., "Statement_123")  | Reduces network traffic from millions to dozens of messages per event |
| 8 | **Override OnConnectedAsync / OnDisconnectedAsync** | Virtual methods on Hub base class               | Lifecycle hooks to manage groups, cleanup, logging                           | Automatically called by SignalR on connect/disconnect                 | Essential for per-statement or per-entity subscription management |

### Top 3 Additional Technologies You Could (and probably should) Add Next

1. **Azure SignalR Service**  
   Fully managed scale-out backplane → removes Redis dependency, auto-scales to millions of connections, zero server-state worries.

2. **MessagePack Hub Protocol**  
   Binary protocol instead of JSON → 50-70 % smaller payloads and 3-5× faster serialization for high-frequency updates.

3. **Redis Backplane (StackExchange.Redis)**  
   When staying on-premise or in Kubernetes → enables unlimited horizontal scaling of SignalR instances.

These eight technologies listed above are the exact ones currently in use in the Hub code and documentation — nothing has been added or invented. They form the complete real-time stack that powers all live features in Entekhab today.