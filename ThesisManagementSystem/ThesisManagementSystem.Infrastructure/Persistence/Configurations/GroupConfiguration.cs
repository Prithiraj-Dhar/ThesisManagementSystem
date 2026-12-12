using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Domain.Entities;

namespace ThesisManagementSystem.Infrastructure.Persistence.Configurations
{
    public class GroupConfiguration : IEntityTypeConfiguration<Group>
    {
        public void Configure(EntityTypeBuilder<Group> builder)
        {
            builder.ToTable("Groups", tb =>
            {
                tb.HasCheckConstraint("CK_Groups_Status",
                    "\"Status\" IN ('Proposed', 'Approved', 'InProgress', 'Submitted', 'UnderReview', 'Defended', 'Completed', 'Rejected')");
                tb.HasCheckConstraint("CK_Groups_DegreeLevel", "\"DegreeLevel\" IN ('BSc', 'MSc')");

                // A group that has moved past Approved always has a supervisor.
                tb.HasCheckConstraint("CK_Groups_SupervisorRequired",
                    "\"Status\" IN ('Proposed', 'Rejected') OR \"SupervisorId\" IS NOT NULL");
            });

            builder.HasKey(g => g.Id);
            builder.Property(g => g.Id).ValueGeneratedNever();

            builder.Property(g => g.Title).IsRequired().HasMaxLength(200);
            builder.Property(g => g.Abstract).IsRequired().HasMaxLength(3000);

            // Status and degree level are saved as text ("Proposed", "BSc"), so the rows stay readable.
            builder.Property(g => g.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
            builder.Property(g => g.DegreeLevel).IsRequired().HasConversion<string>().HasMaxLength(10);

            builder.Property(g => g.StartedAt);

            // The supervisor is optional until one is assigned. A supervisor who still has groups cannot be deleted.
            builder.HasOne<Supervisor>()
                .WithMany()
                .HasForeignKey(g => g.SupervisorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Members are owned by the group: deleting the group deletes its memberships.
            // The public Memberships list is read-only, so EF Core fills the private _memberships field.
            builder.HasMany(g => g.Memberships)
                .WithOne()
                .HasForeignKey(m => m.GroupId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(g => g.Memberships).UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.HasIndex(g => g.SupervisorId);
            builder.HasIndex(g => new { g.Status, g.DegreeLevel });
        }
    }
}