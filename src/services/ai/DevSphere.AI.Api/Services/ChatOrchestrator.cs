using DevSphere.AI.Api.Data;
using DevSphere.AI.Api.Providers;
using DevSphere.Shared.Contracts.DTOs.AI;
using DevSphere.Shared.Contracts.Enums;
using DevSphere.Shared.Contracts.Models;
using System.Runtime.CompilerServices;

namespace DevSphere.AI.Api.Services;

public class ChatOrchestrator
{
    private readonly AiDbContext _context;
    private readonly ModelRouter _modelRouter;
    private readonly ContextBuilder _contextBuilder;
    private readonly ILogger<ChatOrchestrator> _logger;

    public ChatOrchestrator(AiDbContext context, ModelRouter modelRouter, ContextBuilder contextBuilder, ILogger<ChatOrchestrator> logger)
    {
        _context = context;
        _modelRouter = modelRouter;
        _contextBuilder = contextBuilder;
        _logger = logger;
    }

    public async Task<ChatResponse> ChatAsync(Guid userId, ChatRequest request)
    {
        var provider = _modelRouter.GetProvider(request.Provider);
        var systemContext = await _contextBuilder.BuildContextAsync(request.WorkspaceId, request.Message);

        var conversation = request.ConversationId.HasValue
            ? await _context.Conversations.FindAsync(request.ConversationId.Value)
            : null;

        if (conversation == null)
        {
            conversation = new AiConversation
            {
                WorkspaceId = request.WorkspaceId,
                UserId = userId,
                Model = request.Model ?? GetDefaultModel(request.Provider),
                Title = request.Message.Length > 50 ? request.Message[..50] + "..." : request.Message
            };
            _context.Conversations.Add(conversation);
        }

        var messages = new List<LlmMessage>
        {
            new("system", systemContext),
            new("user", request.Message)
        };

        var llmRequest = new LlmRequest(
            conversation.Model,
            messages,
            MaxTokens: 4096);

        var llmResponse = await provider.GenerateAsync(llmRequest);

        // Save messages
        _context.Messages.Add(new AiMessage { ConversationId = conversation.Id, Role = "user", Content = request.Message });
        _context.Messages.Add(new AiMessage { ConversationId = conversation.Id, Role = "assistant", Content = llmResponse.Content });

        conversation.TotalInputTokens += llmResponse.InputTokens;
        conversation.TotalOutputTokens += llmResponse.OutputTokens;

        await _context.SaveChangesAsync();

        return new ChatResponse(conversation.Id, Guid.NewGuid().ToString(), llmResponse.Content, llmResponse.Model, llmResponse.InputTokens, llmResponse.OutputTokens);
    }

    public async IAsyncEnumerable<string> StreamChatAsync(Guid userId, ChatRequest request, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var provider = _modelRouter.GetProvider(request.Provider);
        var systemContext = await _contextBuilder.BuildContextAsync(request.WorkspaceId, request.Message);

        var messages = new List<LlmMessage>
        {
            new("system", systemContext),
            new("user", request.Message)
        };

        var llmRequest = new LlmRequest(
            request.Model ?? GetDefaultModel(request.Provider),
            messages,
            MaxTokens: 4096);

        await foreach (var chunk in provider.StreamAsync(llmRequest, cancellationToken))
        {
            yield return chunk;
        }
    }

    private static string GetDefaultModel(AiProvider provider) => provider switch
    {
        AiProvider.Claude => "claude-sonnet-4-20250514",
        AiProvider.OpenAI => "gpt-4o",
        AiProvider.Ollama => "codellama",
        _ => throw new ArgumentException($"Unknown provider: {provider}")
    };
}
