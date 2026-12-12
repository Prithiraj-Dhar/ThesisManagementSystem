
using System;
using System.Collections.Generic;
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Domain.Entities
{
    public class ProgressLog : BaseEntity
    {
        private Guid _milestoneId;
        private Guid _authorId;
        private string _content;
        private string? _attachmentLink;
        private int _version;
        private DateTime _submittedAt;
        private ReviewStatus _reviewStatus;

        private readonly List<ReviewComment> _comments = new();

        public ProgressLog() : base(Guid.NewGuid())
        {

        }

        public Guid MilestoneId
        {
            get { return _milestoneId; }
            set { _milestoneId = value; }
        }

        public Guid AuthorId
        {
            get { return _authorId; }
            set { _authorId = value; }
        }

        public string Content
        {
            get { return _content; }
            set { _content = value; }
        }

        public string? AttachmentLink
        {
            get { return _attachmentLink; }
            set { _attachmentLink = value; }
        }

        public int Version
        {
            get { return _version; }
            set { _version = value; }
        }

        public DateTime SubmittedAt
        {
            get { return _submittedAt; }
            set { _submittedAt = value; }
        }

        public ReviewStatus ReviewStatus
        {
            get { return _reviewStatus; }
            set { _reviewStatus = value; }
        }

        public IReadOnlyList<ReviewComment> Comments
        {
            get { return _comments.AsReadOnly(); }
        }

        public void Review(Guid supervisorId, string comment, bool needsRevision)
        {
            var reviewComment = new ReviewComment
            {
                ProgressLogId = Id,
                SupervisorId = supervisorId,
                Comment = comment
            };

            _comments.Add(reviewComment);

            ReviewStatus = needsRevision
                ? ReviewStatus.NeedsRevision
                : ReviewStatus.Reviewed;
        }
    }
}
