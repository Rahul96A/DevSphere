using DevSphere.Shared.Contracts.Interfaces;
using DevSphere.Shared.Infrastructure.Extensions;
using DevSphere.Shared.Infrastructure.Middleware;
using DevSphere.Workspace.Api.Data;
using DevSphere.Workspace.Api.Hubs;
using DevSphere.Workspace.Api.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// Database
builder.Services.AddDbContext<WorkspaceDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Services
builder.Services.AddScoped<IWorkspaceService, WorkspaceService>();
builder.Services.AddSingleton<IFileStorageService, LocalFileStorageService>();
builder.Services.AddSingleton<IContainerOrchestrator, LocalContainerOrchestrator>();

// Auth, Swagger, CORS
builder.Services.AddDevSphereAuth(builder.Configuration);
builder.Services.AddDevSphereSwagger("DevSphere Workspace API");
builder.Services.AddDevSphereCors();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSignalR();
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
app.MapHub<TerminalHub>("/hubs/terminal");
app.MapHub<CollaborationHub>("/hubs/collaboration");
app.MapHealthChecks("/health");

app.Run();
