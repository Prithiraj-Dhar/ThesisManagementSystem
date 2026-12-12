using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Application.Dtos;

namespace ThesisManagementSystem.Application.Interfaces
{
    public interface IMilestoneService
    {
        // Returns null when the group does not exist or the user may not see it.
        List<MilestoneDto>? GetMilestonesByGroup(Guid groupId, Guid userId);

        // Returns null when the milestone does not exist or the user may not see its group.
        MilestoneDto? GetMilestoneById(Guid id, Guid userId);

        // Only the group's supervisor or an admin, and only while the group is InProgress.
        MilestoneOperationResult CreateMilestone(CreateMilestoneDto createMilestoneDto, Guid userId);

        // Only the group's supervisor or an admin, and only while the milestone is Pending.
        MilestoneOperationResult UpdateMilestone(Guid id, UpdateMilestoneDto updateMilestoneDto, Guid userId);

        // Only the group's supervisor or an admin, and only while the milestone is Pending.
        MilestoneActionResult DeleteMilestone(Guid id, Guid userId);

        // Only a member of the group. After the due date the milestone becomes Late.
        MilestoneActionResult SubmitMilestone(Guid id, Guid userId);

        // Only the group's supervisor or an admin, and only for a Submitted or Late milestone.
        MilestoneActionResult ReviewMilestone(Guid id, Guid userId);

        List<MilestoneDto> GetLateMilestones();

        // Pending milestones of the student's groups that are not due yet, soonest first.
        List<MilestoneDto> GetMyUpcomingMilestones(Guid studentId);
    }
}