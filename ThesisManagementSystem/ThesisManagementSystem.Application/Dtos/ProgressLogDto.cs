using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThesisManagementSystem.Application.Dtos
{
    public class ProgressLogDto
    {
        public Guid Id { get; set; }
        public Guid MilestoneId { get; set; }
        public Guid AuthorId { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? AttachmentLink { get; set; }
        public int Version { get; set; }
        public DateTime SubmittedAt { get; set; }
        public string ReviewStatus { get; set; } = string.Empty;   // PendingReview, Reviewed or NeedsRevision
        public List<ReviewCommentDto> Comments { get; set; } = new List<ReviewCommentDto>();
    }

    public class ReviewCommentDto
    {
        public Guid Id { get; set; }
        public Guid SupervisorId { get; set; }
        public string Text { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class SubmitProgressLogDto
    {
        public Guid MilestoneId { get; set; }

        [Required, StringLength(5000, MinimumLength = 10)]
        public string Content { get; set; } = string.Empty;

        [StringLength(500)]
        public string? AttachmentLink { get; set; }
    }

    public class ReviewProgressLogDto
    {
        [Required, StringLength(2000, MinimumLength = 2)]
        public string Comment { get; set; } = string.Empty;

        // true = Needs Revision (the student must submit a new version), false = Reviewed
        public bool NeedsRevision { get; set; }
    }

    // Carries both the outcome and, on success, the log (used by Submit and Review).
    public class ProgressLogOperationResult
    {
        public ProgressLogActionResult Result { get; set; }
        public ProgressLogDto? ProgressLog { get; set; }
    }

    // Outcome of the progress log actions, so the controller can pick the right HTTP status.
    public enum ProgressLogActionResult
    {
        Success,
        NotFound,
        Forbidden,
        InvalidInput,
        GroupNotInProgress,
        MilestoneClosed,         // the milestone is already Reviewed
        AlreadyReviewed,         // the log already has its review
        ConcurrentSubmission     // another version took the same number at the same moment
    }
}
