using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThesisManagementSystem.Domain.Entities;

namespace ThesisManagementSystem.Infrastructure.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Name).IsRequired().HasMaxLength(100);
            builder.Property(u => u.Email).IsRequired().HasMaxLength(256);
            builder.Property(u => u.PasswordHash).IsRequired().HasMaxLength(255);

            // The role is saved as text ("Student", "Supervisor", ...), so the rows stay readable.
            builder.Property(u => u.Role)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.HasIndex(u => u.Email).IsUnique();

            // Student, Supervisor, Admin and DepartmentHead share this one table (table-per-hierarchy).
            // The Discriminator column tells them apart; its values are the class names.
            builder.HasDiscriminator<string>("Discriminator");
            builder.Property("Discriminator").HasMaxLength(30);
        }
    }
}