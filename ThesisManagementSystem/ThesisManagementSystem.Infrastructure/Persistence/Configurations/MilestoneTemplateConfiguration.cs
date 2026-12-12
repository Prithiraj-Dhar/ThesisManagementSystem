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
    public class MilestoneTemplateConfiguration : IEntityTypeConfiguration<MilestoneTemplate>
    {
        public void Configure(EntityTypeBuilder<MilestoneTemplate> builder)
        {
            builder.ToTable("MilestoneTemplates", tb =>
            {
                tb.HasCheckConstraint("CK_MilestoneTemplates_DegreeLevel", "\"DegreeLevel\" IN ('BSc', 'MSc')");
                tb.HasCheckConstraint("CK_MilestoneTemplates_Type",
                    "\"Type\" IN ('Proposal', 'Literature', 'MidTerm', 'FinalReport', 'Defense', 'Custom')");
                tb.HasCheckConstraint("CK_MilestoneTemplates_Days", "\"DaysFromStart\" BETWEEN 0 AND 730");
            });

            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id).ValueGeneratedNever();

            builder.Property(t => t.DegreeLevel).IsRequired().HasConversion<string>().HasMaxLength(10);
            builder.Property(t => t.Title).IsRequired().HasMaxLength(200);
            builder.Property(t => t.Type).IsRequired().HasConversion<string>().HasMaxLength(20);
            builder.Property(t => t.DaysFromStart).IsRequired();

            // One title can appear only once per degree level. This index is case-sensitive; the service also
            // compares ignoring case. To block "Proposal" and "proposal" in the database too, replace it in the
            // migration with an expression index:
            //   migrationBuilder.Sql("CREATE UNIQUE INDEX \"UX_MilestoneTemplates_Level_Title\" ON \"MilestoneTemplates\" (\"DegreeLevel\", lower(\"Title\"));");
            builder.HasIndex(t => new { t.DegreeLevel, t.Title }).IsUnique();
        }
    }
}