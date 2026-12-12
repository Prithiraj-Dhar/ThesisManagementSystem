using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Application.Dtos;

namespace ThesisManagementSystem.Application.Interfaces
{
    public interface IProjectTagService
    {
        // All tags ordered by name, or only those whose name contains the search text.
        List<ProjectTagDto> GetTags(string? search);

        ProjectTagDto? GetTagById(Guid id);

        // Fails when the name is not 2 to 50 characters, or a tag with this name already exists (case-insensitive).
        ProjectTagOperationResult CreateTag(CreateProjectTagDto createProjectTagDto);

        // Renames a tag. Same rules as Create, and the tag itself is ignored in the duplicate check.
        ProjectTagOperationResult UpdateTag(Guid id, UpdateProjectTagDto updateProjectTagDto);

        // Fails with TagInUse while any group still uses the tag.
        ProjectTagActionResult DeleteTag(Guid id);

        // Returns null when the group does not exist or the user may not see it.
        List<ProjectTagDto>? GetGroupTags(Guid groupId, Guid userId);

        // A member of the group or an admin, only while the group is Proposed, at most 5 tags per group.
        ProjectTagActionResult AddTagToGroup(Guid groupId, Guid tagId, Guid userId);

        // A member of the group or an admin, only while the group is Proposed.
        ProjectTagActionResult RemoveTagFromGroup(Guid groupId, Guid tagId, Guid userId);
    }
}