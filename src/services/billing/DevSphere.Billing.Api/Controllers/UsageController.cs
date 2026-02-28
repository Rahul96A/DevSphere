using DevSphere.Billing.Api.Services;
using DevSphere.Shared.Contracts.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevSphere.Billing.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsageController : ControllerBase
{
    private readonly UsageMeterService _usageMeter;

    public UsageController(UsageMeterService usageMeter)
    {
        _usageMeter = usageMeter;
    }

    [HttpGet("{organizationId}")]
    public async Task<ActionResult> GetUsage(Guid organizationId)
    {
        var aiTokens = await _usageMeter.GetCurrentUsageAsync(organizationId, UsageResourceType.AiTokens);
        var compute = await _usageMeter.GetCurrentUsageAsync(organizationId, UsageResourceType.ComputeMinutes);
        var storage = await _usageMeter.GetCurrentUsageAsync(organizationId, UsageResourceType.StorageBytes);

        return Ok(new
        {
            aiTokens,
            computeMinutes = compute,
            storageBytes = storage
        });
    }

    [HttpPost]
    public async Task<ActionResult> RecordUsage([FromBody] RecordUsageRequest request)
    {
        await _usageMeter.RecordUsageAsync(request.OrganizationId, request.UserId, request.ResourceType, request.Quantity);
        return Ok();
    }
}

public record RecordUsageRequest(Guid OrganizationId, Guid UserId, UsageResourceType ResourceType, long Quantity);
