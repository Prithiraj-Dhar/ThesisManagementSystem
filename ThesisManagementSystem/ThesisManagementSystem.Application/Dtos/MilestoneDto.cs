using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThesisManagementSystem.Application.Dtos
{
    public class MilestoneDto
    {
        public Guid Id { get; set; }
        public Guid GroupId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;   // Pending, Submitted, Reviewed or Late
    }

    // Carries both the outcome and, on success, the milestone (used by Create and Update).
    public class MilestoneOperationResult
    {
        public MilestoneActionResult Result { get; set; }
        public MilestoneDto? Milestone { get; set; }
    }

    // Outcome of the milestone actions, so the controller can pick the right HTTP status.
    public enum MilestoneActionResult
    {
        Success,
        NotFound,
        Forbidden,
        InvalidInput,
        NotPending,           // only a Pending milestone can be changed or deleted
        NotSubmitted,         // only a Submitted or Late milestone can be reviewed
        AlreadyReviewed,      // a Reviewed milestone cannot be submitted again
        GroupNotInProgress
    }
}
