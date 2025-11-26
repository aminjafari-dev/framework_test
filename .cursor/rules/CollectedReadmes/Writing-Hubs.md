# Writing a Hub

Hubs are the core of the real-time communication functionality in the Entekhab.Framework. They are used to create a persistent connection between the client and the server, allowing the server to push content to clients instantly.

## Conventions

- **Inheritance**: Hubs must inherit from the `Microsoft.AspNetCore.SignalR.Hub` class.
- **Authorization**: Hubs can be secured using the `[Authorize]` attribute, or can allow anonymous access using the `[AllowAnonymous]` attribute.
- **Methods**: Hubs can define methods that can be called by clients. These methods can then call methods on the clients, allowing for real-time communication.

## Example

Here is an example of a `SignalRHub` class:

```csharp
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace Entekhab.Tax.Services.Statement.Hubs
{
	[AllowAnonymous]
	public class SignalRHub : Hub
	{
		public async Task SendMessage(string user, string message)
		{
			await Clients.All.SendAsync("ReceiveMessage", user, message);
		}
	}
}
```
