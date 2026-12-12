using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThesisManagementSystem.Application.Dtos
{
    public class GroupDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Abstract { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string DegreeLevel { get; set; } = string.Empty;
        public Guid? SupervisorId { get; set; }
        public DateTime? StartedAt { get; set; }
        public int MemberCount { get; set; }
    }

    public class AddGroupMemberDto
    {
        public Guid StudentId { get; set; }
    }

    public class AssignGroupSupervisorDto
    {
        public Guid SupervisorId { get; set; }
    }

    // Outcome of the group actions, so the controller can pick the right HTTP status.
    public enum GroupActionResult
    {
        Success,
        NotFound,
        Forbidden,
        GroupNotOpen,                // the group is no longer Proposed
        GroupFull,
        AlreadyMember,
        NotAMember,
        StudentNotFound,
        StudentInAnotherGroup,
        SupervisorNotFound,
        NoCapacity,
        GroupAlreadyHasSupervisor,
        NotEnoughMembers,
        NoSupervisor,
        NotApproved
    }
}
