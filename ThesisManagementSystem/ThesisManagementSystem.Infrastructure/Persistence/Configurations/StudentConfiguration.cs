using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThesisManagementSystem.Domain.Entities;

namespace ThesisManagementSystem.Infrastructure.Persistence.Configurations
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            // No ToTable and no key here: a Student is a row of the Users table (see UserConfiguration).
            // These become columns of that table. They are empty (NULL) for Supervisor, Admin and DepartmentHead rows.
            builder.Property(s => s.Department).IsRequired().HasMaxLength(100);
            builder.Property(s => s.Batch).IsRequired().HasMaxLength(20);

            // Reports group students by batch (for example on-time versus late rates per batch).
            builder.HasIndex(s => s.Batch);
        }
    }
}