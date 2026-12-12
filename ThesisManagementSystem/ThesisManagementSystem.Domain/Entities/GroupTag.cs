
using System;

namespace ThesisManagementSystem.Domain.Entities
{
    public class GroupTag : BaseEntity
    {
        private Guid _groupId;
        private Guid _projectTagId;

        public GroupTag() : base(Guid.NewGuid())
        {

        }

        public Guid GroupId
        {
            get { return _groupId; }
            set { _groupId = value; }
        }

        public Guid ProjectTagId
        {
            get { return _projectTagId; }
            set { _projectTagId = value; }
        }
    }
}
