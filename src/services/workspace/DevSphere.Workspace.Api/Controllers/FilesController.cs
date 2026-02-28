using DevSphere.Shared.Contracts.DTOs.Workspace;
using DevSphere.Shared.Contracts.Models;
using DevSphere.Workspace.Api.Data;
using DevSphere.Workspace.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DevSphere.Workspace.Api.Controllers;

[ApiController]
[Route("api/workspaces/{workspaceId}/files")]
[Authorize]
public class FilesController : ControllerBase
{
    private readonly WorkspaceDbContext _context;
    private readonly IFileStorageService _fileStorage;

    public FilesController(WorkspaceDbContext context, IFileStorageService fileStorage)
    {
        _context = context;
        _fileStorage = fileStorage;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FileResponse>>> List(Guid workspaceId)
    {
        var files = await _context.Files
            .Where(f => f.WorkspaceId == workspaceId)
            .Select(f => new FileResponse(f.Id, f.Path, f.SizeBytes, f.UpdatedAt ?? f.CreatedAt))
            .ToListAsync();

        return Ok(files);
    }

    [HttpGet("{filePath}")]
    public async Task<ActionResult<FileContentResponse>> GetContent(Guid workspaceId, string filePath)
    {
        filePath = Uri.UnescapeDataString(filePath);
        var file = await _context.Files.FirstOrDefaultAsync(f => f.WorkspaceId == workspaceId && f.Path == filePath);
        if (file == null) return NotFound();

        var stream = await _fileStorage.DownloadAsync(file.BlobKey);
        using var reader = new StreamReader(stream);
        var content = await reader.ReadToEndAsync();

        return Ok(new FileContentResponse(file.Id, file.Path, content, file.SizeBytes));
    }

    [HttpPut("{filePath}")]
    public async Task<ActionResult<FileResponse>> SaveContent(Guid workspaceId, string filePath, [FromBody] SaveFileRequest request)
    {
        filePath = Uri.UnescapeDataString(filePath);
        var file = await _context.Files.FirstOrDefaultAsync(f => f.WorkspaceId == workspaceId && f.Path == filePath);

        var blobKey = $"{workspaceId}/{filePath}";
        using var contentStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(request.Content));
        await _fileStorage.UploadAsync(blobKey, contentStream);

        if (file == null)
        {
            file = new WorkspaceFile
            {
                WorkspaceId = workspaceId,
                Path = filePath,
                BlobKey = blobKey,
                SizeBytes = contentStream.Length
            };
            _context.Files.Add(file);
        }
        else
        {
            file.SizeBytes = contentStream.Length;
            file.BlobKey = blobKey;
        }

        await _context.SaveChangesAsync();
        return Ok(new FileResponse(file.Id, file.Path, file.SizeBytes, file.UpdatedAt ?? file.CreatedAt));
    }

    [HttpDelete("{filePath}")]
    public async Task<ActionResult> Delete(Guid workspaceId, string filePath)
    {
        filePath = Uri.UnescapeDataString(filePath);
        var file = await _context.Files.FirstOrDefaultAsync(f => f.WorkspaceId == workspaceId && f.Path == filePath);
        if (file == null) return NotFound();

        await _fileStorage.DeleteAsync(file.BlobKey);
        _context.Files.Remove(file);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

public record SaveFileRequest(string Content);
