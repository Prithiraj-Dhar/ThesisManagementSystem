using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Domain.Entities;

namespace ThesisManagementSystem.Infrastructure.Persistence
{
    public class ThesisMangementDbContext : DbContext
    {
        public ThesisMangementDbContext(DbContextOptions<ThesisMangementDbContext> options) : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
        public DbSet<Supervisor> Supervisors { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<SupervisorRequest> SupervisorRequests { get; set; }
        public DbSet<GroupMembership> GroupMemberships { get; set; }
        public DbSet<Milestone> Milestones { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<MilestoneTemplate> MilestoneTemplates { get; set; }
        public DbSet<ProgressLog> ProgressLogs { get; set; }
        public DbSet<ProjectTag> ProjectTags { get; set; }
        public DbSet<GroupTag> GroupTags { get; set; }
        public DbSet<ReviewComment> ReviewComments { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ThesisMangementDbContext).Assembly);
        }
    }
}


//dotnet ef migrations add AllConfiguration --project ThesisManagementSystem.Infrastructure --startup-project ThesisManagementSystem.Api --output-dir Persistence/Migrations

//dotnet ef database update --project ThesisManagementSystem.Infrastructure --startup-project ThesisManagementSystem.Api
