
using System;

namespace ThesisManagementSystem.Domain.Entities
{
    public class GroupMembership : BaseEntity
    {
        private Guid _studentId;
        private Guid _groupId;
        private DateTime _joinedAt;

        public GroupMembership() : base(Guid.NewGuid())
        {

        }

        public Guid StudentId
        {
            get { return _studentId; }
            set { _studentId = value; }
        }

        public Guid GroupId
        {
            get { return _groupId; }
            set { _groupId = value; }
        }

        public DateTime JoinedAt
        {
            get { return _joinedAt; }
            set { _joinedAt = value; }
        }
    }
}
