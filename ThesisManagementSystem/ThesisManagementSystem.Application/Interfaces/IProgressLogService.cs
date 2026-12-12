using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Application.Dtos;

namespace ThesisManagementSystem.Application.Interfaces
{
    public interface IProgressLogService
    {
        // Every version of the milestone's logs, newest first.
        // Returns null when the milestone does not exist or the user may not see its group.
        List<ProgressLogDto>? GetProgressLogsByMilestone(Guid milestoneId, Guid userId);

        // Returns null when the log does not exist or the user may not see its group.
        ProgressLogDto? GetProgressLogById(Guid id, Guid userId);

        // Logs of the supervisor's groups that are still waiting for a review, oldest first.
        List<ProgressLogDto> GetPendingReviews(Guid supervisorId);

        // Only a member of the group, while the group is InProgress and the milestone is not yet Reviewed.
        // The new log gets the next version number of the milestone.
        ProgressLogOperationResult SubmitProgressLog(SubmitProgressLogDto submitProgressLogDto, Guid userId);

        // Only the group's supervisor or an admin, and only for a log that is still PendingReview.
        ProgressLogOperationResult ReviewProgressLog(Guid id, ReviewProgressLogDto reviewProgressLogDto, Guid userId);
    }
}