using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Domain.Entities;

namespace ThesisManagementSystem.Application.Interfaces
{
    public interface IProgressLogRepository
    {
        // Tracked and with its comments, because the service reviews it afterwards.
        ProgressLog? GetProgressLogById(Guid id);

        // With comments, newest version first.
        List<ProgressLog> GetProgressLogsByMilestoneId(Guid milestoneId);

        // Logs still PendingReview in groups supervised by this supervisor, oldest first.
        List<ProgressLog> GetPendingReviewsBySupervisorId(Guid supervisorId);

        // The highest version number of the milestone, or 0 when it has no logs yet.
        int GetLatestVersion(Guid milestoneId);

        // Returns null when the save fails because another log took the same version number.
        ProgressLog? AddProgressLog(ProgressLog progressLog);

        ProgressLog UpdateProgressLog(ProgressLog progressLog);
    }
}