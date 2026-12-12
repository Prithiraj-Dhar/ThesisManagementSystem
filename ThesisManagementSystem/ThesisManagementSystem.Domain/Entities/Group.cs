
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Domain.Entities
{
    public class Group : BaseEntity
    {
        private const int MinMembers = 2;
        private const int MaxMembers = 4;

        private string _title;
        private string _abstract;
        private GroupStatus _status;
        private Guid? _supervisorId;

        private readonly List<GroupMembership> _memberships = new();

        public Group() : base(Guid.NewGuid())
        {

        }

        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }

        public string Abstract
        {
            get { return _abstract; }
            set { _abstract = value; }
        }

        public GroupStatus Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public Guid? SupervisorId
        {
            get { return _supervisorId; }
            set { _supervisorId = value; }
        }

        public IReadOnlyList<GroupMembership> Memberships
        {
            get { return _memberships.AsReadOnly(); }
        }

        public DegreeLevel DegreeLevel { get; set; }
        public DateTime? StartedAt { get; set; }

        public void AddMember(Guid studentId)
        {
            if (Status != GroupStatus.Proposed)
            {
                throw new InvalidOperationException(
                    "Members can only be added while the group is in Proposed status.");
            }

            if (_memberships.Count >= MaxMembers)
            {
                throw new InvalidOperationException(
                    $"A group cannot have more than {MaxMembers} members.");
            }

            if (_memberships.Any(m => m.StudentId == studentId))
            {
                throw new InvalidOperationException(
                    "This student is already a member of the group.");
            }

            var membership = new GroupMembership
            {
                StudentId = studentId,
                GroupId = Id,
                JoinedAt = DateTime.UtcNow
            };

            _memberships.Add(membership);

        }
        public void RemoveMember(Guid studentId)
        {
            if (Status != GroupStatus.Proposed)
                throw new InvalidOperationException("Members can only be removed while the group is in Proposed status.");

            var membership = _memberships.FirstOrDefault(m => m.StudentId == studentId);

            if (membership == null)
                throw new InvalidOperationException("This student is not a member of the group.");

            _memberships.Remove(membership);
        }

        public void UpdateDetails(string title, string abstractText)
        {
            if (Status != GroupStatus.Proposed)
                throw new InvalidOperationException("Details can only be changed while the group is in Proposed status.");

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Group title is required.");

            Title = title;
            Abstract = abstractText;
        }


        public void AssignSupervisor(Supervisor supervisor)
        {
            if (!supervisor.HasCapacity())
            {
                throw new InvalidOperationException("Supervisor is at Capacity!");
            }

            supervisor.AssignGroup();
            SupervisorId = supervisor.Id;
        }

        public void Approve()
        {
            if (_memberships.Count < MinMembers)
            {
                throw new InvalidOperationException(
                    $"A group needs at least {MinMembers} members to be approved.");
            }

            if (SupervisorId is null)
            {
                throw new InvalidOperationException(
                    "A group needs an assigned supervisor to be approved.");
            }

            Status = GroupStatus.Approved;
        }

        public void Reject()
        {
            if (Status != GroupStatus.Proposed)
                throw new InvalidOperationException("Only a proposed group can be rejected.");

            Status = GroupStatus.Rejected;
        }

        public void Start(DateTime startDate)
        {
            startDate = startDate.Date;
        }
    }
}
