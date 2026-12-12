
using ThesisManagementSystem.Application.Dtos;
using ThesisManagementSystem.Application.Interfaces;
using ThesisManagementSystem.Application.Mappings;
using ThesisManagementSystem.Domain.Entities;
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Application.Services
{
    public class GroupService : IGroupService
    {
        // Same limits as the Group entity.
        private const int MinMembers = 2;
        private const int MaxMembers = 4;

        private readonly IGroupRepository _groupRepository;
        private readonly ISupervisorRepository _supervisorRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMilestoneRepository _milestoneRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGroupAccessService _groupAccessService;

        public GroupService(
            IGroupRepository groupRepository,
            ISupervisorRepository supervisorRepository,
            IUserRepository userRepository,
            IMilestoneRepository milestoneRepository,
            IUnitOfWork unitOfWork,
            IGroupAccessService groupAccessService
            )
        {
            _groupRepository = groupRepository;
            _supervisorRepository = supervisorRepository;
            _userRepository = userRepository;
            _milestoneRepository = milestoneRepository;
            _unitOfWork = unitOfWork;
            _groupAccessService = groupAccessService;
        }

        public List<GroupDto> GetGroups(GroupStatus? status, DegreeLevel? degreeLevel)
        {
            return _groupRepository.GetGroups(status, degreeLevel)
                    .OrderBy(g => g.Title)
                    .Select(g => g.ToDto())
                    .ToList();
        }

        public List<GroupDto> GetMyGroups(Guid studentId)
        {
            return _groupRepository.GetGroupsByStudentId(studentId)
                    .OrderBy(g => g.Title)
                    .Select(g => g.ToDto())
                    .ToList();
        }

        public GroupDto? GetGroupById(Guid id, Guid userId)
        {
            var group = _groupRepository.GetGroupWithMembersById(id);

            if (group == null)
            {
                return null;
            }

            if (!_groupAccessService.CanViewGroup(group, userId))
            {
                return null;   // looks like "not found", so ids of other people's groups are not revealed
            }

            return group.ToDto();
        }

        public GroupDto? CreateGroup(CreateGroupDto createGroupDto, Guid studentId)
        {
            if (string.IsNullOrWhiteSpace(createGroupDto.Title) ||
                string.IsNullOrWhiteSpace(createGroupDto.Abstract))
            {
                return null;
            }

            // A student can belong to only one active group.
            if (_groupRepository.IsStudentInActiveGroup(studentId))
            {
                return null;
            }

            var group = new Group { 
                Title = createGroupDto.Title.Trim(),
                Abstract = createGroupDto.Abstract.Trim(),
                DegreeLevel = createGroupDto.DegreeLevel
            };

            // The student who creates the group is its first member.
            group.AddMember(studentId);

            var createdGroup = _groupRepository.AddGroup(group);

            return createdGroup.ToDto();
        }

        public GroupDto? UpdateGroup(Guid id, UpdateGroupDto updateGroupDto, Guid studentId)
        {
            var group = _groupRepository.GetGroupWithMembersById(id);

            if (group == null)
            {
                return null;
            }

            if (!group.Memberships.Any(m => m.StudentId == studentId))
            {
                return null;
            }

            if (group.Status != GroupStatus.Proposed)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(updateGroupDto.Title))
            {
                return null;
            }

            group.UpdateDetails(updateGroupDto.Title.Trim(), updateGroupDto.Abstract.Trim());

            _groupRepository.UpdateGroup(group);

            return group.ToDto();
        }

        public List<GroupMemberDto>? GetMembers(Guid id, Guid userId)
        {
            var group = _groupRepository.GetGroupWithMembersById(id);

            if (group == null)
            {
                return null;
            }

            if (!_groupAccessService.CanViewGroup(group, userId))
            {
                return null;
            }

            return _groupRepository.GetGroupMembers(id);
        }

        public GroupActionResult AddMember(Guid id, AddGroupMemberDto addGroupMemberDto, Guid userId)
        {
            var group = _groupRepository.GetGroupWithMembersById(id);

            if (group == null)
            {
                return GroupActionResult.NotFound;
            }

            // Only a member of the group may add someone.
            if (!group.Memberships.Any(m => m.StudentId == userId))
            {
                return GroupActionResult.Forbidden;
            }

            if (group.Status != GroupStatus.Proposed)
            {
                return GroupActionResult.GroupNotOpen;
            }

            if (group.Memberships.Count >= MaxMembers)
            {
                return GroupActionResult.GroupFull;
            }

            if (group.Memberships.Any(m => m.StudentId == addGroupMemberDto.StudentId))
            {
                return GroupActionResult.AlreadyMember;
            }

            var student = _userRepository.GetUserById(addGroupMemberDto.StudentId);

            if (student == null || student.Role != Role.Student)
            {
                return GroupActionResult.StudentNotFound;
            }

            if (_groupRepository.IsStudentInActiveGroup(student.Id))
            {
                return GroupActionResult.StudentInAnotherGroup;
            }

            group.AddMember(student.Id);

            _groupRepository.UpdateGroup(group);

            return GroupActionResult.Success;
        }

        public GroupActionResult RemoveMember(Guid id, Guid studentId, Guid userId)
        {
            var group = _groupRepository.GetGroupWithMembersById(id);

            if (group == null)
            {
                return GroupActionResult.NotFound;
            }

            // A member of the group or an admin may remove a member.
            var user = _userRepository.GetUserById(userId);
            var isAdmin = user != null && user.Role == Role.Admin;
            var isMember = group.Memberships.Any(m => m.StudentId == userId);

            if (!isMember && !isAdmin)
            {
                return GroupActionResult.Forbidden;
            }

            if (group.Status != GroupStatus.Proposed)
            {
                return GroupActionResult.GroupNotOpen;
            }

            if (!group.Memberships.Any(m => m.StudentId == studentId))
            {
                return GroupActionResult.NotAMember;
            }

            group.RemoveMember(studentId);

            _groupRepository.UpdateGroup(group);

            return GroupActionResult.Success;
        }

        public GroupActionResult AssignSupervisor(Guid id, AssignGroupSupervisorDto assignGroupSupervisorDto)
        {
            var group = _groupRepository.GetGroupById(id);

            if (group == null)
            {
                return GroupActionResult.NotFound;
            }

            if (group.Status != GroupStatus.Proposed)
            {
                return GroupActionResult.GroupNotOpen;
            }

            if (group.SupervisorId != null)
            {
                return GroupActionResult.GroupAlreadyHasSupervisor;
            }

            var supervisor = _supervisorRepository.GetSupervisorById(assignGroupSupervisorDto.SupervisorId);

            if (supervisor == null)
            {
                return GroupActionResult.SupervisorNotFound;
            }

            if (!_supervisorRepository.HasCapacity(supervisor.Id))
            {
                return GroupActionResult.NoCapacity;
            }

            group.AssignSupervisor(supervisor);   // sets group.SupervisorId and supervisor.CurrentGroupCount++

            // Two aggregates changed, so one SaveChanges keeps it in a single transaction.
            _unitOfWork.SaveChanges();

            return GroupActionResult.Success;
        }

        public GroupActionResult ApproveGroup(Guid id)
        {
            var group = _groupRepository.GetGroupWithMembersById(id);

            if (group == null)
            {
                return GroupActionResult.NotFound;
            }

            if (group.Status != GroupStatus.Proposed)
            {
                return GroupActionResult.GroupNotOpen;
            }

            if (group.Memberships.Count < MinMembers)
            {
                return GroupActionResult.NotEnoughMembers;
            }

            if (group.SupervisorId == null)
            {
                return GroupActionResult.NoSupervisor;
            }

            group.Approve();

            _groupRepository.UpdateGroup(group);

            return GroupActionResult.Success;
        }

        public GroupActionResult RejectGroup(Guid id)
        {
            var group = _groupRepository.GetGroupById(id);

            if (group == null)
            {
                return GroupActionResult.NotFound;
            }

            if (group.Status != GroupStatus.Proposed)
            {
                return GroupActionResult.GroupNotOpen;
            }

            // If a supervisor was already assigned, the slot they used is given back.
            if (group.SupervisorId != null)
            {
                var supervisor = _supervisorRepository.GetSupervisorById(group.SupervisorId.Value);

                if (supervisor != null)
                {
                    supervisor.ReleaseGroup();
                }
            }

            group.Reject();

            // Group and supervisor changed together, so they are saved in one transaction.
            _unitOfWork.SaveChanges();

            return GroupActionResult.Success;
        }

        public GroupActionResult StartGroup(Guid id)
        {
            var group = _groupRepository.GetGroupById(id);

            if (group == null)
            {
                return GroupActionResult.NotFound;
            }

            if (group.Status != GroupStatus.Approved)
            {
                return GroupActionResult.NotApproved;
            }

            var now = DateTime.UtcNow;

            group.Start(now);

            // One milestone per template of the group's degree level (BSc or MSc), due dates counted from today.
            var milestones = _milestoneRepository.GetTemplatesByDegreeLevel(group.DegreeLevel)
                    .Select(t => t.ToMilestone(group.Id, now))
                    .ToList();

            _milestoneRepository.AddMilestones(milestones);

            // Status change and new milestones are saved together, or not at all.
            _unitOfWork.SaveChanges();

            return GroupActionResult.Success;
        }


    }
}