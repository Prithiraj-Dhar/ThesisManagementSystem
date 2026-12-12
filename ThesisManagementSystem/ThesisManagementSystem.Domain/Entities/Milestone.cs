
using System;
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Domain.Entities
{
    public class Milestone : BaseEntity
    {
        private Guid _groupId;
        private string _title;
        private string _description;
        private DateTime _dueDate;
        private MilestoneType _type;
        private MilestoneStatus _status;

        public Milestone() : base(Guid.NewGuid())
        {

        }

        public Guid GroupId
        {
            get { return _groupId; }
            set { _groupId = value; }
        }

        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        public DateTime DueDate
        {
            get { return _dueDate; }
            set { _dueDate = value; }
        }

        public MilestoneType Type
        {
            get { return _type; }
            set { _type = value; }
        }

        public MilestoneStatus Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public void Submit(DateTime now)
        {
            if (Status == MilestoneStatus.Reviewed)
                throw new InvalidOperationException("A reviewed milestone cannot be resubmitted.");

            Status = now > DueDate
                ? MilestoneStatus.Late
                : MilestoneStatus.Submitted;
        }

        public void MarkReviewed()
        {
            if (Status != MilestoneStatus.Submitted &&
                Status != MilestoneStatus.Late)
            {
                throw new InvalidOperationException("Only submitted milestones can be reviewed.");
            }

            Status = MilestoneStatus.Reviewed;
        }

        public void UpdateDetails(string title, string description, DateTime dueDate, MilestoneType type)
        {
            if (Status != MilestoneStatus.Pending)
                throw new InvalidOperationException("Only a pending milestone can be changed.");

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Milestone title is required.");

            Title = title;
            Description = description;
            DueDate = dueDate;
            Type = type;
        }

        // Called by the Hangfire job in Milestone 6
        public void FlagIfOverdue(DateTime now)
        {
            if (Status == MilestoneStatus.Pending && now > DueDate)
                Status = MilestoneStatus.Late;
        }
    }
}
