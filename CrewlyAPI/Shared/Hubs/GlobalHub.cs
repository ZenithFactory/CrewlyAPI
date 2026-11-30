using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace CrewlyAPI.Shared.Hubs;

[Authorize]
public partial class GlobalHub : Hub<IGlobalHubClient>
{
    /// <summary>
    /// SignalR automatically maps the connected client to a User ID using the 'sub' or 'NameIdentifier' claim from the JWT token.
    /// No manual group assignment is required for private user messaging.
    /// </summary>
    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();
    }
}