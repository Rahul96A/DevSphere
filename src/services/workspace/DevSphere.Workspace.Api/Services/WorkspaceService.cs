using DevSphere.Shared.Contracts.DTOs.Workspace;
using DevSphere.Shared.Contracts.Enums;
using DevSphere.Shared.Contracts.Interfaces;
using DevSphere.Workspace.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace DevSphere.Workspace.Api.Services;

public class WorkspaceService : IWorkspaceService
{
    private readonly WorkspaceDbContext _context;

    public WorkspaceService(WorkspaceDbContext context)
    {
        _context = context;
    }

    public async Task<WorkspaceResponse> CreateAsync(Guid userId, CreateWorkspaceRequest request)
    {
        var workspace = new Shared.Contracts.Models.Workspace
        {
            Name = request.Name,
            Slug = GenerateSlug(request.Name),
            Language = request.Language,
            TemplateId = request.TemplateId,
            Visibility = request.Visibility,
            OwnerId = userId,
            Status = WorkspaceStatus.Creating
        };

        _context.Workspaces.Add(workspace);
        await _context.SaveChangesAsync();

        return MapToResponse(workspace);
    }

    public async Task<WorkspaceResponse?> GetByIdAsync(Guid id)
    {
        var workspace = await _context.Workspaces.FindAsync(id);
        return workspace != null ? MapToResponse(workspace) : null;
    }

    public async Task<IEnumerable<WorkspaceResponse>> GetByUserAsync(Guid userId)
    {
        var workspaces = await _context.Workspaces
            .Where(w => w.OwnerId == userId)
            .OrderByDescending(w => w.LastAccessedAt ?? w.CreatedAt)
            .ToListAsync();

        return workspaces.Select(MapToResponse);
    }

    public async Task<WorkspaceResponse> UpdateAsync(Guid id, CreateWorkspaceRequest request)
    {
        var workspace = await _context.Workspaces.FindAsync(id)
            ?? throw new KeyNotFoundException($"Workspace {id} not found");

        workspace.Name = request.Name;
        workspace.Language = request.Language;
        workspace.Visibility = request.Visibility;
        await _context.SaveChangesAsync();

        return MapToResponse(workspace);
    }

    public async Task DeleteAsync(Guid id)
    {
        var workspace = await _context.Workspaces.FindAsync(id)
            ?? throw new KeyNotFoundException($"Workspace {id} not found");

        _context.Workspaces.Remove(workspace);
        await _context.SaveChangesAsync();
    }

    public async Task<WorkspaceResponse> ForkAsync(Guid id, Guid userId)
    {
        var source = await _context.Workspaces.Include(w => w.Files).FirstOrDefaultAsync(w => w.Id == id)
            ?? throw new KeyNotFoundException($"Workspace {id} not found");

        var fork = new Shared.Contracts.Models.Workspace
        {
            Name = $"{source.Name} (Fork)",
            Slug = GenerateSlug($"{source.Name}-fork"),
            Language = source.Language,
            Visibility = "private",
            OwnerId = userId,
            Status = WorkspaceStatus.Creating
        };

        _context.Workspaces.Add(fork);
        await _context.SaveChangesAsync();
        return MapToResponse(fork);
    }

    private static string GenerateSlug(string name)
    {
        return name.ToLowerInvariant().Replace(" ", "-") + "-" + Guid.NewGuid().ToString()[..8];
    }

    private static WorkspaceResponse MapToResponse(Shared.Contracts.Models.Workspace workspace)
    {
        return new WorkspaceResponse(
            workspace.Id,
            workspace.Name,
            workspace.Slug,
            workspace.Language,
            workspace.Visibility,
            workspace.Status.ToString(),
            workspace.CreatedAt,
            workspace.LastAccessedAt);
    }
}
