using DevSphere.Billing.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stripe;

namespace DevSphere.Billing.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WebhookController : ControllerBase
{
    private readonly BillingDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ILogger<WebhookController> _logger;

    public WebhookController(BillingDbContext context, IConfiguration configuration, ILogger<WebhookController> logger)
    {
        _context = context;
        _configuration = configuration;
        _logger = logger;
    }

    [HttpPost("stripe")]
    public async Task<ActionResult> HandleStripeWebhook()
    {
        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
        var webhookSecret = _configuration["Stripe:WebhookSecret"];

        try
        {
            var stripeEvent = EventUtility.ConstructEvent(json,
                Request.Headers["Stripe-Signature"], webhookSecret);

            switch (stripeEvent.Type)
            {
                case "customer.subscription.created":
                case "customer.subscription.updated":
                    _logger.LogInformation("Subscription event: {Type}", stripeEvent.Type);
                    // TODO: Update subscription in database
                    break;
                case "customer.subscription.deleted":
                    _logger.LogInformation("Subscription cancelled");
                    break;
                case "invoice.payment_succeeded":
                    _logger.LogInformation("Payment succeeded");
                    break;
                case "invoice.payment_failed":
                    _logger.LogWarning("Payment failed");
                    break;
            }

            return Ok();
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe webhook error");
            return BadRequest();
        }
    }
}
