using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace DevSphere.AI.Api.Providers;

public class OllamaProvider : ILlmProvider
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public string ProviderName => "Ollama";

    public OllamaProvider(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;

        _httpClient.BaseAddress = new Uri(_configuration["AI:Ollama:BaseUrl"] ?? "http://localhost:11434/");
    }

    public async Task<LlmResponse> GenerateAsync(LlmRequest request, CancellationToken cancellationToken = default)
    {
        var body = new
        {
            model = string.IsNullOrEmpty(request.Model) ? "codellama" : request.Model,
            messages = request.Messages.Select(m => new { role = m.Role, content = m.Content }),
            stream = false
        };

        var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/chat", content, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        var text = root.GetProperty("message").GetProperty("content").GetString() ?? "";

        return new LlmResponse(text, request.Model, 0, 0);
    }

    public async IAsyncEnumerable<string> StreamAsync(LlmRequest request, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var body = new
        {
            model = string.IsNullOrEmpty(request.Model) ? "codellama" : request.Model,
            messages = request.Messages.Select(m => new { role = m.Role, content = m.Content }),
            stream = true
        };

        var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
        var httpRequest = new HttpRequestMessage(HttpMethod.Post, "api/chat") { Content = content };
        var response = await _httpClient.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var reader = new StreamReader(stream);

        while (!reader.EndOfStream && !cancellationToken.IsCancellationRequested)
        {
            var line = await reader.ReadLineAsync(cancellationToken);
            if (string.IsNullOrEmpty(line)) continue;

            using var doc = JsonDocument.Parse(line);
            var root = doc.RootElement;

            if (root.TryGetProperty("message", out var message))
            {
                yield return message.GetProperty("content").GetString() ?? "";
            }
        }
    }
}
