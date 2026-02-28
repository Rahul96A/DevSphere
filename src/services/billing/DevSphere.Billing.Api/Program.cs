using DevSphere.Billing.Api.Data;
using DevSphere.Billing.Api.Services;
using DevSphere.Shared.Infrastructure.Extensions;
using DevSphere.Shared.Infrastructure.Middleware;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// Database
builder.Services.AddDbContext<BillingDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Services
builder.Services.AddScoped<StripeService>();
builder.Services.AddScoped<UsageMeterService>();
builder.Services.AddScoped<PlanEnforcerService>();

// Auth, Swagger, CORS
builder.Services.AddDevSphereAuth(builder.Configuration);
builder.Services.AddDevSphereSwagger("DevSphere Billing API");
builder.Services.AddDevSphereCors();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("DevSpherePolicy");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
