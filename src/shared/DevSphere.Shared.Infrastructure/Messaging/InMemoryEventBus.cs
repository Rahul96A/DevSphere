using Microsoft.Extensions.Logging;

namespace DevSphere.Shared.Infrastructure.Messaging;

public class InMemoryEventBus : IEventBus
{
    private readonly ILogger<InMemoryEventBus> _logger;

    public InMemoryEventBus(ILogger<InMemoryEventBus> logger)
    {
        _logger = logger;
    }

    public Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) where T : class
    {
        _logger.LogInformation("Event published: {EventType} - {Event}", typeof(T).Name, @event);
        return Task.CompletedTask;
    }
}
