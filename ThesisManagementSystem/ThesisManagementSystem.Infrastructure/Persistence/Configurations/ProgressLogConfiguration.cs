using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThesisManagementSystem.Domain.Entities;

namespace ThesisManagementSystem.Infrastructure.Persistence.Configurations
{
    public class ProgressLogConfiguration : IEntityTypeConfiguration<ProgressLog>
    {
        public void Configure(EntityTypeBuilder<ProgressLog> builder)
        {
            builder.ToTable("ProgressLogs", tb =>
            {
                tb.HasCheckConstraint("CK_ProgressLogs_ReviewStatus",
                    "\"ReviewStatus\" IN ('PendingReview', 'Reviewed', 'NeedsRevision')");
                tb.HasCheckConstraint("CK_ProgressLogs_Version", "\"Version\" >= 1");
                tb.HasCheckConstraint("CK_ProgressLogs_Content", "char_length(btrim(\"Content\")) >= 10");
                tb.HasCheckConstraint("CK_ProgressLogs_AttachmentLink",
                    "\"AttachmentLink\" IS NULL OR \"AttachmentLink\" ~* '^https?://'");
            });

            builder.HasKey(l => l.Id);
            builder.Property(l => l.Id).ValueGeneratedNever();

            builder.Property(l => l.MilestoneId).IsRequired();
            builder.Property(l => l.AuthorId).IsRequired();
            builder.Property(l => l.Content).IsRequired();                 // no length limit: saved as PostgreSQL text
            builder.Property(l => l.AttachmentLink).HasMaxLength(500);     // optional
            builder.Property(l => l.Version).IsRequired();
            builder.Property(l => l.SubmittedAt).IsRequired();
            builder.Property(l => l.ReviewStatus).IsRequired().HasConversion<string>().HasMaxLength(20);

            // A milestone that has logs cannot be deleted: logs are evidence of the work.
            builder.HasOne<Milestone>()
                .WithMany()
                .HasForeignKey(l => l.MilestoneId)
                .OnDelete(DeleteBehavior.Restrict);

            // A student who wrote a log cannot be deleted.
            builder.HasOne<Student>()
                .WithMany()
                .HasForeignKey(l => l.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            // The comments belong to the log: deleting the log deletes them.
            // The public Comments list is read-only, so EF Core fills the private _comments field.
            builder.HasMany(l => l.Comments)
                .WithOne()
                .HasForeignKey(c => c.ProgressLogId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(l => l.Comments).UsePropertyAccessMode(PropertyAccessMode.Field);

            // Each milestone has versions 1, 2, 3 ... exactly once. If two members submit at the same moment,
            // the second save fails on this index and the repository returns null (the API answers 409).
            builder.HasIndex(l => new { l.MilestoneId, l.Version }).IsUnique();

            builder.HasIndex(l => l.AuthorId);

            // The supervisor's review queue: only logs still waiting for a review.
            builder.HasIndex(l => l.SubmittedAt)
                .HasDatabaseName("IX_ProgressLogs_PendingReview")
                .HasFilter("\"ReviewStatus\" = 'PendingReview'");
        }
    }
}