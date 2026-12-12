using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThesisManagementSystem.Domain.Entities;

namespace ThesisManagementSystem.Infrastructure.Persistence.Configurations
{
    public class SupervisorConfiguration : IEntityTypeConfiguration<Supervisor>
    {
        public void Configure(EntityTypeBuilder<Supervisor> builder)
        {
            // No ToTable and no key here: a Supervisor is a row of the Users table (see UserConfiguration).
            // These become columns of that table. They are empty (NULL) for Student, Admin and DepartmentHead rows.
            builder.Property(s => s.MaxGroups).IsRequired();
            builder.Property(s => s.CurrentGroupCount).IsRequired();

            // The tags live in the private list _expertiseTags and are saved as one PostgreSQL text[] column.
            builder.Property<List<string>>("_expertiseTags")
                .HasColumnName("ExpertiseTags")
                .HasColumnType("text[]");

            // The public ExpertiseTags is a read-only view of that list, so it is not a column of its own.
            builder.Ignore(s => s.ExpertiseTags);
        }
    }
}