using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThesisManagementSystem.Domain.Entities;

namespace ThesisManagementSystem.Infrastructure.Persistence.Configurations
{
    public class ReviewCommentConfiguration : IEntityTypeConfiguration<ReviewComment>
    {
        public void Configure(EntityTypeBuilder<ReviewComment> builder)
        {
            builder.ToTable("ReviewComments", tb =>
            {
                tb.HasCheckConstraint("CK_ReviewComments_Text", "char_length(btrim(\"Text\")) >= 2");
            });

            builder.HasKey(c => c.Id);

            // The id is created in the constructor (Guid.NewGuid). Without this line, EF Core assumes a new comment
            // added to an already loaded progress log already exists, and the review fails when saving.
            builder.Property(c => c.Id).ValueGeneratedNever();

            builder.Property(c => c.ProgressLogId).IsRequired();
            builder.Property(c => c.SupervisorId).IsRequired();
            builder.Property(c => c.Text).IsRequired().HasMaxLength(2000);
            builder.Property(c => c.CreatedAt).IsRequired();

            // The link to the progress log (and its cascade delete) is configured in ProgressLogConfiguration.
            // The reviewer is usually the group's supervisor, but an admin can review too, so the foreign key
            // points at any user, not only at supervisors. A reviewer who wrote comments cannot be deleted.
            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(c => c.SupervisorId)
                .OnDelete(DeleteBehavior.Restrict);

            // "The comments of one log, oldest first."
            builder.HasIndex(c => new { c.ProgressLogId, c.CreatedAt });
        }
    }
}