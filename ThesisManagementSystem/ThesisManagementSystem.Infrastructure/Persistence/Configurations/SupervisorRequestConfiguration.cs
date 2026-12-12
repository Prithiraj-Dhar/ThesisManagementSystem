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
    public class SupervisorRequestConfiguration : IEntityTypeConfiguration<SupervisorRequest>
    {
        public void Configure(EntityTypeBuilder<SupervisorRequest> builder)
        {
            builder.ToTable("SupervisorRequests", tb =>
            {
                tb.HasCheckConstraint("CK_SupervisorRequests_Status", "\"Status\" IN ('Pending', 'Accepted', 'Rejected')");
            });

            builder.HasKey(r => r.Id);
            builder.Property(r => r.Id).ValueGeneratedNever();

            builder.Property(r => r.GroupId).IsRequired();
            builder.Property(r => r.SupervisorId).IsRequired();
            builder.Property(r => r.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
            builder.Property(r => r.RequestedAt).IsRequired();

            // Requests belong to the group. A supervisor who has received requests cannot be deleted.
            builder.HasOne<Group>()
                .WithMany()
                .HasForeignKey(r => r.GroupId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Supervisor>()
                .WithMany()
                .HasForeignKey(r => r.SupervisorId)
                .OnDelete(DeleteBehavior.Restrict);

            // No second open (pending or accepted) request from one group to the same supervisor.
            // A rejected request does not count, so the group may ask again later.
            builder.HasIndex(r => new { r.GroupId, r.SupervisorId })
                .IsUnique()
                .HasFilter("\"Status\" <> 'Rejected'");

            // At most one accepted request per group.
            builder.HasIndex(r => r.GroupId)
                .IsUnique()
                .HasFilter("\"Status\" = 'Accepted'");

            // The supervisor's inbox: "my requests, filtered by status".
            builder.HasIndex(r => new { r.SupervisorId, r.Status });
        }
    }
}