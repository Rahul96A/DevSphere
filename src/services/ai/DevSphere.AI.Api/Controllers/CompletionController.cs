using DevSphere.AI.Api.Providers;
using DevSphere.AI.Api.Services;
using DevSphere.Shared.Contracts.DTOs.AI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevSphere.AI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CompletionController : ControllerBase
{
    private readonly ModelRouter _modelRouter;

    public CompletionController(ModelRouter modelRouter)
    {
        _modelRouter = modelRouter;
    }

    [HttpPost]
    public async Task<ActionResult<CompletionResponse>> Complete([FromBody] CompletionRequest request)
    {
        var provider = _modelRouter.GetProvider(request.Provider);

        var prompt = $"Complete the following code. Only return the completion, nothing else.\n\n" +
                     $"Code before cursor:\n{request.CodeBefore}\n\n" +
                     $"Code after cursor:\n{request.CodeAfter}";

        var llmRequest = new LlmRequest(
            "",
            new List<LlmMessage> { new("user", prompt) },
            MaxTokens: 256,
            Temperature: 0.3);

        var response = await provider.GenerateAsync(llmRequest);

        return Ok(new CompletionResponse(response.Content));
    }
}

public record CompletionResponse(string Completion);
