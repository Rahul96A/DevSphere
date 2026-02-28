namespace DevSphere.AI.Api.Services;

public class AgentRuntime
{
    private readonly ChatOrchestrator _chatOrchestrator;
    private readonly ILogger<AgentRuntime> _logger;

    public AgentRuntime(ChatOrchestrator chatOrchestrator, ILogger<AgentRuntime> logger)
    {
        _chatOrchestrator = chatOrchestrator;
        _logger = logger;
    }

    public async Task<AgentResult> ExecuteAsync(Guid userId, AgentRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting agent execution for user {UserId} in workspace {WorkspaceId}", userId, request.WorkspaceId);

        var steps = new List<AgentStep>();

        // TODO: Implement multi-step agent with tool use (file read/write, terminal execute)
        // For now, delegate to chat
        var chatRequest = new Shared.Contracts.DTOs.AI.ChatRequest(
            request.WorkspaceId,
            null,
            request.Instruction,
            request.Provider);

        var response = await _chatOrchestrator.ChatAsync(userId, chatRequest);

        steps.Add(new AgentStep("chat", request.Instruction, response.Content));

        return new AgentResult(steps, response.Content);
    }
}

public record AgentRequest(Guid WorkspaceId, string Instruction, Shared.Contracts.Enums.AiProvider Provider = Shared.Contracts.Enums.AiProvider.Claude);
public record AgentStep(string Tool, string Input, string Output);
public record AgentResult(List<AgentStep> Steps, string FinalOutput);
