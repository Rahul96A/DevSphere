using DevSphere.Billing.Api.Data;
using DevSphere.Billing.Api.Services;
using DevSphere.Shared.Contracts.DTOs.Billing;
using DevSphere.Shared.Contracts.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DevSphere.Billing.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SubscriptionController : ControllerBase
{
    private readonly BillingDbContext _context;
    private readonly StripeService _stripeService;
    private readonly UsageMeterService _usageMeter;

    public SubscriptionController(BillingDbContext context, StripeService stripeService, UsageMeterService usageMeter)
    {
        _context = context;
        _stripeService = stripeService;
        _usageMeter = usageMeter;
    }

    [HttpGet("{organizationId}")]
    public async Task<ActionResult<SubscriptionResponse>> GetSubscription(Guid organizationId)
    {
        var subscription = await _context.Subscriptions.FirstOrDefaultAsync(s => s.OrganizationId == organizationId);

        var aiTokens = await _usageMeter.GetCurrentUsageAsync(organizationId, UsageResourceType.AiTokens);
        var computeMinutes = await _usageMeter.GetCurrentUsageAsync(organizationId, UsageResourceType.ComputeMinutes);
        var storageBytes = await _usageMeter.GetCurrentUsageAsync(organizationId, UsageResourceType.StorageBytes);

        var usage = new UsageSummary(aiTokens, 500_000, computeMinutes, 600, storageBytes, 500L * 1024 * 1024);

        return Ok(new SubscriptionResponse(
            subscription?.PlanName ?? "free",
            subscription?.Status ?? "active",
            subscription?.CurrentPeriodEnd,
            usage));
    }

    [HttpPost("checkout")]
    public async Task<ActionResult> CreateCheckout([FromBody] CreateCheckoutRequest request)
    {
        var url = await _stripeService.CreateCheckoutSessionAsync(
            request.CustomerId, request.PriceId, request.SuccessUrl, request.CancelUrl);
        return Ok(new { url });
    }
}

public record CreateCheckoutRequest(string CustomerId, string PriceId, string SuccessUrl, string CancelUrl);
