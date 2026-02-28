using DevSphere.Shared.Contracts.DTOs.Workspace;

namespace DevSphere.Shared.Contracts.Interfaces;

public interface IWorkspaceService
{
    Task<WorkspaceResponse> CreateAsync(Guid userId, CreateWorkspaceRequest request);
    Task<WorkspaceResponse?> GetByIdAsync(Guid id);
    Task<IEnumerable<WorkspaceResponse>> GetByUserAsync(Guid userId);
    Task<WorkspaceResponse> UpdateAsync(Guid id, CreateWorkspaceRequest request);
    Task DeleteAsync(Guid id);
    Task<WorkspaceResponse> ForkAsync(Guid id, Guid userId);
}
