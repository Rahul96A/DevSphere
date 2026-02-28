using DevSphere.AI.Api.Providers;
using DevSphere.Shared.Contracts.Enums;

namespace DevSphere.AI.Api.Services;

public class ModelRouter
{
    private readonly IServiceProvider _serviceProvider;

    public ModelRouter(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public ILlmProvider GetProvider(AiProvider provider)
    {
        return provider switch
        {
            AiProvider.Claude => _serviceProvider.GetRequiredService<ClaudeProvider>(),
            AiProvider.OpenAI => _serviceProvider.GetRequiredService<OpenAiProvider>(),
            AiProvider.Ollama => _serviceProvider.GetRequiredService<OllamaProvider>(),
            _ => throw new ArgumentException($"Unknown provider: {provider}")
        };
    }
}
