
using System;
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Domain.Entities
{
    public class MilestoneTemplate : BaseEntity
    {
        private DegreeLevel _degreeLevel;
        private string _title;
        private MilestoneType _type;
        private int _daysFromStart;

        public MilestoneTemplate() : base(Guid.NewGuid())
        {

        }

        public DegreeLevel DegreeLevel
        {
            get { return _degreeLevel; }
            set { _degreeLevel = value; }
        }

        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }

        public MilestoneType Type
        {
            get { return _type; }
            set { _type = value; }
        }

        public int DaysFromStart
        {
            get { return _daysFromStart; }
            set { _daysFromStart = value; }
        }

        public void UpdateDetails(string title, MilestoneType type, int daysFromStart)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Template title is required.");

            if (daysFromStart < 0)
                throw new ArgumentException("Days from start cannot be negative.");

            Title = title;
            Type = type;
            DaysFromStart = daysFromStart;
        }
        public Milestone ToMilestone(Guid groupId, DateTime groupStart)
        {
            return new Milestone
            {
                GroupId = groupId,
                Title = Title,
                Description = string.Empty,
                DueDate = groupStart.AddDays(DaysFromStart),
                Type = Type,
                Status = MilestoneStatus.Pending
            };
        }
    }
}
