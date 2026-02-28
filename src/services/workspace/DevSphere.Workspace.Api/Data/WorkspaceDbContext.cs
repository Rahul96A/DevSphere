using DevSphere.Shared.Contracts.Models;
using DevSphere.Shared.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DevSphere.Workspace.Api.Data;

public class WorkspaceDbContext : BaseDbContext
{
    public WorkspaceDbContext(DbContextOptions<WorkspaceDbContext> options) : base(options) { }

    public DbSet<DevSphere.Shared.Contracts.Models.Workspace> Workspaces => Set<DevSphere.Shared.Contracts.Models.Workspace>();
    public DbSet<WorkspaceFile> Files => Set<WorkspaceFile>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema("workspace");

        builder.Entity<DevSphere.Shared.Contracts.Models.Workspace>(entity =>
        {
            entity.ToTable("Workspaces");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(256).IsRequired();
            entity.Property(e => e.Slug).HasMaxLength(256).IsRequired();
            entity.HasIndex(e => e.Slug).IsUnique();
            entity.Property(e => e.Language).HasMaxLength(64);
            entity.Property(e => e.Visibility).HasMaxLength(32);
            entity.HasMany(e => e.Files).WithOne(f => f.Workspace).HasForeignKey(f => f.WorkspaceId);
        });

        builder.Entity<WorkspaceFile>(entity =>
        {
            entity.ToTable("WorkspaceFiles");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Path).HasMaxLength(1024).IsRequired();
            entity.Property(e => e.BlobKey).HasMaxLength(512).IsRequired();
            entity.HasIndex(e => new { e.WorkspaceId, e.Path }).IsUnique();
        });
    }
}
