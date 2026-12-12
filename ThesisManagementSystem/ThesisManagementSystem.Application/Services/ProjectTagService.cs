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
    public class ProjectTagService : IProjectTagService
    {
        private const int MinNameLength = 2;
        private const int MaxNameLength = 50;
        private const int MaxTagsPerGroup = 5;

        private readonly IProjectTagRepository _projectTagRepository;
        private readonly IGroupRepository _groupRepository;
        private readonly IGroupAccessService _groupAccessService;

        public ProjectTagService(
            IProjectTagRepository projectTagRepository,
            IGroupRepository groupRepository,
            IGroupAccessService groupAccessService
            )
        {
            _projectTagRepository = projectTagRepository;
            _groupRepository = groupRepository;
            _groupAccessService = groupAccessService;
        }

        public List<ProjectTagDto> GetTags(string? search)
        {
            return _projectTagRepository.GetTags(search)
                    .Select(t => t.ToDto())
                    .ToList();
        }

        public ProjectTagDto? GetTagById(Guid id)
        {
            var tag = _projectTagRepository.GetTagById(id);

            return tag?.ToDto();
        }

        public ProjectTagOperationResult CreateTag(CreateProjectTagDto createProjectTagDto)
        {
            if (!IsValidName(createProjectTagDto.Name))
            {
                return Fail(ProjectTagActionResult.InvalidInput);
            }

            var name = createProjectTagDto.Name.Trim();

            if (_projectTagRepository.TagNameExists(name, null))
            {
                return Fail(ProjectTagActionResult.Duplicate);
            }

            var createdTag = _projectTagRepository.AddTag(new ProjectTag { Name = name });

            // null means another request saved the same name a moment ago (unique index on the name).
            if (createdTag == null)
            {
                return Fail(ProjectTagActionResult.Duplicate);
            }

            return Succeed(createdTag.ToDto());
        }

        public ProjectTagOperationResult UpdateTag(Guid id, UpdateProjectTagDto updateProjectTagDto)
        {
            var tag = _projectTagRepository.GetTagById(id);

            if (tag == null)
            {
                return Fail(ProjectTagActionResult.NotFound);
            }

            if (!IsValidName(updateProjectTagDto.Name))
            {
                return Fail(ProjectTagActionResult.InvalidInput);
            }

            var name = updateProjectTagDto.Name.Trim();

            // The tag itself is ignored, so saving it with the same name is not a duplicate.
            if (_projectTagRepository.TagNameExists(name, tag.Id))
            {
                return Fail(ProjectTagActionResult.Duplicate);
            }

            tag.Rename(name);

            _projectTagRepository.UpdateTag(tag);

            return Succeed(tag.ToDto());
        }

        public ProjectTagActionResult DeleteTag(Guid id)
        {
            var tag = _projectTagRepository.GetTagById(id);

            if (tag == null)
            {
                return ProjectTagActionResult.NotFound;
            }

            if (_projectTagRepository.IsTagInUse(id))
            {
                return ProjectTagActionResult.TagInUse;
            }

            var isDeleted = _projectTagRepository.DeleteTag(tag);

            return isDeleted ? ProjectTagActionResult.Success : ProjectTagActionResult.NotFound;
        }

        public List<ProjectTagDto>? GetGroupTags(Guid groupId, Guid userId)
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

            return _projectTagRepository.GetTagsByGroupId(groupId)
                    .Select(t => t.ToDto())
                    .ToList();
        }

        public ProjectTagActionResult AddTagToGroup(Guid groupId, Guid tagId, Guid userId)
        {
            var group = _groupRepository.GetGroupById(groupId);

            if (group == null)
            {
                return ProjectTagActionResult.NotFound;
            }

            if (_projectTagRepository.GetTagById(tagId) == null)
            {
                return ProjectTagActionResult.NotFound;
            }

            if (!_groupAccessService.CanEditGroup(group, userId))
            {
                return ProjectTagActionResult.Forbidden;
            }

            if (group.Status != GroupStatus.Proposed)
            {
                return ProjectTagActionResult.GroupNotOpen;
            }

            if (_projectTagRepository.IsGroupTagged(groupId, tagId))
            {
                return ProjectTagActionResult.AlreadyTagged;
            }

            if (_projectTagRepository.CountGroupTags(groupId) >= MaxTagsPerGroup)
            {
                return ProjectTagActionResult.TooManyTags;
            }

            var addedGroupTag = _projectTagRepository.AddGroupTag(new GroupTag { GroupId = groupId, ProjectTagId = tagId });

            // null means the same tag was added to the group a moment ago (primary key GroupId + ProjectTagId).
            if (addedGroupTag == null)
            {
                return ProjectTagActionResult.AlreadyTagged;
            }

            return ProjectTagActionResult.Success;
        }

        public ProjectTagActionResult RemoveTagFromGroup(Guid groupId, Guid tagId, Guid userId)
        {
            var group = _groupRepository.GetGroupById(groupId);

            if (group == null)
            {
                return ProjectTagActionResult.NotFound;
            }

            if (!_groupAccessService.CanEditGroup(group, userId))
            {
                return ProjectTagActionResult.Forbidden;
            }

            if (group.Status != GroupStatus.Proposed)
            {
                return ProjectTagActionResult.GroupNotOpen;
            }

            var isRemoved = _projectTagRepository.RemoveGroupTag(groupId, tagId);

            return isRemoved ? ProjectTagActionResult.Success : ProjectTagActionResult.NotTagged;
        }

        private static bool IsValidName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            var length = name.Trim().Length;

            return length >= MinNameLength && length <= MaxNameLength;
        }

        private static ProjectTagOperationResult Fail(ProjectTagActionResult result)
        {
            return new ProjectTagOperationResult { Result = result };
        }

        private static ProjectTagOperationResult Succeed(ProjectTagDto tag)
        {
            return new ProjectTagOperationResult { Result = ProjectTagActionResult.Success, Tag = tag };
        }
    }
}