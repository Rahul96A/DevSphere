namespace DevSphere.AI.Api.Providers;

public interface ILlmProvider
{
    string ProviderName { get; }
    Task<LlmResponse> GenerateAsync(LlmRequest request, CancellationToken cancellationToken = default);
    IAsyncEnumerable<string> StreamAsync(LlmRequest request, CancellationToken cancellationToken = default);
}

public record LlmRequest(
    string Model,
    List<LlmMessage> Messages,
    int MaxTokens = 4096,
    double Temperature = 0.7);

public record LlmMessage(string Role, string Content);

public record LlmResponse(string Content, string Model, int InputTokens, int OutputTokens);
