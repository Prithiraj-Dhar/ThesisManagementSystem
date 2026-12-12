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
    public class ProjectTagConfiguration : IEntityTypeConfiguration<ProjectTag>
    {
        public void Configure(EntityTypeBuilder<ProjectTag> builder)
        {
            builder.ToTable("ProjectTags", tb =>
            {
                tb.HasCheckConstraint("CK_ProjectTags_Name", "char_length(btrim(\"Name\")) >= 2");
            });

            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id).ValueGeneratedNever();

            builder.Property(t => t.Name).IsRequired().HasMaxLength(50);

            // Exact duplicates are blocked here. "AI" and "ai" are blocked by the service (case-insensitive check).
            // To block them in the database too, replace this index with an expression index in the migration:
            //   migrationBuilder.Sql("CREATE UNIQUE INDEX \"UX_ProjectTags_Name\" ON \"ProjectTags\" (lower(\"Name\"));");
            builder.HasIndex(t => t.Name).IsUnique();
        }
    }
}