using DevSphere.Shared.Contracts.DTOs.Workspace;
using DevSphere.Shared.Contracts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevSphere.Workspace.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WorkspacesController : ControllerBase
{
    private readonly IWorkspaceService _workspaceService;

    public WorkspacesController(IWorkspaceService workspaceService)
    {
        _workspaceService = workspaceService;
    }

    [HttpPost]
    public async Task<ActionResult<WorkspaceResponse>> Create([FromBody] CreateWorkspaceRequest request)
    {
        var userId = GetUserId();
        var workspace = await _workspaceService.CreateAsync(userId, request);
        return CreatedAtAction(nameof(GetById), new { id = workspace.Id }, workspace);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<WorkspaceResponse>> GetById(Guid id)
    {
        var workspace = await _workspaceService.GetByIdAsync(id);
        return workspace == null ? NotFound() : Ok(workspace);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<WorkspaceResponse>>> List()
    {
        var userId = GetUserId();
        var workspaces = await _workspaceService.GetByUserAsync(userId);
        return Ok(workspaces);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<WorkspaceResponse>> Update(Guid id, [FromBody] CreateWorkspaceRequest request)
    {
        var workspace = await _workspaceService.UpdateAsync(id, request);
        return Ok(workspace);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _workspaceService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPost("{id}/fork")]
    public async Task<ActionResult<WorkspaceResponse>> Fork(Guid id)
    {
        var userId = GetUserId();
        var workspace = await _workspaceService.ForkAsync(id, userId);
        return CreatedAtAction(nameof(GetById), new { id = workspace.Id }, workspace);
    }

    private Guid GetUserId()
    {
        var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        return claim != null ? Guid.Parse(claim) : throw new UnauthorizedAccessException();
    }
}
