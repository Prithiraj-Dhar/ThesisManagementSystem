using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Application.Dtos;
using ThesisManagementSystem.Domain.Entities;
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Application.Interfaces
{
    public interface IGroupRepository
    {
        // Group only, without its memberships. Used where members are not needed.
        Group? GetGroupById(Guid id);

        // Group together with its memberships. Needed whenever members are read or changed.
        Group? GetGroupWithMembersById(Guid id);

        List<Group> GetGroups(GroupStatus? status, DegreeLevel? degreeLevel);

        List<Group> GetGroupsByStudentId(Guid studentId);

        // Members with their name and email, oldest member first.
        List<GroupMemberDto> GetGroupMembers(Guid groupId);

        bool IsGroupMember(Guid groupId, Guid studentId);

        // Active means the group is neither Rejected nor Completed.
        bool IsStudentInActiveGroup(Guid studentId);

        Group AddGroup(Group group);

        Group UpdateGroup(Group group);
    }
}