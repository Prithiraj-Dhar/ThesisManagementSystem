using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Domain.Entities;

namespace ThesisManagementSystem.Application.Interfaces
{
    public interface IProjectTagRepository
    {
        // Tracked, because the service renames it afterwards.
        ProjectTag? GetTagById(Guid id);

        // Ordered by name. With search text, only tags whose name contains it (case-insensitive).
        List<ProjectTag> GetTags(string? search);

        // The tags attached to one group, ordered by name.
        List<ProjectTag> GetTagsByGroupId(Guid groupId);

        // True when a tag with this name exists (case-insensitive). ignoreTagId excludes one tag,
        // so a rename does not clash with itself.
        bool TagNameExists(string name, Guid? ignoreTagId);

        // True when at least one group uses the tag.
        bool IsTagInUse(Guid tagId);

        bool IsGroupTagged(Guid groupId, Guid tagId);

        int CountGroupTags(Guid groupId);

        // Returns null when the save fails because the same name already exists.
        ProjectTag? AddTag(ProjectTag tag);

        ProjectTag UpdateTag(ProjectTag tag);

        bool DeleteTag(ProjectTag tag);

        // Returns null when the save fails because the group already has this tag.
        GroupTag? AddGroupTag(GroupTag groupTag);

        // False when the group did not have this tag.
        bool RemoveGroupTag(Guid groupId, Guid tagId);
    }
}