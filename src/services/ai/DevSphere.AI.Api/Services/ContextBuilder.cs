using DevSphere.AI.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace DevSphere.AI.Api.Services;

public class ContextBuilder
{
    private readonly AiDbContext _context;

    public ContextBuilder(AiDbContext context)
    {
        _context = context;
    }

    public async Task<string> BuildContextAsync(Guid workspaceId, string userMessage)
    {
        // For now, return a simple system prompt
        // TODO: Implement RAG with pgvector similarity search
        var recentMessages = await _context.Conversations
            .Where(c => c.WorkspaceId == workspaceId)
            .OrderByDescending(c => c.CreatedAt)
            .Take(1)
            .SelectMany(c => c.Messages)
            .OrderBy(m => m.CreatedAt)
            .Take(20)
            .ToListAsync();

        var context = "You are DevSphere AI, a coding assistant integrated into a cloud IDE. " +
                      "Help users write, debug, and understand code. " +
                      "You have access to the user's workspace files and can suggest edits.";

        return context;
    }
}
