namespace DevSphere.Workspace.Api.Services;

public interface IContainerOrchestrator
{
    Task<ContainerInfo> CreateContainerAsync(Guid workspaceId, string language);
    Task StartContainerAsync(string containerId);
    Task StopContainerAsync(string containerId);
    Task DeleteContainerAsync(string containerId);
    Task<ContainerInfo?> GetContainerInfoAsync(Guid workspaceId);
}

public record ContainerInfo(string ContainerId, string Status, string? Hostname, int? Port);

public class LocalContainerOrchestrator : IContainerOrchestrator
{
    private readonly ILogger<LocalContainerOrchestrator> _logger;

    public LocalContainerOrchestrator(ILogger<LocalContainerOrchestrator> logger)
    {
        _logger = logger;
    }

    public Task<ContainerInfo> CreateContainerAsync(Guid workspaceId, string language)
    {
        _logger.LogInformation("Creating container for workspace {WorkspaceId} with language {Language}", workspaceId, language);
        return Task.FromResult(new ContainerInfo($"local-{workspaceId}", "created", "localhost", 8080));
    }

    public Task StartContainerAsync(string containerId)
    {
        _logger.LogInformation("Starting container {ContainerId}", containerId);
        return Task.CompletedTask;
    }

    public Task StopContainerAsync(string containerId)
    {
        _logger.LogInformation("Stopping container {ContainerId}", containerId);
        return Task.CompletedTask;
    }

    public Task DeleteContainerAsync(string containerId)
    {
        _logger.LogInformation("Deleting container {ContainerId}", containerId);
        return Task.CompletedTask;
    }

    public Task<ContainerInfo?> GetContainerInfoAsync(Guid workspaceId)
    {
        return Task.FromResult<ContainerInfo?>(new ContainerInfo($"local-{workspaceId}", "running", "localhost", 8080));
    }
}
