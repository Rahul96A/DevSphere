namespace DevSphere.AI.Api.Services;

public class EmbeddingService
{
    private readonly ILogger<EmbeddingService> _logger;

    public EmbeddingService(ILogger<EmbeddingService> logger)
    {
        _logger = logger;
    }

    public Task<float[]> GenerateEmbeddingAsync(string text)
    {
        // TODO: Implement with OpenAI embeddings API or local model
        _logger.LogInformation("Generating embedding for text of length {Length}", text.Length);
        var dummy = new float[1536];
        return Task.FromResult(dummy);
    }

    public List<(string Content, int Index)> ChunkCode(string content, int maxChunkSize = 500)
    {
        var lines = content.Split('\n');
        var chunks = new List<(string Content, int Index)>();
        var currentChunk = new List<string>();
        var chunkIndex = 0;

        foreach (var line in lines)
        {
            currentChunk.Add(line);
            if (currentChunk.Count >= maxChunkSize)
            {
                chunks.Add((string.Join('\n', currentChunk), chunkIndex++));
                currentChunk.Clear();
            }
        }

        if (currentChunk.Count > 0)
            chunks.Add((string.Join('\n', currentChunk), chunkIndex));

        return chunks;
    }
}
