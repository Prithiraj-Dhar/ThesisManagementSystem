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
    public class GroupMembershipConfiguration : IEntityTypeConfiguration<GroupMembership>
    {
        public void Configure(EntityTypeBuilder<GroupMembership> builder)
        {
            builder.ToTable("GroupMemberships");

            builder.HasKey(m => m.Id);

            // The id is created in the constructor (Guid.NewGuid). Without this line, EF Core assumes a new
            // membership added to an already loaded group already exists, and fails when saving.
            builder.Property(m => m.Id).ValueGeneratedNever();

            builder.Property(m => m.GroupId).IsRequired();
            builder.Property(m => m.StudentId).IsRequired();
            builder.Property(m => m.JoinedAt).IsRequired();

            // The link to the group (and its cascade delete) is configured in GroupConfiguration.
            // A student who belongs to a group cannot be deleted.
            builder.HasOne<Student>()
                .WithMany()
                .HasForeignKey(m => m.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            // A student can be in a group only once.
            builder.HasIndex(m => new { m.GroupId, m.StudentId }).IsUnique();

            // "Which groups is this student in?"
            builder.HasIndex(m => m.StudentId);
        }
    }
}