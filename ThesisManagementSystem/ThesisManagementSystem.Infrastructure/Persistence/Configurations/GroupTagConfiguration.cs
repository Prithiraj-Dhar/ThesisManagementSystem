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
    public class GroupTagConfiguration : IEntityTypeConfiguration<GroupTag>
    {
        public void Configure(EntityTypeBuilder<GroupTag> builder)
        {
            builder.ToTable("GroupTags");

            // A join table: the pair (group, tag) is the key, so a group cannot have the same tag twice.
            builder.HasKey(gt => new { gt.GroupId, gt.ProjectTagId });

            // Tags are removed together with their group.
            builder.HasOne<Group>()
                .WithMany()
                .HasForeignKey(gt => gt.GroupId)
                .OnDelete(DeleteBehavior.Cascade);

            // A tag that is still used by a group cannot be deleted.
            builder.HasOne<ProjectTag>()
                .WithMany()
                .HasForeignKey(gt => gt.ProjectTagId)
                .OnDelete(DeleteBehavior.Restrict);

            // "Which groups use this tag?"
            builder.HasIndex(gt => new { gt.ProjectTagId, gt.GroupId });
        }
    }
}