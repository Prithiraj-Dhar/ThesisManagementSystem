

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ThesisManagementSystem.Application.Interfaces;
using ThesisManagementSystem.Application.Services;
using ThesisManagementSystem.Infrastructure.Auth;
using ThesisManagementSystem.Infrastructure.Persistence;
using ThesisManagementSystem.Infrastructure.Repositories;


namespace ThesisManagementSystem.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Singletons because the repositories keep their data in memory.
            // Switch to scoped when they are backed by a real database (e.g. EF Core DbContext).

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' is not found.");
            }

            services.AddDbContext<ThesisMangementDbContext>(options => options.UseNpgsql(connectionString));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ISupervisorRepository, SupervisorRepository>();
            services.AddScoped<ISupervisorRequestRepository, SupervisorRequestRepository>();
            services.AddScoped<IProgressLogRepository, ProgressLogRepository>();
            services.AddScoped<IMilestoneTemplateRepository, MilestoneTemplateRepository>();
            services.AddScoped<IMilestoneRepository, MilestoneRepository>();
            services.AddScoped<IGroupRepository, GroupRepository>();
            services.AddScoped<IProjectTagRepository, ProjectTagRepository>();


            services.AddScoped<ITokenService, JwtTokenService>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
