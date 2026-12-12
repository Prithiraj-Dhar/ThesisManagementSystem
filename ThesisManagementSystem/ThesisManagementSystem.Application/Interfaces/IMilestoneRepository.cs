using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Domain.Entities;
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Application.Interfaces
{
    public interface IMilestoneRepository
    {
        // Tracked, because the service changes it afterwards.
        Milestone? GetMilestoneById(Guid id);

        // Oldest due date first.
        List<Milestone> GetMilestonesByGroupId(Guid groupId);

        List<Milestone> GetLateMilestones();

        // Pending milestones of the groups the student belongs to, due at or after "now", soonest first.
        List<Milestone> GetUpcomingMilestonesByStudentId(Guid studentId, DateTime now);

        List<MilestoneTemplate> GetTemplatesByDegreeLevel(DegreeLevel degreeLevel);

        Milestone AddMilestone(Milestone milestone);

        // Adds the milestones to the context but does NOT save. The caller saves through IUnitOfWork,
        // so the milestones and the group's status change are committed together (used by GroupService.StartGroup).
        void AddMilestones(List<Milestone> milestones);

        Milestone UpdateMilestone(Milestone milestone);

        bool DeleteMilestone(Milestone milestone);
    }
}