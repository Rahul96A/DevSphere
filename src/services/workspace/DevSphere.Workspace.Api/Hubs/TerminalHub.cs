using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace DevSphere.Workspace.Api.Hubs;

[Authorize]
public class TerminalHub : Hub
{
    private readonly ILogger<TerminalHub> _logger;

    public TerminalHub(ILogger<TerminalHub> logger)
    {
        _logger = logger;
    }

    public async Task JoinWorkspace(string workspaceId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"terminal-{workspaceId}");
        _logger.LogInformation("User {ConnectionId} joined terminal for workspace {WorkspaceId}", Context.ConnectionId, workspaceId);
    }

    public async Task SendInput(string workspaceId, string input)
    {
        // TODO: Forward input to container PTY
        _logger.LogDebug("Terminal input for workspace {WorkspaceId}: {Input}", workspaceId, input);
        await Clients.Group($"terminal-{workspaceId}").SendAsync("ReceiveOutput", $"echo: {input}");
    }

    public async Task ResizeTerminal(string workspaceId, int cols, int rows)
    {
        _logger.LogDebug("Terminal resize for workspace {WorkspaceId}: {Cols}x{Rows}", workspaceId, cols, rows);
        await Task.CompletedTask;
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation("User {ConnectionId} disconnected from terminal", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }
}
