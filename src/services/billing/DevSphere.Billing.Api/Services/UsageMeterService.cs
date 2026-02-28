using DevSphere.Billing.Api.Data;
using DevSphere.Shared.Contracts.Enums;
using DevSphere.Shared.Contracts.Models;
using Microsoft.EntityFrameworkCore;

namespace DevSphere.Billing.Api.Services;

public class UsageMeterService
{
    private readonly BillingDbContext _context;
    private readonly ILogger<UsageMeterService> _logger;

    public UsageMeterService(BillingDbContext context, ILogger<UsageMeterService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task RecordUsageAsync(Guid organizationId, Guid userId, UsageResourceType resourceType, long quantity)
    {
        var now = DateTime.UtcNow;
        var periodStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var periodEnd = periodStart.AddMonths(1);

        var record = new UsageRecord
        {
            OrganizationId = organizationId,
            UserId = userId,
            ResourceType = resourceType,
            Quantity = quantity,
            PeriodStart = periodStart,
            PeriodEnd = periodEnd
        };

        _context.UsageRecords.Add(record);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Usage recorded: {ResourceType} = {Quantity} for org {OrgId}", resourceType, quantity, organizationId);
    }

    public async Task<long> GetCurrentUsageAsync(Guid organizationId, UsageResourceType resourceType)
    {
        var now = DateTime.UtcNow;
        var periodStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        return await _context.UsageRecords
            .Where(r => r.OrganizationId == organizationId
                        && r.ResourceType == resourceType
                        && r.PeriodStart >= periodStart)
            .SumAsync(r => r.Quantity);
    }
}
