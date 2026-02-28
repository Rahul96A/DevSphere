using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace DevSphere.Workspace.Api.Hubs;

[Authorize]
public class CollaborationHub : Hub
{
    private readonly ILogger<CollaborationHub> _logger;

    public CollaborationHub(ILogger<CollaborationHub> logger)
    {
        _logger = logger;
    }

    public async Task JoinWorkspace(string workspaceId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"collab-{workspaceId}");
        await Clients.Group($"collab-{workspaceId}").SendAsync("UserJoined", Context.ConnectionId);
    }

    public async Task SendUpdate(string workspaceId, string filePath, string update)
    {
        // CRDT update broadcast
        await Clients.OthersInGroup($"collab-{workspaceId}").SendAsync("ReceiveUpdate", filePath, update);
    }

    public async Task SendCursorPosition(string workspaceId, string filePath, int line, int column)
    {
        await Clients.OthersInGroup($"collab-{workspaceId}").SendAsync("CursorMoved", Context.ConnectionId, filePath, line, column);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }
}
