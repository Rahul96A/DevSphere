using DevSphere.Shared.Contracts.Models;
using DevSphere.Shared.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Pgvector;

namespace DevSphere.AI.Api.Data;

public class AiDbContext : BaseDbContext
{
    public AiDbContext(DbContextOptions<AiDbContext> options) : base(options) { }

    public DbSet<AiConversation> Conversations => Set<AiConversation>();
    public DbSet<AiMessage> Messages => Set<AiMessage>();
    public DbSet<CodeEmbedding> CodeEmbeddings => Set<CodeEmbedding>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema("ai");
        builder.HasPostgresExtension("vector");

        builder.Entity<AiConversation>(entity =>
        {
            entity.ToTable("Conversations");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Model).HasMaxLength(128);
            entity.HasMany(e => e.Messages).WithOne(m => m.Conversation).HasForeignKey(m => m.ConversationId);
        });

        builder.Entity<AiMessage>(entity =>
        {
            entity.ToTable("Messages");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Role).HasMaxLength(32);
        });

        builder.Entity<CodeEmbedding>(entity =>
        {
            entity.ToTable("CodeEmbeddings");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FilePath).HasMaxLength(1024);
            entity.Property(e => e.Embedding).HasColumnType("vector(1536)");
            entity.HasIndex(e => e.WorkspaceId);
        });
    }
}

public class CodeEmbedding
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid WorkspaceId { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public int ChunkIndex { get; set; }
    public string Content { get; set; } = string.Empty;
    public Vector? Embedding { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
