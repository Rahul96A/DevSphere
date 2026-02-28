using DevSphere.AI.Api.Data;
using DevSphere.AI.Api.Providers;
using DevSphere.AI.Api.Services;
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
builder.Services.AddDbContext<AiDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// LLM Providers
builder.Services.AddHttpClient<ClaudeProvider>();
builder.Services.AddHttpClient<OpenAiProvider>();
builder.Services.AddHttpClient<OllamaProvider>();

// Services
builder.Services.AddScoped<ModelRouter>();
builder.Services.AddScoped<ChatOrchestrator>();
builder.Services.AddScoped<ContextBuilder>();
builder.Services.AddScoped<EmbeddingService>();
builder.Services.AddScoped<AgentRuntime>();

// Auth, Swagger, CORS
builder.Services.AddDevSphereAuth(builder.Configuration);
builder.Services.AddDevSphereSwagger("DevSphere AI API");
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
