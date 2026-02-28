using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace DevSphere.AI.Api.Providers;

public class ClaudeProvider : ILlmProvider
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ClaudeProvider> _logger;

    public string ProviderName => "Claude";

    public ClaudeProvider(HttpClient httpClient, IConfiguration configuration, ILogger<ClaudeProvider> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;

        _httpClient.BaseAddress = new Uri("https://api.anthropic.com/");
        _httpClient.DefaultRequestHeaders.Add("x-api-key", _configuration["AI:Claude:ApiKey"] ?? "");
        _httpClient.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
    }

    public async Task<LlmResponse> GenerateAsync(LlmRequest request, CancellationToken cancellationToken = default)
    {
        var body = BuildRequestBody(request);
        var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("v1/messages", content, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        var text = root.GetProperty("content")[0].GetProperty("text").GetString() ?? "";
        var inputTokens = root.GetProperty("usage").GetProperty("input_tokens").GetInt32();
        var outputTokens = root.GetProperty("usage").GetProperty("output_tokens").GetInt32();

        return new LlmResponse(text, request.Model, inputTokens, outputTokens);
    }

    public async IAsyncEnumerable<string> StreamAsync(LlmRequest request, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var body = BuildRequestBody(request, stream: true);
        var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

        var httpRequest = new HttpRequestMessage(HttpMethod.Post, "v1/messages") { Content = content };
        var response = await _httpClient.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var reader = new StreamReader(stream);

        while (!reader.EndOfStream && !cancellationToken.IsCancellationRequested)
        {
            var line = await reader.ReadLineAsync(cancellationToken);
            if (line == null) continue;

            if (line.StartsWith("data: "))
            {
                var data = line["data: ".Length..];
                if (data == "[DONE]") break;

                using var eventDoc = JsonDocument.Parse(data);
                var eventRoot = eventDoc.RootElement;

                if (eventRoot.TryGetProperty("type", out var typeProp) && typeProp.GetString() == "content_block_delta")
                {
                    var delta = eventRoot.GetProperty("delta");
                    if (delta.TryGetProperty("text", out var textProp))
                    {
                        yield return textProp.GetString() ?? "";
                    }
                }
            }
        }
    }

    private object BuildRequestBody(LlmRequest request, bool stream = false)
    {
        var messages = request.Messages
            .Where(m => m.Role != "system")
            .Select(m => new { role = m.Role, content = m.Content })
            .ToList();

        var systemMessage = request.Messages.FirstOrDefault(m => m.Role == "system")?.Content;

        var body = new Dictionary<string, object>
        {
            ["model"] = request.Model.Length > 0 ? request.Model : "claude-sonnet-4-20250514",
            ["max_tokens"] = request.MaxTokens,
            ["messages"] = messages
        };

        if (systemMessage != null)
            body["system"] = systemMessage;
        if (stream)
            body["stream"] = true;

        return body;
    }
}
