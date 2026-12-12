using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Application.Dtos;
using ThesisManagementSystem.Domain.Entities;

namespace ThesisManagementSystem.Application.Mappings
{
    public static class MappingExtentions
    {
        public static UserDto ToDto(this User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                CreatedAt = user.CreatedAt,
                ModifiedAt = user.ModifiedAt
            };
        }

        public static UserDto ToDto(this CreateUserDto user)
        {
            return new UserDto
            {
                Id = Guid.NewGuid(),
                Name = user.Name,
                Role = user.Role,
                Email = user.Email
            };
        }

        public static SupervisorDto ToDto(this Supervisor supervisor)
        {
            return new SupervisorDto
            {
                Id = supervisor.Id,
                Name = supervisor.Name,
                Email = supervisor.Email,
                Role = supervisor.Role,
                MaxGroups = supervisor.MaxGroups,
                CreatedAt = supervisor.CreatedAt,
                ModifiedAt = supervisor.ModifiedAt
            };
        }

        public static SupervisorDto ToDto(this CreateSupervisorDto supervisor)
        {
            return new SupervisorDto
            {
                Id = Guid.NewGuid(),
                Name = supervisor.Name,
                Role = supervisor.Role,
                Email = supervisor.Email,
                MaxGroups = supervisor.MaxGroups
            };
        }

        public static SupervisorRequestDto ToDto(this SupervisorRequest supervisorRequest)
        {
            return new SupervisorRequestDto
            {
                Id = supervisorRequest.Id,
                GroupId = supervisorRequest.GroupId,
                SupervisorId = supervisorRequest.SupervisorId,
                Status = supervisorRequest.Status.ToString(),
                RequestedAt = supervisorRequest.RequestedAt
            };
        }

        // The group's memberships must be loaded, otherwise MemberCount is 0.
        public static GroupDto ToDto(this Group group)
        {
            return new GroupDto
            {
                Id = group.Id,
                Title = group.Title,
                Abstract = group.Abstract,
                Status = group.Status.ToString(),
                DegreeLevel = group.DegreeLevel.ToString(),
                SupervisorId = group.SupervisorId,
                StartedAt = group.StartedAt,
                MemberCount = group.Memberships.Count
            };
        }

        public static MilestoneDto ToDto(this Milestone milestone)
        {
            return new MilestoneDto
            {
                Id = milestone.Id,
                GroupId = milestone.GroupId,
                Title = milestone.Title,
                Description = milestone.Description,
                DueDate = milestone.DueDate,
                Type = milestone.Type.ToString(),
                Status = milestone.Status.ToString()
            };
        }

        public static MilestoneTemplateDto ToDto(this MilestoneTemplate template)
        {
            return new MilestoneTemplateDto
            {
                Id = template.Id,
                DegreeLevel = template.DegreeLevel.ToString(),
                Title = template.Title,
                Type = template.Type.ToString(),
                DaysFromStart = template.DaysFromStart
            };
        }

        // The log's comments must be loaded, otherwise Comments is empty.
        public static ProgressLogDto ToDto(this ProgressLog progressLog)
        {
            return new ProgressLogDto
            {
                Id = progressLog.Id,
                MilestoneId = progressLog.MilestoneId,
                AuthorId = progressLog.AuthorId,
                Content = progressLog.Content,
                AttachmentLink = progressLog.AttachmentLink,
                Version = progressLog.Version,
                SubmittedAt = progressLog.SubmittedAt,
                ReviewStatus = progressLog.ReviewStatus.ToString(),
                Comments = progressLog.Comments
                    .OrderBy(c => c.CreatedAt)
                    .Select(c => new ReviewCommentDto
                    {
                        Id = c.Id,
                        SupervisorId = c.SupervisorId,
                        Text = c.Text,
                        CreatedAt = c.CreatedAt
                    })
                    .ToList()
            };
        }

        public static ProjectTagDto ToDto(this ProjectTag projectTag)
        {
            return new ProjectTagDto
            {
                Id = projectTag.Id,
                Name = projectTag.Name
            };
        }

    }
}
