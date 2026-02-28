using DevSphere.Shared.Contracts.DTOs.AI;

namespace DevSphere.Shared.Contracts.Interfaces;

public interface IAiService
{
    Task<ChatResponse> ChatAsync(Guid userId, ChatRequest request);
    IAsyncEnumerable<string> StreamChatAsync(Guid userId, ChatRequest request, CancellationToken cancellationToken = default);
    Task<string> CompleteAsync(Guid userId, CompletionRequest request);
}
