using Microsoft.Extensions.DependencyInjection;
using ThesisManagementSystem.Application.Interfaces;
using ThesisManagementSystem.Application.Services;
using ThesisManagementSystem.Domain.Entities;

namespace ThesisManagementSystem.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ISupervisorService, SupervisorService>();
            services.AddScoped<ISupervisorRequestService, SupervisorRequestService>();
            services.AddScoped<IProgressLogService, ProgressLogService>();
            services.AddScoped<IMilestoneTemplateService, MilestoneTemplateService>();
            services.AddScoped<IMilestoneService, MilestoneService>();
            services.AddScoped<IGroupService, GroupService>();
            services.AddScoped<IProjectTagService, ProjectTagService>();
            services.AddScoped<IGroupAccessService, GroupAccessService>();


            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}
