using DevSphere.AI.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevSphere.AI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmbeddingsController : ControllerBase
{
    private readonly EmbeddingService _embeddingService;

    public EmbeddingsController(EmbeddingService embeddingService)
    {
        _embeddingService = embeddingService;
    }

    [HttpPost("index")]
    public async Task<ActionResult> IndexWorkspace([FromBody] IndexRequest request)
    {
        // TODO: Fetch files from workspace service, chunk, embed, store in pgvector
        return Accepted(new { message = "Indexing started", workspaceId = request.WorkspaceId });
    }
}

public record IndexRequest(Guid WorkspaceId);
