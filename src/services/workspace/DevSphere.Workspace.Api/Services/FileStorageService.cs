namespace DevSphere.Workspace.Api.Services;

public interface IFileStorageService
{
    Task<string> UploadAsync(string key, Stream content);
    Task<Stream> DownloadAsync(string key);
    Task DeleteAsync(string key);
}

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _basePath;

    public LocalFileStorageService(IConfiguration configuration)
    {
        _basePath = configuration["Storage:BasePath"] ?? Path.Combine(Path.GetTempPath(), "devsphere-storage");
        Directory.CreateDirectory(_basePath);
    }

    public async Task<string> UploadAsync(string key, Stream content)
    {
        var filePath = Path.Combine(_basePath, key);
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        using var fileStream = File.Create(filePath);
        await content.CopyToAsync(fileStream);
        return key;
    }

    public Task<Stream> DownloadAsync(string key)
    {
        var filePath = Path.Combine(_basePath, key);
        if (!File.Exists(filePath))
            throw new KeyNotFoundException($"File not found: {key}");
        return Task.FromResult<Stream>(File.OpenRead(filePath));
    }

    public Task DeleteAsync(string key)
    {
        var filePath = Path.Combine(_basePath, key);
        if (File.Exists(filePath))
            File.Delete(filePath);
        return Task.CompletedTask;
    }
}
