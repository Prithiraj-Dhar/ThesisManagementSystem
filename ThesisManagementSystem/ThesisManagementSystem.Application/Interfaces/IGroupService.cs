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
    public interface IGroupService
    {
        List<GroupDto> GetGroups(GroupStatus? status, DegreeLevel? degreeLevel);

        // Groups the student belongs to.
        List<GroupDto> GetMyGroups(Guid studentId);

        // Returns null when the group does not exist or the user may not see it.
        GroupDto? GetGroupById(Guid id, Guid userId);

        // Returns null when the student already belongs to an active group.
        GroupDto? CreateGroup(CreateGroupDto createGroupDto, Guid studentId);

        // Returns null when the group does not exist, the user is not a member, or the group is no longer Proposed.
        GroupDto? UpdateGroup(Guid id, UpdateGroupDto updateGroupDto, Guid studentId);

        // Returns null when the group does not exist or the user may not see it.
        List<GroupMemberDto>? GetMembers(Guid id, Guid userId);

        GroupActionResult AddMember(Guid id, AddGroupMemberDto addGroupMemberDto, Guid userId);

        GroupActionResult RemoveMember(Guid id, Guid studentId, Guid userId);

        GroupActionResult AssignSupervisor(Guid id, AssignGroupSupervisorDto assignGroupSupervisorDto);

        GroupActionResult ApproveGroup(Guid id);

        GroupActionResult RejectGroup(Guid id);

        GroupActionResult StartGroup(Guid id);

    }
}