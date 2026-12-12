using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Application.Dtos;
using ThesisManagementSystem.Application.Interfaces;
using ThesisManagementSystem.Application.Mappings;
using ThesisManagementSystem.Domain.Entities;
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Application.Services
{
    public class MilestoneService : IMilestoneService
    {
        private readonly IMilestoneRepository _milestoneRepository;
        private readonly IGroupRepository _groupRepository;
        private readonly IUserRepository _userRepository;
        private readonly IGroupAccessService _groupAccessService;

        public MilestoneService(
            IMilestoneRepository milestoneRepository,
            IGroupRepository groupRepository,
            IUserRepository userRepository,
            IGroupAccessService groupAccessService
            )
        {
            _milestoneRepository = milestoneRepository;
            _groupRepository = groupRepository;
            _userRepository = userRepository;
            _groupAccessService = groupAccessService;
        }

        public List<MilestoneDto>? GetMilestonesByGroup(Guid groupId, Guid userId)
        {
            var group = _groupRepository.GetGroupById(groupId);

            if (group == null)
            {
                return null;
            }

            if (!_groupAccessService.CanViewGroup(group, userId))
            {
                return null;   // looks like "not found", so ids of other people's groups are not revealed
            }

            return _milestoneRepository.GetMilestonesByGroupId(groupId)
                    .Select(m => m.ToDto())
                    .ToList();
        }

        public MilestoneDto? GetMilestoneById(Guid id, Guid userId)
        {
            var milestone = _milestoneRepository.GetMilestoneById(id);

            if (milestone == null)
            {
                return null;
            }

            var group = _groupRepository.GetGroupById(milestone.GroupId);

            if (group == null || !_groupAccessService.CanViewGroup(group, userId))
            {
                return null;
            }

            return milestone.ToDto();
        }

        public MilestoneOperationResult CreateMilestone(CreateMilestoneDto createMilestoneDto, Guid userId)
        {
            var group = _groupRepository.GetGroupById(createMilestoneDto.GroupId);

            if (group == null)
            {
                return Fail(MilestoneActionResult.NotFound);
            }

            if (!_groupAccessService.CanManageGroup(group, userId))
            {
                return Fail(MilestoneActionResult.Forbidden);
            }

            if (group.Status != GroupStatus.InProgress)
            {
                return Fail(MilestoneActionResult.GroupNotInProgress);
            }

            var dueDate = ToUtc(createMilestoneDto.DueDate);

            if (string.IsNullOrWhiteSpace(createMilestoneDto.Title) || dueDate <= DateTime.UtcNow)
            {
                return Fail(MilestoneActionResult.InvalidInput);
            }

            var milestone = new Milestone {
                GroupId = group.Id,
                Title = createMilestoneDto.Title.Trim(),
                Description = createMilestoneDto.Description?.Trim() ?? string.Empty,
                DueDate = dueDate,
                Type = createMilestoneDto.Type
            };

            var createdMilestone = _milestoneRepository.AddMilestone(milestone);

            return Succeed(createdMilestone.ToDto());
        }

        public MilestoneOperationResult UpdateMilestone(Guid id, UpdateMilestoneDto updateMilestoneDto, Guid userId)
        {
            var milestone = _milestoneRepository.GetMilestoneById(id);

            if (milestone == null)
            {
                return Fail(MilestoneActionResult.NotFound);
            }

            var group = _groupRepository.GetGroupById(milestone.GroupId);

            if (group == null)
            {
                return Fail(MilestoneActionResult.NotFound);
            }

            if (!_groupAccessService.CanManageGroup(group, userId))
            {
                return Fail(MilestoneActionResult.Forbidden);
            }

            if (milestone.Status != MilestoneStatus.Pending)
            {
                return Fail(MilestoneActionResult.NotPending);
            }

            var dueDate = ToUtc(updateMilestoneDto.DueDate);

            if (string.IsNullOrWhiteSpace(updateMilestoneDto.Title) || dueDate <= DateTime.UtcNow)
            {
                return Fail(MilestoneActionResult.InvalidInput);
            }

            milestone.UpdateDetails(
                updateMilestoneDto.Title.Trim(),
                updateMilestoneDto.Description?.Trim() ?? string.Empty,
                dueDate,
                updateMilestoneDto.Type);

            _milestoneRepository.UpdateMilestone(milestone);

            return Succeed(milestone.ToDto());
        }

        public MilestoneActionResult DeleteMilestone(Guid id, Guid userId)
        {
            var milestone = _milestoneRepository.GetMilestoneById(id);

            if (milestone == null)
            {
                return MilestoneActionResult.NotFound;
            }

            var group = _groupRepository.GetGroupById(milestone.GroupId);

            if (group == null)
            {
                return MilestoneActionResult.NotFound;
            }

            if (!_groupAccessService.CanManageGroup(group, userId))
            {
                return MilestoneActionResult.Forbidden;
            }

            if (milestone.Status != MilestoneStatus.Pending)
            {
                return MilestoneActionResult.NotPending;
            }

            var isDeleted = _milestoneRepository.DeleteMilestone(milestone);

            return isDeleted ? MilestoneActionResult.Success : MilestoneActionResult.NotFound;
        }

        public MilestoneActionResult SubmitMilestone(Guid id, Guid userId)
        {
            var milestone = _milestoneRepository.GetMilestoneById(id);

            if (milestone == null)
            {
                return MilestoneActionResult.NotFound;
            }

            var group = _groupRepository.GetGroupById(milestone.GroupId);

            if (group == null)
            {
                return MilestoneActionResult.NotFound;
            }

            // Only a member of the group may submit its milestones.
            if (!_groupRepository.IsGroupMember(group.Id, userId))
            {
                return MilestoneActionResult.Forbidden;
            }

            if (group.Status != GroupStatus.InProgress)
            {
                return MilestoneActionResult.GroupNotInProgress;
            }

            if (milestone.Status == MilestoneStatus.Reviewed)
            {
                return MilestoneActionResult.AlreadyReviewed;
            }

            milestone.Submit(DateTime.UtcNow);   // after the due date this becomes Late

            _milestoneRepository.UpdateMilestone(milestone);

            return MilestoneActionResult.Success;
        }

        public MilestoneActionResult ReviewMilestone(Guid id, Guid userId)
        {
            var milestone = _milestoneRepository.GetMilestoneById(id);

            if (milestone == null)
            {
                return MilestoneActionResult.NotFound;
            }

            var group = _groupRepository.GetGroupById(milestone.GroupId);

            if (group == null)
            {
                return MilestoneActionResult.NotFound;
            }

            if (!_groupAccessService.CanManageGroup(group, userId))
            {
                return MilestoneActionResult.Forbidden;
            }

            if (milestone.Status != MilestoneStatus.Submitted && milestone.Status != MilestoneStatus.Late)
            {
                return MilestoneActionResult.NotSubmitted;
            }

            milestone.MarkReviewed();

            _milestoneRepository.UpdateMilestone(milestone);

            return MilestoneActionResult.Success;
        }

        public List<MilestoneDto> GetLateMilestones()
        {
            return _milestoneRepository.GetLateMilestones()
                    .Select(m => m.ToDto())
                    .ToList();
        }

        public List<MilestoneDto> GetMyUpcomingMilestones(Guid studentId)
        {
            return _milestoneRepository.GetUpcomingMilestonesByStudentId(studentId, DateTime.UtcNow)
                    .Select(m => m.ToDto())
                    .ToList();
        }

        // The database stores UTC times, so a date sent without a time zone is read as UTC.
        private static DateTime ToUtc(DateTime value)
        {
            return value.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(value, DateTimeKind.Utc)
                : value.ToUniversalTime();
        }

        private static MilestoneOperationResult Fail(MilestoneActionResult result)
        {
            return new MilestoneOperationResult { Result = result };
        }

        private static MilestoneOperationResult Succeed(MilestoneDto milestone)
        {
            return new MilestoneOperationResult { Result = MilestoneActionResult.Success, Milestone = milestone };
        }
    }
}