using DevSphere.Auth.Api.Data;
using DevSphere.Shared.Contracts.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DevSphere.Auth.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrganizationsController : ControllerBase
{
    private readonly AuthDbContext _context;

    public OrganizationsController(AuthDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<Organization>> Create([FromBody] CreateOrgRequest request)
    {
        var org = new Organization { Name = request.Name };
        _context.Organizations.Add(org);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = org.Id }, org);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Organization>> GetById(Guid id)
    {
        var org = await _context.Organizations.FindAsync(id);
        return org == null ? NotFound() : Ok(org);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Organization>>> List()
    {
        var orgs = await _context.Organizations.ToListAsync();
        return Ok(orgs);
    }
}

public record CreateOrgRequest(string Name);
