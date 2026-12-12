using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThesisManagementSystem.Domain.Entities;

namespace ThesisManagementSystem.Infrastructure.Persistence.Configurations
{
    public class MilestoneConfiguration : IEntityTypeConfiguration<Milestone>
    {
        public void Configure(EntityTypeBuilder<Milestone> builder)
        {
            builder.ToTable("Milestones", tb =>
            {
                tb.HasCheckConstraint("CK_Milestones_Type",
                    "\"Type\" IN ('Proposal', 'Literature', 'MidTerm', 'FinalReport', 'Defense', 'Custom')");
                tb.HasCheckConstraint("CK_Milestones_Status",
                    "\"Status\" IN ('Pending', 'Submitted', 'Reviewed', 'Late')");
            });

            builder.HasKey(m => m.Id);
            builder.Property(m => m.Id).ValueGeneratedNever();

            builder.Property(m => m.GroupId).IsRequired();
            builder.Property(m => m.Title).IsRequired().HasMaxLength(200);
            builder.Property(m => m.Description).IsRequired().HasMaxLength(2000);
            builder.Property(m => m.DueDate).IsRequired();

            // Type and status are saved as text ("Proposal", "Pending"), so the rows stay readable.
            builder.Property(m => m.Type).IsRequired().HasConversion<string>().HasMaxLength(20);
            builder.Property(m => m.Status).IsRequired().HasConversion<string>().HasMaxLength(20);

            // Milestones belong to the group: deleting the group deletes them.
            // A milestone that already has progress logs cannot be deleted (see ProgressLogConfiguration).
            builder.HasOne<Group>()
                .WithMany()
                .HasForeignKey(m => m.GroupId)
                .OnDelete(DeleteBehavior.Cascade);

            // "A group's milestones in date order."
            builder.HasIndex(m => new { m.GroupId, m.DueDate });

            // Small indexes for the background job and the admin dashboard. They contain only the rows still of interest.
            builder.HasIndex(m => m.DueDate)
                .HasDatabaseName("IX_Milestones_OverdueScan")
                .HasFilter("\"Status\" = 'Pending'");

            builder.HasIndex(m => m.DueDate)
                .HasDatabaseName("IX_Milestones_Late")
                .HasFilter("\"Status\" = 'Late'");
        }
    }
}