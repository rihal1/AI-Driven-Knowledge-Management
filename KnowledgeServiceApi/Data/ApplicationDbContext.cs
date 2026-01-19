using KnowledgeNoteServiceApi.Models.Domain;
using Microsoft.EntityFrameworkCore;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<KnowledgeNote> KnowledgeNotes { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<KnowledgeNote>(entity =>
        {
            entity.ToTable("KnowledgeNotes"); // SQL table name

            entity.HasKey(e => e.Id); // Primary key

            entity.Property(e => e.Id)
                .HasDefaultValueSql("NEWID()"); // Optional if SQL generates ID

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(250);

            entity.Property(e => e.Content)
                .IsRequired();

            entity.Property(e => e.Tags)
                .HasMaxLength(500);

            entity.Property(e => e.CreatedAtUtc)
                .IsRequired();

            entity.Property(e => e.CreatedBy)
                .IsRequired()
                .HasMaxLength(100);

            // Optional AI fields
            entity.Property(e => e.AiSummary);
            entity.Property(e => e.AiKeyPoints);
            entity.Property(e => e.AiActions);
            entity.Property(e => e.AiRiskLevel);
            entity.Property(e => e.AiUpdatedAtUtc);
        });
    }
}
